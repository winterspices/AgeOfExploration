using HarmonyLib;
using UnityEngine;
using System.Linq;
using System.Collections.Generic;

namespace exploration
{
    [HarmonyPatch(typeof(Port))]
    public class IslandPortPatcher
    {
        [HarmonyPrefix]
        [HarmonyPatch("Start")]
        public static bool StartPatch(Port __instance, ref Port[] ___destinationPorts)
        {
            if (__instance.name == "port O 68 (huelva)")
            {
                List<Port> ports = GameObject.FindObjectsOfType<Port>().ToList();

                ___destinationPorts[0] = ports.FirstOrDefault(p => p.name == "port A0 (Gold Rock)");
                ___destinationPorts[1] = ports.FirstOrDefault(p => p.name == "port E 9 (Dragon cliffs)");
                ___destinationPorts[2] = ports.FirstOrDefault(p => p.name == "port M 15 Fort");
            }

            return true;
        }
    }
}
