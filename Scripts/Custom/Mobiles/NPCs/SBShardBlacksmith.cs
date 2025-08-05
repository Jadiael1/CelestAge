using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Mobiles;

namespace Shard.Mobiles
{
    // Define a lista do que o vendedor compra/vende
    public class SBShardBlacksmith : SBInfo
    {
        private readonly List<GenericBuyInfo> _buy = new List<GenericBuyInfo>();
        private readonly IShopSellInfo _sell = new InternalSellInfo();

        public override IShopSellInfo SellInfo => _sell;
        public override List<GenericBuyInfo> BuyInfo => _buy;

        public SBShardBlacksmith()
        {
            // --------- ITENS À VENDA (COMPRADOS PELO PLAYER) ---------
            // Ferramentas
            _buy.Add(new GenericBuyInfo(typeof(SmithHammer), 30, 20, 0x13E3, 0)); // martelo
            _buy.Add(new GenericBuyInfo(typeof(Tongs),      20, 20, 0xFBB,  0)); // tenaz

            // Recursos (use os tipos do ServUO disponíveis)
            _buy.Add(new GenericBuyInfo(typeof(IronIngot),  8,  500, 0x1BF2, 0)); // ferro
            // Adicione outros ingots se quiser:
            // _buy.Add(new GenericBuyInfo(typeof(DullCopperIngot), 16, 500, 0x1BF2, 2419));

            // Containers metálicos (exemplos pedidos)
            _buy.Add(new GenericBuyInfo(typeof(MetalChest),        250, 10, 0x9AB,  0)); // baú de metal
            _buy.Add(new GenericBuyInfo(typeof(MetalGoldenChest),  400, 10, 0xE41,  0)); // baú de metal dourado

            // Armaduras/armas próprias do seu shard podem entrar aqui futuramente
            // _buy.Add(new GenericBuyInfo(typeof(SuaArmaduraCustom), 1500, 5, <itemID>, <hue>));
        }

        // --------- O QUE O VENDEDOR COMPRA DO PLAYER (opcional) ---------
        private class InternalSellInfo : GenericSellInfo
        {
            public InternalSellInfo()
            {
                // Se quiser que o vendor compre algo do player, adicione aqui:
                // Add(typeof(IronIngot), 4);
                // Add(typeof(SmithHammer), 10);
                // Caso contrário, deixe vazio para "não comprar nada"
            }
        }
    }
}
