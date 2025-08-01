using Server;
using Server.Items;

namespace Shard.Core
{
    public static class CosmeticWearableFactory
    {
        public static bool TryMakeClothFor(Item item, out Item replacement)
        {
            replacement = null;

            // 1) Armor que "deveria ser roupa"
            BaseArmor armor = item as BaseArmor;
            if (armor != null && ItemPropertyPolicy.IsArmorThatShouldBeCloth(item))
            {
                var cloth = new Shard.Items.DecorativeClothing(armor.ItemID, armor.Layer)
                {
                    Hue = armor.Hue,
                    Name = armor.Name,
                    Movable = armor.Movable
                };
                replacement = cloth;
                return true;
            }

            // 2) Qualquer BaseClothing que deva ter tooltip decorativo
            BaseClothing clothing = item as BaseClothing;
            if (clothing != null && ItemPropertyPolicy.IsClothingThatShouldUseDecorativeTooltip(item))
            {
                var deco = new Shard.Items.DecorativeClothing(clothing.ItemID, clothing.Layer)
                {
                    Hue = clothing.Hue,
                    Name = clothing.Name,
                    Movable = clothing.Movable,
                    LootType = clothing.LootType
                };
                replacement = deco;
                return true;
            }

            return false;
        }
    }
}
