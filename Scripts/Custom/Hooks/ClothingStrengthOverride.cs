using Server;
using Server.Items;

namespace Shard.Hooks
{
    public class ClothingStrengthOverride
    {
        public static void Initialize()
        {
            EventSink.ItemCreated += OnItemCreated;
        }

        private static void OnItemCreated(ItemCreatedEventArgs e)
        {
            if (e?.Item is BaseClothing clothing)
            {
                // Remove requirement de força
                clothing.StrRequirement = 0;
            }
        }
    }
}
