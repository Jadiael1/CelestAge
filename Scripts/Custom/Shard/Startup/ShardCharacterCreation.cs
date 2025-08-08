using System;
using Server;
using Server.Mobiles;
using Server.Items;
using Server.Network;
using Server.Engines.Help;

namespace Shard.Startup
{
    public static class ShardCharacterCreation
    {
        public static void Initialize()
        {
            EventSink.CharacterCreated += OnCharacterCreated;
        }

        private static void OnCharacterCreated(CharacterCreatedEventArgs e)
        {
            var m = e.Mobile;
            if (m == null || m.Deleted) return;

            Timer.DelayCall(TimeSpan.Zero, () => ApplyShardStartingLoadout(m));
        }

        private static void ApplyShardStartingLoadout(Mobile m)
        {
            if (m == null || m.Deleted) return;

            m.Backpack?.Delete();

            int shirtHue = GetHueFromLayer(m, Layer.Shirt);
            int pantsHue = GetHueFromLayer(m, Layer.Pants);
            int outerLegsHue = GetHueFromLayer(m, Layer.OuterLegs);
            int shoesHue = GetHueFromLayer(m, Layer.Shoes);
            int apronHue = GetHueFromLayer(m, Layer.Waist);
            int robeHue = GetHueFromLayer(m, Layer.OuterTorso);

            var pack = new Backpack
            {
                Movable = false,
            };
            m.AddItem(pack);

            Timer.DelayCall(TimeSpan.FromSeconds(1.0), () =>
            {
                if (m == null || m.Deleted)
                {
                    return;
                }

                bool isFemale = m.Female;
                bool isGargoyle = m.Race == Race.Gargoyle;

                ClearAllLayers(m);

                if (isGargoyle)
                {
                    ApplyGargoyleLoadout(m, isFemale);
                }
                else
                {
                    ApplyHumanOrElfLoadout(m, isFemale, shirtHue, pantsHue, outerLegsHue, shoesHue, apronHue, robeHue);
                }
            });
            m.AddToBackpack(new Gold(600));




        }

        private static void ApplyHumanOrElfLoadout(Mobile m, bool isFemale, int shirtHue = 313, int pantsHue = 313, int outerLegsHue = 313, int shoesHue = 313, int apronHue = 313, int robeHue = 313)
        {
            Item shirt = new Shirt { Hue = shirtHue, LootType = LootType.Newbied };
            Item legwear = isFemale ? (Item)new Skirt { Hue = outerLegsHue, LootType = LootType.Newbied } : (Item)new ShortPants { Hue = pantsHue, LootType = LootType.Newbied };
            Item apron = new HalfApron { Hue = apronHue };
            Item shoes = new Shoes { Hue = shoesHue, LootType = LootType.Newbied };
            Item robe = new Robe { Hue = robeHue };
            Item dagger = new Dagger() { LootType = LootType.Newbied };
            Item book = new RedBook() { LootType = LootType.Newbied };
            Item spellBook = new Spellbook(); // Heal, Magic Arrow, Night Sight // Cure, Harm, Strength // Fireball, Poison, Teleport // Fire Field, Greater Heal, Lightning 

            // Os demais ficam com status padrão

            TryAddItem(m, shirt);
            TryAddItem(m, legwear);
            TryAddItem(m, shoes);
            TryAddItem(m, robe);
            TryAddItem(m, apron);
            TryAddItem(m, spellBook);

            m.AddToBackpack(dagger);
            m.AddToBackpack(book);
        }

        private static void ApplyGargoyleLoadout(Mobile m, bool isFemale)
        {
            // Loadout básico e coerente para gárgulas
            var robe = new GargishRobe { Hue = 1109 };
            var skirt = new GargishClothKilt { Hue = 1109 };
            var boots = new GargishLeatherLegs { Hue = 2101 };
            var book = new RedBook();
            var dagger = new Dagger();
            Item spellBook = new Spellbook();

            TryAddItem(m, robe);
            TryAddItem(m, skirt);
            TryAddItem(m, boots);
            TryAddItem(m, spellBook);
            m.AddToBackpack(dagger);
            m.AddToBackpack(book);
        }

        private static int GetHueFromLayer(Mobile m, Layer layer)
        {
            var item = m.FindItemOnLayer(layer);
            return item?.Hue ?? 0;
        }

        private static void ClearAllLayers(Mobile m)
        {
            foreach (Layer layer in Enum.GetValues(typeof(Layer)))
            {
                if (layer == Layer.Invalid || layer == Layer.Backpack || layer == Layer.Bank)
                {
                    continue;
                }
                var it = m.FindItemOnLayer(layer);
                it?.Delete();
            }
        }

        private static void TryAddItem(Mobile m, Item it)
        {
            try { m.AddItem(it); } catch { it?.Delete(); }
        }
    }
}
