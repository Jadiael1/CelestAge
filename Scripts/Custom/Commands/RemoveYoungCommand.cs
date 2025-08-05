using System;
using Server;
using Server.Commands;
using Server.Mobiles;
using Server.Targeting;

namespace Server.Custom.Commands
{
    public class RemoveYoungCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("RemoveYoung", AccessLevel.Administrator, RemoveYoung_OnCommand);
        }

        [Usage("RemoveYoung")]
        [Description("Remove o status [Young] de si mesmo ou de outro jogador.")]
        private static void RemoveYoung_OnCommand(CommandEventArgs e)
        {
            e.Mobile.SendMessage("Selecione o jogador que terá o status [Young] removido.");
            e.Mobile.Target = new RemoveYoungTarget();
        }

        private class RemoveYoungTarget : Target
        {
            public RemoveYoungTarget() : base(-1, false, TargetFlags.None) { }

            protected override void OnTarget(Mobile from, object targeted)
            {
                if (targeted is PlayerMobile pm)
                {
                    if (pm.Young)
                    {
                        pm.Young = false;
                        from.SendMessage($"O status [Young] foi removido de {pm.Name}.");
                        pm.SendMessage("Seu status [Young] foi removido por um administrador.");
                    }
                    else
                    {
                        from.SendMessage($"{pm.Name} já não possui o status [Young].");
                    }
                }
                else
                {
                    from.SendMessage("O alvo não é um jogador válido.");
                }
            }
        }
    }
}
