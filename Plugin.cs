using BepInEx;
using HarmonyLib;
using System.Reflection;
using UnityEngine;

namespace exploration
{
    [BepInPlugin("com.winter.ageofexploration", "Age of Exploration", "0.3.1")]
    [BepInDependency("com.winter.customislandapi")]
    public class Plugin : BaseUnityPlugin
    {
        public const string pluginGuid = "com.winter.ageofexploration";
        public const string pluginName = "Age of Exploration";
        public const string pluginVersion = "0.3.1";

        private void Awake()
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.winter.ageofexploration");
        }

        private void Update()
        {
            // if (Input.GetKeyDown(KeyCode.P))
            // {
            //     Main.UpdateShaders(Main.huelva.transform);
            // }
        }
    }
}
