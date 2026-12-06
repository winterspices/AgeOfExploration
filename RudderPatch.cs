using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace exploration
{
    internal class RudderPatch
    {
        public static int index = -1;

        [HarmonyPatch(typeof(ShipyardPartsInstaller))]
        public static class ShipyardPartsInstallerPatches
        {
            [HarmonyPrefix]
            [HarmonyPatch("ChangeOrderedOption")]
            public static void Prefix(int partIndex, BoatPartsOrder ___currentOrder, BoatCustomParts ___currentParts)
            {
                int selected = ___currentOrder.orderedOptions[partIndex];

                GameObject option = ___currentParts.availableParts[partIndex].partOptions[selected].gameObject;
                GPButtonSteeringWheel component = option.GetComponentInChildren<GPButtonSteeringWheel>(true);

                if (component)
                {
                    Transform visual = component.attachedRudder.gameObject.GetComponent<Rudder>().rudderGraphicsFix;

                    if (visual)
                    {
                        Debug.Log($"Disabing rudder connected to: {component.gameObject.name}");
                        visual.gameObject.SetActive(false);
                    }
                }

                index = partIndex;
            }

            [HarmonyPostfix]
            [HarmonyPatch("ChangeOrderedOption")]
            public static void Postfix(int partIndex, BoatPartsOrder ___currentOrder, BoatCustomParts ___currentParts)
            {
                int selected = ___currentOrder.orderedOptions[partIndex];

                GameObject option = ___currentParts.availableParts[partIndex].partOptions[selected].gameObject;
                GPButtonSteeringWheel component = option.GetComponentInChildren<GPButtonSteeringWheel>(true);

                if (component)
                {
                    Transform visual = component.attachedRudder.gameObject.GetComponent<Rudder>().rudderGraphicsFix;

                    if (visual)
                    {
                        Debug.Log($"Enabling rudder connected to: {component.gameObject.name}");
                        visual.gameObject.SetActive(true);
                    }
                }
            }

            [HarmonyPostfix]
            [HarmonyPatch("ResetOrder")]
            public static void ResetOrderPostfix(BoatPartsOrder ___currentOrder, BoatCustomParts ___currentParts)
            {
                if (index > -1)
                {
                    int currentlySelectedValue = ___currentOrder.orderedOptions[index];

                    List<BoatPartOption> options = ___currentParts.availableParts[index].partOptions;

                    // if option.index is currentlySelectedValue then enable rudder graphics fix
                    // if not, disable it
                    for (int i = 0; i < options.Count; i++)
                    {
                        GameObject ob = options[i].gameObject;
                        GPButtonSteeringWheel component = ob.GetComponentInChildren<GPButtonSteeringWheel>(true);

                        if (component)
                        {
                            Transform visual = component.attachedRudder.gameObject.GetComponent<Rudder>().rudderGraphicsFix;

                            if (visual)
                            {
                                visual.gameObject.SetActive(i == currentlySelectedValue);
                            }
                        }
                    }

                    index = -1;
                }
            }
        }

        //[HarmonyPatch(typeof(BoatPart))]
        //public static class BoatPartPatches
        //{
        //    [HarmonyPostfix]
        //    [HarmonyPatch("SetOptionEnabled")]
        //    public static void Postfix(BoatPart __instance, int i, bool state)
        //    {
        //        GameObject ob = __instance.partOptions[i].gameObject;
        //        GPButtonSteeringWheel component = ob.GetComponentInChildren<GPButtonSteeringWheel>(true);

        //        if (component)
        //        {
        //            Transform visual = component.attachedRudder.gameObject.GetComponent<Rudder>().rudderGraphicsFix;

        //            if (visual)
        //            {
        //                visual.gameObject.SetActive(state);
        //            }
        //        }
        //    }
        //}

        [HarmonyPatch(typeof(Shipyard))]
        public static class ShipyardPatches
        {
            [HarmonyPostfix]
            [HarmonyPatch("AdmitShip")]
            public static void Postfix(Shipyard __instance, GameObject ship)
            {

                GPButtonSteeringWheel[] components = ship.GetComponentsInChildren<GPButtonSteeringWheel>(true);

                foreach (GPButtonSteeringWheel component in components)
                {
                    component.currentInput = 0f;
                }
            }
        }
    }
}