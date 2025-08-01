using System;
using System.Collections.Generic;
using System.Reflection;
using Server;
using Server.Items;

namespace Shard.Core
{
    // Desabilita as resistências elementares fornecidas por ARMADURAS (BaseArmor),
    // mantendo PHYSICAL (AR) por padrão. Sem tocar no core.
    public static class ArmorElementalNullifier
    {
        // Config
        private static readonly bool KeepPhysical = true; // true = mantém Physical (AR). false = zera também.
        private static readonly TimeSpan Tick = TimeSpan.FromSeconds(2);
        private const int BatchSize = 200;

        // Estado
        private static bool _running;
        private static List<Mobile> _mobSnapshot = new List<Mobile>();
        private static int _cursor = 0;
        private static DateTime _snapshotAt = DateTime.MinValue;
        private static readonly TimeSpan SnapshotTTL = TimeSpan.FromSeconds(30);

        // Mods ativos por ARMOR.Serial
        private static readonly Dictionary<Serial, List<ResistanceMod>> _modsByArmor = new Dictionary<Serial, List<ResistanceMod>>();
        // Para limpeza: armadura -> mobile que recebeu mods
        private static readonly Dictionary<Serial, Mobile> _ownerByArmor = new Dictionary<Serial, Mobile>();

        public static void Initialize()
        {
            new Worker().Start();
        }

        private class Worker : Timer
        {
            public Worker() : base(TimeSpan.FromSeconds(5), Tick)
            {
                Priority = TimerPriority.TwoFiftyMS;
            }

            protected override void OnTick()
            {
                if (_running) return;
                _running = true;

                try
                {
                    // Refaz snapshot de Móbiles periodicamente
                    if (_mobSnapshot.Count == 0 || _cursor >= _mobSnapshot.Count || (DateTime.UtcNow - _snapshotAt) > SnapshotTTL)
                    {
                        _mobSnapshot = new List<Mobile>(World.Mobiles.Values);
                        _cursor = 0;
                        _snapshotAt = DateTime.UtcNow;
                    }

                    int end = Math.Min(_cursor + BatchSize, _mobSnapshot.Count);

                    // Colete os ARMORS atualmente equipados e aplique mods
                    HashSet<Serial> seenArmorsThisTick = new HashSet<Serial>();

                    for (int i = _cursor; i < end; i++)
                    {
                        Mobile m = _mobSnapshot[i];
                        if (m == null || m.Deleted) continue;

                        // percorre layers usuais de armor
                        TryHandleArmor(m, Layer.InnerTorso, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.MiddleTorso, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.OuterTorso, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.Pants, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.Arms, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.Gloves, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.Neck, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.Helm, seenArmorsThisTick);
                        TryHandleArmor(m, Layer.Shoes, seenArmorsThisTick); // algumas botas são armor em certos pacotes
                        // se usar shields como armor:
                        TryHandleArmor(m, Layer.TwoHanded, seenArmorsThisTick);
                    }

                    // Remove mods de armaduras que NÃO foram vistas neste tick (foram desequipadas / sumiram)
                    List<Serial> toRemove = new List<Serial>();
                    foreach (KeyValuePair<Serial, Mobile> kv in _ownerByArmor)
                    {
                        if (!seenArmorsThisTick.Contains(kv.Key))
                            toRemove.Add(kv.Key);
                    }

                    for (int r = 0; r < toRemove.Count; r++)
                    {
                        Serial armorSerial = toRemove[r];
                        RemoveMods(armorSerial);
                    }

                    _cursor = end;
                }
                finally
                {
                    _running = false;
                }
            }
        }

