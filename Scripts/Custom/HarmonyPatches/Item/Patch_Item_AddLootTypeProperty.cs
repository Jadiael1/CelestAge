using System;
using HarmonyLib;

namespace Server.Custom.HarmonyPatches.Item
{
    [HarmonyPatch(typeof(Server.Item), nameof(Server.Item.AddLootTypeProperty))]
    public static class Patch_Item_AddLootTypeProperty
    {

        [HarmonyPrefix]
        public static bool BeforeAddLootTypeProperty(Server.Item __instance, ObjectPropertyList list)
        {
            if (__instance == null)
                return true;

            if (!__instance.DisplayLootType)
                return true;

            var lootType = __instance.LootType;

            if (lootType == LootType.Newbied)
            {
                list.Add(String.Format("{0}", "Newbied"));
            }
            return true;
        }
    }
}