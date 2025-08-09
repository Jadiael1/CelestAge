using System;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Server.Items
{
 
    [FlipableAttribute(0x0305, 0x0306)]
    public class GargoyleClothLegs : BaseClothing
    {

        public override Race RequiredRace { get { return Race.Gargoyle; } }

        public override bool CanBeWornByGargoyles { get { return true; } }

        [Constructable]
        public GargoyleClothLegs() : this(0) { }

        [Constructable]
        public GargoyleClothLegs(int hue) : base(0x305, Layer.Pants, hue)
        {
            Weight = 2.0;
            Hue = hue;
            LootType = LootType.Regular;
        }

        public GargoyleClothLegs(Serial serial) : base(serial)
        {
        }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write((int)0);
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
        }
    }
}
