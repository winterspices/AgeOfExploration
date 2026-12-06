using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace exploration
{
    internal class WhipstaffPatch 
    {
        [HarmonyPatch(typeof(GPButtonSteeringWheel))]
        public static class GPButtonSteeringWheelPatches
        {
            [HarmonyPrefix]
            [HarmonyPatch("RudderToWheelAngle")]
            public static bool RudderToWheelAnglePatch(GPButtonSteeringWheel __instance, Rudder ___rudder, ref float __result)
            {
                if (__instance.name == "whipstaff" && __instance.attachedRudder.connectedBody.name == "BOAT ASTURIAS (227)(Clone)")
                {
                    float angle = Mathf.Abs(___rudder.currentAngle);
                    bool negative = ___rudder.currentAngle < 0f;

                    // weird glitches at the extremeties
                    if (angle > 30f)
                        angle = 30f;

                    // rotation
                    float rotation = 0f;
                    float height = 0f;

                    if (angle <= 10f)
                    {
                        rotation = Mathf.Lerp(0, 20f, angle / 10f) * (negative ? -1 : 1);
                        height = Mathf.Lerp(4.03f, 4.01f, angle / 10f);
                    }
                    else if (angle <= 20f)
                    {
                        rotation = Mathf.Lerp(20f, 40f, (angle - 10f) / 10f) * (negative ? -1 : 1);
                        height = Mathf.Lerp(4.01f, 3.56f, (angle - 10f) / 10f);
                    }
                    else if (angle <= 30f)
                    {
                        rotation = Mathf.Lerp(40f, 67.5f, (angle - 20f) / 10f) * (negative ? -1 : 1);
                        height = Mathf.Lerp(3.56f, 3f, (angle - 20f) / 10f);
                    }

                    __instance.transform.localPosition = new Vector3(-7.399f, 0f, height);
                    __result = rotation;
                    return false;
                }

                else if (__instance.name == "whipstaff" && __instance.attachedRudder.connectedBody.name == "BOAT CAGAFUEGO (232)(Clone)")
                {
                    float angle = Mathf.Abs(___rudder.currentAngle);
                    bool negative = ___rudder.currentAngle < 0f;

                    // weird glitches at the extremeties
                    if (angle > 30f)
                        angle = 30f;

                    // rotation
                    angle *= 1.67f;
                    float height = -0.00045f * angle * angle;

                    __instance.transform.localPosition = new Vector3(-14.5785f, -0.009028f, 6.63288f + height);
                }

                return true;
            }
        }
    }
}