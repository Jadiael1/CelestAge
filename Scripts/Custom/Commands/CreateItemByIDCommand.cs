using System;
using Server;
using Server.Commands;
using Server.Items;

namespace Server.Custom.Commands
{
    public class CreateItemByIDCommand
    {
        public static void Initialize()
        {
            CommandSystem.Register("Create", AccessLevel.Administrator, OnCommand);
        }

        [Usage("Create <0xID>")]
        [Description("Cria um item gráfico estático (Static) com base no ID hexadecimal.")]
        private static void OnCommand(CommandEventArgs e)
        {
            if (e.Length != 1)
            {
                e.Mobile.SendMessage(0x22, "Uso: [Create <0xID>]");
                return;
            }

            if (!TryParseHex(e.GetString(0), out int itemID))
            {
                e.Mobile.SendMessage(0x22, "ID inválido. Use formato hexadecimal. Ex: 0x25EA");
                return;
            }

            try
            {
                // ✅ usando o construtor com dois parâmetros para evitar ambiguidade
                Static item = new Static(itemID, 1);
                item.MoveToWorld(e.Mobile.Location, e.Mobile.Map);
                e.Mobile.SendMessage(0x44, $"Item 0x{itemID:X4} criado com sucesso.");
            }
            catch (Exception ex)
            {
                e.Mobile.SendMessage(0x22, $"Erro ao criar item: {ex.Message}");
            }
        }

        private static bool TryParseHex(string hex, out int value)
        {
            value = 0;
            try
            {
                if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                    value = Convert.ToInt32(hex, 16);
                else
                    value = int.Parse(hex);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
