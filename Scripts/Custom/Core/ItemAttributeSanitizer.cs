using System;
using System.Collections.Generic;
using System.Reflection;
using Server;
using Server.Items;

namespace Shard.Core
{
    public class ItemAttributeSanitizer
    {
        // --- Config ---
        private const int BATCH_SIZE = 8000;                     // itens por tick
        private static readonly TimeSpan SNAPSHOT_TTL = TimeSpan.FromSeconds(45); // refaz snapshot a cada 45s
        private static readonly TimeSpan TICK = TimeSpan.FromSeconds(5);         // intervalo do timer

        // --- Estado ---
        private static readonly HashSet<Serial> Seen = new HashSet<Serial>();
        private static bool _running;

        private static List<Item> _snapshot = new List<Item>();
        private static int _cursor = 0;
        private static DateTime _snapshotBuiltAt = DateTime.MinValue;

        // cache de reflexão: por tipo, as props int/bool setáveis
        private static readonly Dictionary<Type, PropertyInfo[]> _propCache = new Dictionary<Type, PropertyInfo[]>();

        public static void Initialize()
        {
            new SanitizerTimer().Start();
        }

        private class SanitizerTimer : Timer
        {
            public SanitizerTimer() : base(TimeSpan.FromSeconds(5), TICK)
            {
                Priority = TimerPriority.FiveSeconds;
            }

            protected override void OnTick()
            {
                if (_running) return;
                _running = true;

                try
                {
                    // Rebuild snapshot se expirou ou consumimos tudo
                    if (_snapshot.Count == 0 || _cursor >= _snapshot.Count || (DateTime.UtcNow - _snapshotBuiltAt) > SNAPSHOT_TTL)
                    {
                        _snapshot = new List<Item>(World.Items.Values); // snapshot
                        _cursor = 0;
                        _snapshotBuiltAt = DateTime.UtcNow;
                    }

                    // Lote de trabalho deste tick
                    int end = Math.Min(_cursor + BATCH_SIZE, _snapshot.Count);

                    // Acumula substituições para depois
                    List<Tuple<Item, Item>> replacements = new List<Tuple<Item, Item>>();

                    for (int i = _cursor; i < end; i++)
                    {
                        Item item = _snapshot[i];
                        if (item == null || item.Deleted)
                            continue;

                        // Whitelist passa direto
                        if (ItemPropertyPolicy.IsWhitelisted(item))
                            continue;

                        // Evita retrabalhar (exceto se reiniciar o servidor)
                        if (!Seen.Add(item.Serial))
                            continue;

                        try
                        {
                            // Converter chapéus/roupas que são Armor -> cloth decorativo
                            Item repl;
                            if (CosmeticWearableFactory.TryMakeClothFor(item, out repl) && repl != null)
                            {
                                replacements.Add(new Tuple<Item, Item>(item, repl));
                                continue;
                            }

                            // Candidatos de fato (evita reflexão inútil)
                            BaseWeapon w = item as BaseWeapon;
                            if (w != null) { StripWeapon(w); continue; }

                            BaseArmor a = item as BaseArmor;
                            if (a != null) { StripArmorAos(a); continue; }

                            BaseJewel j = item as BaseJewel;
                            if (j != null) { StripJewel(j); continue; }

                            Spellbook sb = item as Spellbook;
                            if (sb != null) { ClearObjectProps(sb.Attributes); }
                        }
                        catch
                        {
                            // segurança
                        }
                    }

                    // Aplica substituições após processar o lote
                    for (int r = 0; r < replacements.Count; r++)
                    {
                        Tuple<Item, Item> t = replacements[r];
                        ReplaceItem(t.Item1, t.Item2);
                    }

                    _cursor = end; // avança o cursor
                }
                finally
                {
                    _running = false;
                }
            }
        }

        // ---------- Helpers ----------
        private static void StripWeapon(BaseWeapon w)
        {
            ClearObjectProps(w.Attributes);
            ClearObjectProps(w.WeaponAttributes);

            if (w.SkillBonuses != null)
                for (int i = 0; i < 5; i++)
                    w.SkillBonuses.SetValues(i, SkillName.Alchemy, 0.0);
        }

        private static void StripJewel(BaseJewel j)
        {
            ClearObjectProps(j.Attributes);

            if (j.SkillBonuses != null)
                for (int i = 0; i < 5; i++)
                    j.SkillBonuses.SetValues(i, SkillName.Alchemy, 0.0);
        }

        private static void StripArmorAos(BaseArmor a)
        {
            ClearObjectProps(a.Attributes);
            ClearObjectProps(a.ArmorAttributes);

            if (a.SkillBonuses != null)
                for (int i = 0; i < 5; i++)
                    a.SkillBonuses.SetValues(i, SkillName.Alchemy, 0.0);

            a.PhysicalBonus = 0;
            a.FireBonus     = 0;
            a.ColdBonus     = 0;
            a.PoisonBonus   = 0;
            a.EnergyBonus   = 0;
        }

        /// Zera propriedades públicas int/bool, com cache por tipo (menos reflexão).
        private static void ClearObjectProps(object obj)
        {
            if (obj == null) return;

            Type t = obj.GetType();
            PropertyInfo[] props;
            if (!_propCache.TryGetValue(t, out props))
            {
                props = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                _propCache[t] = props;
            }

            for (int i = 0; i < props.Length; i++)
            {
                PropertyInfo p = props[i];
                if (!p.CanWrite) continue;

                Type pt = p.PropertyType;

                try
                {
                    if (pt == typeof(int)) p.SetValue(obj, 0, null);
                    else if (pt == typeof(bool)) p.SetValue(obj, false, null);
                }
                catch { /* ignora não setáveis */ }
            }
        }

        private static void ReplaceItem(Item original, Item replacement)
        {
            if (original == null || replacement == null) return;

            Mobile m = original.Parent as Mobile;
            if (m != null)
            {
                m.RemoveItem(original);
                original.Delete();
                m.EquipItem(replacement);
                return;
            }

            Container c = original.Parent as Container;
            if (c != null)
            {
                replacement.Location = original.Location;
                c.AddItem(replacement);
                original.Delete();
                return;
            }

            replacement.MoveToWorld(original.Location, original.Map);
            original.Delete();
        }
    }
}
