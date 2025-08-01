using Server;
using Server.Items;

namespace Shard.Items
{
    public class DecorativeClothing : BaseClothing
    {
        public DecorativeClothing(int itemID, Layer layer) : base(itemID, layer)
        {
            Weight = 1.0;
        }

        [Constructable]
        public DecorativeClothing() : base(0x1, Layer.InnerTorso) { }

        public DecorativeClothing(Serial s) : base(s) { }

        public override void GetProperties(ObjectPropertyList list)
        {
            base.AddNameProperty(list);
            if (LootType == LootType.Blessed) list.Add(1041362); // "blessed"
            base.AddWeightProperty(list);
        }

        public override void Serialize(GenericWriter w){ base.Serialize(w); w.Write(0); }
        public override void Deserialize(GenericReader r){ base.Deserialize(r); r.ReadInt(); }
    }
}
