using HarmonyLib;
using UnityEngine;

namespace exploration
{
    [HarmonyPatch(typeof(Mast))]
    public class OpaqueSailPatch
    {
        [HarmonyPostfix]
        [HarmonyPatch("AttachInitialSail")]
        public static void Postfix(Mast __instance)
        {
            foreach (GameObject sail in __instance.sails)
            {
                Main.UpdateShaders(sail.transform);
            }
        }
    }
}
