using System;
using Server;
using Server.Items;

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
            LockAllLayers(m);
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
            m.Backpack.DropItem(new Gold(600) { Location = new Point3D(63, 127, 0) });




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
            Spellbook spellBook = new Spellbook(); // Heal, Magic Arrow, Night Sight // Cure, Harm, Strength // Fireball, Poison, Teleport // Fire Field, Greater Heal, Lightning
            FillStartingMagery(spellBook);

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
            Item innerTorso = isFemale ? (Item) new FemaleGargishClothChest { Hue = 313, LootType = LootType.Newbied } :  (Item) new MaleGargishClothChest { Hue = 313, LootType = LootType.Newbied };
            Item gloves = isFemale ? (Item)new FemaleGargishClothKilt { Hue = 313, LootType = LootType.Newbied } : (Item)new MaleGargishClothKilt { Hue = 313, LootType = LootType.Newbied };
            GargoyleClothLegs pants = new GargoyleClothLegs { Hue = 313, LootType = LootType.Newbied };
            GargishRobe outerTorso = new GargishRobe { Hue = 313 };
            GargishApron waist = new GargishApron { Hue = 313 };
            RedBook redBook = new RedBook() { LootType = LootType.Newbied, Location = new Point3D(0, 90, 0) };
            GargishDagger dagger = new GargishDagger() { LootType = LootType.Newbied, Location = new Point3D(0, 0, 0) };
            Spellbook firstValid = new Spellbook() { Location = new Point3D(44, 130, 0) };
            FillStartingMagery(firstValid);

            TryAddItem(m, innerTorso);
            TryAddItem(m, gloves);
            TryAddItem(m, pants);
            TryAddItem(m, outerTorso);
            TryAddItem(m, waist);
            m.Backpack.DropItem(redBook);
            m.Backpack.DropItem(dagger);
            TryAddItem(m, firstValid);
        }

        private static int GetHueFromLayer(Mobile m, Layer layer)
        {
            var item = m.FindItemOnLayer(layer);
            return item?.Hue ?? 0;
        }

        private static void LockAllLayers(Mobile m)
        {
            foreach (Layer layer in Enum.GetValues(typeof(Layer)))
            {
                if (layer == Layer.Invalid || layer == Layer.Backpack || layer == Layer.Bank)
                {
                    continue;
                }
                var it = m.FindItemOnLayer(layer);
                if (it != null)
                {
                    it.Movable = false;
                    it.Visible = false;
                }
            }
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
            try
            {
                m.AddItem(it);
            }
            catch
            {
                Console.WriteLine("Item não foi equipado: " + it.Name);
                it?.Delete();
            }
        }

        private static void FillStartingMagery(Spellbook sb)
        {
            // IDs desejados (1..64). Bit = (id - 1)
            int[] ids = { 4, 5, 6, 11, 12, 16, 18, 20, 22, 28, 29, 30 };

            ulong mask = 0;
            foreach (var id in ids)
                mask |= 1UL << (id - 1);

            sb.Content = mask; // define exatamente esse conjunto
            sb.InvalidateProperties();
        }
    }
}
