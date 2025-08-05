using System.Collections.Generic;
using Server;
using Server.Items;
using Server.Mobiles;
using Server.ContextMenus;

namespace Shard.Mobiles
{
    public class ShardBlacksmith : BaseVendor
    {
        private readonly List<SBInfo> _sbInfos = new List<SBInfo>();
        protected override List<SBInfo> SBInfos => _sbInfos;

        public override NpcGuild NpcGuild => NpcGuild.BlacksmithsGuild;

        // 🔒 Desabilita completamente treino de skills
        public override bool CanTeach => false;

        [Constructable]
        public ShardBlacksmith() : base("the imperial blacksmith")
        {
            // Skills meramente descritivas (ele NÃO vai treinar)
            SetSkill(SkillName.Blacksmith, 80.0, 100.0);
            SetSkill(SkillName.Tactics, 60.0, 80.0);
            SetSkill(SkillName.ArmsLore, 60.0, 80.0);

            // Não andar (imóvel). Usamos CantWalk; Frozen é mais “duro” e pode bloquear ações.
            CantWalk = true;

            // Opcional: invulnerável
            // Blessed = true;
        }

        public override void InitSBInfo()
        {
            _sbInfos.Add(new SBShardBlacksmith()); // sua tabela de vendas
        }


        public override void OnDoubleClick(Mobile from)
        {
            if (from != null && !from.Deleted && !Deleted)
                Direction = GetDirectionTo(from);
            base.OnDoubleClick(from);
        }

        public override void GetContextMenuEntries(Mobile from, List<ContextMenuEntry> list)
        {
            

            // Gira para o jogador quando o menu for aberto
            if (from != null && !from.Deleted && !Deleted && InRange(from, 4))
            {
                Direction = GetDirectionTo(from);
                // mantém as opções padrão (Buy/Sell/etc.)
                base.GetContextMenuEntries(from, list);
            }

            // (Opcional) você pode adicionar entradas customizadas aqui usando ContextMenuEntry
            // list.Add(new MinhaEntradaCustom(this, from));
        }

        public override void InitOutfit()
        {
            // Limpa camadas relevantes
            ClearLayer(Layer.Helm);
            ClearLayer(Layer.Neck);
            ClearLayer(Layer.Gloves);
            ClearLayer(Layer.InnerTorso);
            ClearLayer(Layer.MiddleTorso);
            ClearLayer(Layer.OuterTorso);
            ClearLayer(Layer.Pants);
            ClearLayer(Layer.Shoes);
            ClearLayer(Layer.Cloak);
            ClearLayer(Layer.Waist);
            ClearLayer(Layer.OneHanded);
            ClearLayer(Layer.TwoHanded);

            // Visual FIXO: Mestre da Forja Imperial (recomendado)
            OutfitImperialMaster();

            // Segurança: se por algum motivo não tiver calçado, garanta botas
            if (FindItemOnLayer(Layer.Shoes) == null)
                AddItem(new Boots());
        }

        // --- padrão único sugerido ---
        private void OutfitImperialMaster()
        {
            // Camada metálica sob o avental (aço escuro/gunmetal)
            AddItem(new ChainChest { Hue = 2405 });
            AddItem(new ChainLegs { Hue = 2405 });

            // Avental e EPI (fuligem + couro escuro)
            AddItem(new FullApron { Hue = 1109 });
            AddItem(new LeatherGloves { Hue = 2101 });

            // Capacete (aço) – mantém identidade visível
            AddItem(new Bascinet { Hue = 2406 });

            // Calçado (couro) e ferramenta “assinatura”
            AddItem(new Boots { Hue = 2101 });
            AddItem(new SmithHammer() { Hue = 2406 }); // manter natural; se quiser: { Hue = 2406 }
        }

        // 🔧 Garante “nascer” parado no local
        public override void OnAfterSpawn()
        {
            base.OnAfterSpawn();

            CantWalk = true;
            Home = Location;
            RangeHome = 0;
        }

        // 🎤 Falas: aceitar “comprar/buy” e “vender/sell”
        public override bool HandlesOnSpeech(Mobile from)
        {
            // Só processa fala de quem está perto
            return from != null && InRange(from, 4);
        }

        public override void OnSpeech(SpeechEventArgs e)
        {
            // Deixa o comportamento padrão rodar (saudações, etc.)
            base.OnSpeech(e);

            if (e.Handled)
                return;

            var from = e.Mobile;
            if (from == null || !from.Alive || !InRange(from, 4))
                return;

            // Helper: virar para o jogador sem se mover
            if (from != null && from.Alive && InRange(from, 4) && from != null || !Deleted)
            {
                Direction = GetDirectionTo(from);
            }


            var text = e.Speech.ToLowerInvariant();

            // 🛒 Abrir shop com "comprar" ou "buy"
            if (text.Contains("comprar") || text.Contains("buy"))
            {
                VendorBuy(from);
                e.Handled = true;
                return;
            }

            // 💰 (Opcional) vender itens ao vendor com "vender" ou "sell"
            if (text.Contains("vender") || text.Contains("sell"))
            {
                VendorSell(from);
                e.Handled = true;
                return;
            }

            // ❌ Não oferecer treino nem responder a "train"/"aprender"
            // Como CanTeach=false, o BaseVendor não deverá abrir fluxo de ensino.
        }

        public ShardBlacksmith(Serial serial) : base(serial) { }

        public override void Serialize(GenericWriter writer)
        {
            base.Serialize(writer);
            writer.Write(0); // version
        }

        public override void Deserialize(GenericReader reader)
        {
            base.Deserialize(reader);
            int version = reader.ReadInt();
            // Reafirma estado após load (caso um save antigo não tenha persistido flags)
            CantWalk = true;
        }

        private void ClearLayer(Layer layer)
        {
            Item it = FindItemOnLayer(layer);
            if (it != null) it.Delete();
        }
    }
}
