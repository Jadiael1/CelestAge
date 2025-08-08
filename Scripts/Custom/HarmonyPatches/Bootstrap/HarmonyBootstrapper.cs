using System;
using HarmonyLib;

namespace Server.Custom.HarmonyPatches.Bootstrap
{
    public static class HarmonyBootstrapper
    {
        public static void Initialize()
        {
            var harmony = new Harmony("br.custom.servuo.patches");
            harmony.PatchAll();
            Console.WriteLine("[Harmony] Patches aplicados com sucesso.");
        }
    }
}