        private static void TryHandleArmor(Mobile m, Layer layer, HashSet<Serial> seen)
        {
            Item it = m.FindItemOnLayer(layer);
            BaseArmor a = it as BaseArmor;
            if (a == null) return;

            // Itens whitelisted NÃO são afetados.
            if (ItemPropertyPolicy.IsWhitelisted(a))
            {
                // Se por acaso tinham mods antigos (mudou whitelist), remove.
                if (_modsByArmor.ContainsKey(a.Serial)) RemoveMods(a.Serial);
                return;
            }

            // Marca como visto
            seen.Add(a.Serial);

            // Se já aplicado e mesmo dono, não refaz.
            Mobile currentOwner;
            if (_ownerByArmor.TryGetValue(a.Serial, out currentOwner))
            {
                if (currentOwner == m) return; // já aplicado para esse dono
                // se o dono mudou, remove dos antigos mods primeiro
                RemoveMods(a.Serial);
            }

            // Calcula resistências da peça
            int phys = GetArmorRes(a, "Physical");
            int fire = GetArmorRes(a, "Fire");
            int cold = GetArmorRes(a, "Cold");
            int pois = GetArmorRes(a, "Poison");
            int ener = GetArmorRes(a, "Energy");

            List<ResistanceMod> mods = new List<ResistanceMod>(5);

            // Só anulamos o que você desejar; por padrão, MANTEMOS Physical (AR)
            if (!KeepPhysical && phys != 0)
                mods.Add(new ResistanceMod(ResistanceType.Physical, -phys));
            if (fire != 0)
                mods.Add(new ResistanceMod(ResistanceType.Fire, -fire));
            if (cold != 0)
                mods.Add(new ResistanceMod(ResistanceType.Cold, -cold));
            if (pois != 0)
                mods.Add(new ResistanceMod(ResistanceType.Poison, -pois));
            if (ener != 0)
                mods.Add(new ResistanceMod(ResistanceType.Energy, -ener));

            for (int i = 0; i < mods.Count; i++)
                m.AddResistanceMod(mods[i]);

            if (mods.Count > 0)
            {
                _modsByArmor[a.Serial] = mods;
                _ownerByArmor[a.Serial] = m;
            }
        }

        private static int GetArmorRes(BaseArmor a, string which)
        {
            // Tenta propriedades agregadas (Ex.: FireResistance). Se não houver, soma Base + Bonus.
            int total = 0;

            // 1) Tentativa direta: "<Which>Resistance"
            PropertyInfo p = a.GetType().GetProperty(which + "Resistance", BindingFlags.Public | BindingFlags.Instance);
            if (p != null && p.CanRead && p.PropertyType == typeof(int))
            {
                try { total = (int)p.GetValue(a, null); return total; } catch { /*fallback*/ }
            }

            // 2) Fallback: "Base<Which>Resistance" + "<Which>Bonus"
            PropertyInfo pBase = a.GetType().GetProperty("Base" + which + "Resistance", BindingFlags.Public | BindingFlags.Instance);
            PropertyInfo pBonus = a.GetType().GetProperty(which + "Bonus", BindingFlags.Public | BindingFlags.Instance);

            int b = 0, bonus = 0;
            if (pBase != null && pBase.CanRead && pBase.PropertyType == typeof(int))
                try { b = (int)pBase.GetValue(a, null); } catch { }
            if (pBonus != null && pBonus.CanRead && pBonus.PropertyType == typeof(int))
                try { bonus = (int)pBonus.GetValue(a, null); } catch { }

            total = b + bonus;
            return total;
        }

        private static void RemoveMods(Serial armorSerial)
        {
            List<ResistanceMod> mods;
            Mobile owner;

            if (_modsByArmor.TryGetValue(armorSerial, out mods))
            {
                if (_ownerByArmor.TryGetValue(armorSerial, out owner) && owner != null && !owner.Deleted)
                {
                    for (int i = 0; i < mods.Count; i++)
                    {
                        try { owner.RemoveResistanceMod(mods[i]); } catch { }
                    }
                }
                _modsByArmor.Remove(armorSerial);
            }

            if (_ownerByArmor.ContainsKey(armorSerial))
                _ownerByArmor.Remove(armorSerial);
        }
    }
}
