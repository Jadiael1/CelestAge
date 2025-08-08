
using HarmonyLib;
using Server;
using Server.Items;
using System;

namespace Server.Custom.HarmonyPatches.Mobile
{
    [HarmonyPatch(typeof(Server.Mobile), nameof(Server.Mobile.EquipItem))]
    public static class Patch_Mobile_EquipItem
    {

        private static readonly Random _rand = new Random();

        private static readonly (int Start, int End)[] SafeRanges = { (2, 128), (500, 525), (1000, 1001) };

        private static bool IsSafeHue(int hue) => Array.Exists(SafeRanges, r => hue >= r.Start && hue <= r.End);

        private static readonly int[] SafeHues =
        {
            2,3,5,10,11,13,15,20,33,38,
            42,44,48,53,55,61,73,80,81,83,
            90,94,97,100,115,117,120,128
        };

        [HarmonyPrefix]
        public static bool BeforeEquipItem(Server.Mobile __instance, Server.Item item)
        {
            if (__instance == null || item == null || item.Deleted)
                return true;

            if (__instance is Server.Mobiles.PlayerMobile && item is DeathRobe dr)
            {
                int hue;
                do
                {
                    hue = SafeHues[_rand.Next(SafeHues.Length)];
                    // hue = _rand.Next(2, 1001);
                } while (!IsSafeHue(hue));

                dr.Delete();

                var robe = new Robe
                {
                    Hue = hue,
                    LootType = LootType.Regular
                };
                __instance.EquipItem(robe);
                return false;
            }
            return true;
        }
    }
}
