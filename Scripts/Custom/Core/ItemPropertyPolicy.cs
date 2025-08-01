using System;
using System.Collections.Generic;
using Server;
using Server.Items;

namespace Shard.Core
{
    public static class ItemPropertyPolicy
    {
        // Tipos que PODEM manter atributos (adicione os seus especiais aqui)
        private static readonly HashSet<Type> White = new HashSet<Type>()
        {
            // typeof(ImperialRing), typeof(RelicSword),
        };

        public static bool IsWhitelisted(Item i)
        {
            return i != null && White.Contains(i.GetType());
        }

        // Itens que visualmente são "roupa", mas no ServUO herdaram de Armor
        public static bool IsArmorThatShouldBeCloth(Item i)
        {
            // ajuste conforme precise (ex.: WizardsHat, Kasa, JesterHat etc.)
            return i is Cap || i is WizardsHat;
        }

        public static bool IsClothingThatShouldUseDecorativeTooltip(Item i)
        {
            // Toda roupa (BaseClothing), exceto se já for DecorativeClothing, e não estiver na whitelist
            return i is BaseClothing && !(i is Shard.Items.DecorativeClothing) && !IsWhitelisted(i);
        }
    }
}
