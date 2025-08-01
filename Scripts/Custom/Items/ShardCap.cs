using Server;
using Server.Items;

namespace Shard.Items
{
    [Flipable(0x1715, 0x1716)] // Cap
    public class ShardCap : BaseClothing
    {
        [Constructable]
        public ShardCap() : base(0x1715, Layer.Helm)
        {
            Weight = 1.0;
            Name = "Cap";
        }

        public ShardCap(Serial s) : base(s) { }

        // MOSTRA apenas: Name, Blessed (se for), e Weight.
        public override void GetProperties(ObjectPropertyList list)
        {
            // NÃO chamar base.GetProperties(list); // evita Strength Requirement e qualquer outra linha padrão

            base.AddNameProperty(list);

            if (LootType == LootType.Blessed)
            {
                // "blessed"
                list.Add(1041362);
            }

            base.AddWeightProperty(list);
        }

        public override void Serialize(GenericWriter w)
        {
            base.Serialize(w);
            w.Write(0); // version
        }

        public override void Deserialize(GenericReader r)
        {
            base.Deserialize(r);
            _ = r.ReadInt(); // version
        }
    }
}
