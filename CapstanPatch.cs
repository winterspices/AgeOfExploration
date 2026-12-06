using HarmonyLib;
using UnityEngine;

namespace exploration
{
    internal class CapstanPatch
    {
        [HarmonyPatch(typeof(GPButtonRopeWinch))]
        public static class GPButtonRopeWinchPatch 
        {
            [HarmonyPostfix]
            [HarmonyPatch("OnActivate")]
            public static void Activate(GPButtonRopeWinch __instance)
            {
                if (GameState.currentBoat.name == "boat cagafuego" && __instance.name == "capstan")
                {
                    Debug.Log("Attaching leverage sticks to capstan");

                    __instance.transform.Find("sticks").gameObject.SetActive(true);
                }
            }
        }

        [HarmonyPatch(typeof(GoPointerButton))]
        public static class GoPointerButtonPatch
        {
            [HarmonyPostfix]
            [HarmonyPatch("UnStickyClick")]
            public static void UnSticky(GoPointerButton __instance)
            {
                if (GameState.currentBoat.name == "boat cagafuego" && __instance.name == "capstan")
                {
                    Debug.Log("Removing leverage sticks from capstan");

                    GameState.currentBoat.Find("structure_container/ANCHOR/capstan/sticks").gameObject.SetActive(false);
                }
            }
        }
    }
}