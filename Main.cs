using CustomIslandAPI;
using HarmonyLib;
using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace exploration
{
    internal class Main
    {
        public static GameObject santa;
        public static GameObject santaAsset;
        public static GameObject embarkSanta;

        public static GameObject asturias;
        public static GameObject asturiasAsset;
        public static GameObject embarkAsturias;

        public static GameObject cagafuego;
        public static GameObject cagafuegoAsset;
        public static GameObject embarkCagafuego;

        public static GameObject huelva;
        public static GameObject huelvaAsset;
        public static GameObject huelvaShelf;
        public static GameObject huelvaShelfAsset;

        public static GameObject bookmark;
        public static GameObject bookmarkAsset;

        public static GameObject occidaraRegionAsset;

        public static bool aoeInstalled;

        [HarmonyPatch(typeof(FloatingOriginManager))]
        public static class FloatingOriginManagerPatches
        {
            [HarmonyPrefix]
            [HarmonyPatch("Start")]
            public static void StartPatch(FloatingOriginManager __instance)
            {
                if (__instance.name == "_shifting world")
                {
                    LoadAssets();

                    if (santaAsset)
                    {
                        try
                        {
                            santa = UnityEngine.Object.Instantiate<GameObject>(santaAsset, __instance.transform);
                            embarkSanta = GameObject.Find("WALK boat santa maria");

                            Transform cols = GameObject.Find("walk cols").transform;

                            embarkSanta.transform.SetParent(cols);
                            embarkSanta.transform.localPosition = new Vector3(-450f, 0f, -200f);

                            // refresh all the shaders
                            UpdateShaders(santa.transform);

                            // rotate it at siren song
                            santa.transform.localRotation = Quaternion.Euler(0f, -104f, 0f);

                            // moor the ship up
                            Transform frontMoor = GameObject.Find("island 21 M (Siren Song)/dock_mooring M (3)").transform;
                            Transform backMoor = GameObject.Find("island 21 M (Siren Song)/dock_mooring M (2)").transform;

                            santa.GetComponent<BoatMooringRopes>().mooringFront = frontMoor;
                            santa.GetComponent<BoatMooringRopes>().mooringBack = backMoor;

                            Debug.LogWarning("[Age of Exploration] Santa Maria loaded");
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[Age of Exploration] Could not load Santa Maria due to exception:\n{e}");
                        }
                    }

                    if (asturiasAsset)
                    {
                        try
                        {
                            asturias = UnityEngine.Object.Instantiate<GameObject>(asturiasAsset, __instance.transform);
                            embarkAsturias = asturias.transform.Find("WALK boat asturias").gameObject;

                            Transform cols = GameObject.Find("walk cols").transform;

                            embarkAsturias.transform.SetParent(cols);
                            embarkAsturias.transform.localPosition = new Vector3(-550f, 0f, -200f);

                            // refresh all shaders
                            UpdateShaders(asturias.transform);

                            // rotate it at eastwind
                            asturias.transform.localRotation = Quaternion.Euler(0f, 85f, 0f);

                            // attach custom doors
                            Transform ab = asturias.GetComponent<BoatRefs>().boatModel;
                            BoatEmbarkCollider em = ab.transform.Find("embark (player)").gameObject.GetComponent<BoatEmbarkCollider>();
                            
                            GPButtonCustomDoor td = asturias.transform.Find("boat asturias/structure_container/TRIM/gunport (1)").gameObject.AddComponent<GPButtonCustomDoor>();
                            td.angle = 135f;
                            td.importedActualBoat = ab;
                            td.embarkCol = em;
                            td.Setup();
                            
                            GPButtonCustomDoor td2 = asturias.transform.Find("boat asturias/structure_container/TRIM/gunport (2)").gameObject.AddComponent<GPButtonCustomDoor>();
                            td2.angle = 135f;
                            td2.importedActualBoat = ab;
                            td2.embarkCol = em;
                            td2.Setup();
                            
                            GPButtonCustomDoor door1 = asturias.transform.Find("boat asturias/structure_container/TRIM/door (1)").gameObject.AddComponent<GPButtonCustomDoor>();
                            door1.angle = 120f;
                            door1.importedActualBoat = ab;
                            door1.embarkCol = em;
                            door1.Setup();
                            
                            GPButtonCustomDoor door2 = asturias.transform.Find("boat asturias/structure_container/TRIM/door (2)").gameObject.AddComponent<GPButtonCustomDoor>();
                            door2.angle = 120f;
                            door2.importedActualBoat = ab;
                            door2.embarkCol = em;
                            door2.Setup();

                            // moor the ship up
                            Transform frontMoor = GameObject.Find("island 19 M (Eastwind)/dock_mooring M (5)").transform;
                            Transform backMoor = GameObject.Find("island 19 M (Eastwind)/dock_mooring M (3)").transform;

                            asturias.GetComponent<BoatMooringRopes>().mooringFront = frontMoor;
                            asturias.GetComponent<BoatMooringRopes>().mooringBack = backMoor;

                            Debug.LogWarning("[Age of Exploration] Asturias loaded");
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[Age of Exploration] Could not load Asturias due to exception:\n{e}");
                        }
                    }

                    if (cagafuegoAsset)
                    {
                        try
                        {
                            cagafuego = UnityEngine.Object.Instantiate<GameObject>(cagafuegoAsset, __instance.transform);
                            embarkCagafuego = cagafuego.transform.Find("WALK boat cagafuego").gameObject;

                            Transform cols = GameObject.Find("walk cols").transform;

                            embarkCagafuego.transform.SetParent(cols);
                            embarkCagafuego.transform.localPosition = new Vector3(-650f, 0f, -200f);

                            cagafuego.transform.localRotation = Quaternion.Euler(0f, 42.112f, 0f);

                            // refresh all shaders
                            UpdateShaders(cagafuego.transform);

                            // add all the gunports
                            Transform ab = cagafuego.GetComponent<BoatRefs>().boatModel;
                            BoatEmbarkCollider em = ab.transform.Find("embark (player)").gameObject.GetComponent<BoatEmbarkCollider>();
                            Transform gunports = cagafuego.transform.Find("boat cagafuego/structure_container/GUNPORTS");
                            Transform[] children = new Transform[gunports.childCount];

                            for (int i = 0; i < gunports.childCount; i++)
                            {
                                children[i] = gunports.GetChild(i);
                            }

                            foreach (Transform child in children)
                            {
                                GPButtonCustomDoor door = child.gameObject.AddComponent<GPButtonCustomDoor>();
                                door.angle = 90f;
                                door.importedActualBoat = ab;
                                door.embarkCol = em;
                                door.Setup();
                            }

                            // disable all the gunport flooding particles
                            for (int i = 1; i < 31; i++)
                            {
                                cagafuego.transform.Find($"overflow gunport ({i})").gameObject.SetActive(false);
                            }

                            // add script to all custom doors
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/WALLS/aft lower cabins/right hinge (3)").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/WALLS/aft lower cabins/left hinge (3)").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/WALLS/aft lower cabins/right hinge (4)").gameObject, 135, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/WALLS/fore lower cabins/right hinge (5)").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/WALLS/fore lower cabins/left hinge (4)").gameObject, 135, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/left hinge (5)").gameObject, 120, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/left hinge (1)").gameObject, 120, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/right hinge (1)").gameObject, 120, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/left hinge (2)").gameObject, 120, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/right hinge (2)").gameObject, 120, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/cabin left hinge (1)").gameObject, 120, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/cabin right hinge (1)").gameObject, 120, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/right hinge (6)").gameObject, 120, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/bottom window right hinge").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/bottom window left hinge").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/bottom window right hinge 2").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/bottom window left hinge 2").gameObject, 135, ab, em);

                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/top window left hinge 1").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/top window right hinge 1").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/top window right hinge 2").gameObject, 135, ab, em);
                            AddCustomDoor(cagafuego.transform.Find("boat cagafuego/structure_container/DOORS/top window left hinge 2").gameObject, 135, ab, em);

                            Debug.LogWarning("[Age of Exploration] Cagafuego loaded");
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[Age of Exploration] Could not load Cagafuego due to exception:\n{e}");
                        }
                    }

                    //////////////////////
                    // ISLANDS
                    //////////////////////

                    if (huelvaAsset)
                    {
                        try
                        {
                            huelva = UnityEngine.Object.Instantiate<GameObject>(huelvaAsset, __instance.transform);


                            IslandManager.NewRegion("occidara", Currency.aestrin, []);
                            IslandManager.InitialiseIsland(huelva, 68, "medi", Currency.aestrin, true, true);

                            UpdateShaders(huelva.transform);

                            Debug.LogWarning($"[Age of Exploration] Huelva loaded");
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[Age of Exploration] Could not load island Huelva due to exception:\n{e}");
                        }
                    }

                    if (huelvaShelfAsset)
                    {
                        try
                        {
                            huelvaShelf = UnityEngine.Object.Instantiate<GameObject>(huelvaShelfAsset, __instance.transform);

                            Debug.LogWarning($"[Age of Exploration] Huelva's shelf loaded");
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[Age of Exploration] Could not load island Huelva's shelf due to exception:\n{e}");
                        }
                    }

                    if (occidaraRegionAsset)
                    {
                        try
                        {
                            Region region = UnityEngine.Object.Instantiate<GameObject>(occidaraRegionAsset, __instance.transform).GetComponent<Region>();
                            Region medi = __instance.transform.Find("Region Medi").GetComponent<Region>();
                            region.clearVolufog = medi.clearVolufog;
                            region.cloudyVolufog = medi.cloudyVolufog;
                            region.rainVolufog = medi.rainVolufog;
                            region.stormVolufog = medi.stormVolufog;


                            Debug.LogWarning("[Age of Exploration] Added Occidaran region");
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[Age of Exploration] Could not load Occidaran region due to exception:\n{e}");
                        }
                    }

                    //////////////////////
                    // UI
                    //////////////////////
                    
                    if (bookmarkAsset)
                    {
                        try
                        {
                            GameObject ui = GameObject.Find("_shifting world/OVRPlayerController (observer)/head (cam)/OVRCameraRig/TrackingSpace/CenterEyeAnchor/mission UI anchor (PC)/economy UI/ui_book/econ_bookmarks_parent");
                            bookmark = UnityEngine.Object.Instantiate<GameObject>(bookmarkAsset, ui.transform);

                            Debug.LogWarning($"[Age of Exploration] Added bookmark to the economy UI");
                        }
                        catch (Exception e)
                        {
                            Debug.LogError($"[Age of Exploration] Could not load UI bookmark due to exception:\n{e}");
                        }
                    }
                }
            }
        }

        private static void LoadAssets()
        {
            string dloc = Assembly.GetExecutingAssembly().Location;
            string path = Path.GetDirectoryName(dloc);

            // load bridge file
            if (File.Exists(Path.Combine(path, "explorationbridge.dll")))
            {
                Assembly.LoadFrom(Path.Combine(path, "explorationbridge.dll"));
            }

            // load assetbundle
            if (!File.Exists(Path.Combine(path, "exploration")))
            {
                Debug.LogError("Age of Exploration not installed correctly");
                aoeInstalled = false;
            }
            else
            {
                AssetBundle bundle = AssetBundle.LoadFromFile(Path.Combine(path, "exploration"));

                santaAsset = (bundle.LoadAsset("Assets/Exploration/BOAT SANTA MARIA (222).prefab") as GameObject);
                asturiasAsset = (bundle.LoadAsset("Assets/Exploration/BOAT ASTURIAS (227).prefab") as GameObject);
                cagafuegoAsset = (bundle.LoadAsset("Assets/Exploration/BOAT CAGAFUEGO (232).prefab") as GameObject);

                huelvaAsset = (bundle.LoadAsset("Assets/Exploration/island 68 Huelva.prefab") as GameObject);
                huelvaShelfAsset = (bundle.LoadAsset("Assets/Exploration/huelva shelf.prefab") as GameObject);

                bookmarkAsset = (bundle.LoadAsset("Assets/Exploration/bookmark_005 occidara.prefab") as GameObject);

                occidaraRegionAsset = (bundle.LoadAsset("Assets/Exploration/Region Occidara.prefab") as GameObject);

                // scenery
                AssetBundle b = AssetBundle.LoadFromFile(Path.Combine(path, "explorationscenery"));
                IslandManager.sceneIndexes.Add(68, "Assets/Exploration/Scenes/island 68 Huelva.unity");

                aoeInstalled = true;
            }
        }

        public static void UpdateShaders(Transform root)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer renderer in renderers)
            {
                foreach (Material material in renderer.materials)
                {
                    if (material != null && material.shader != null)
                    {
                        if (!material.name.Contains("glass"))
                        {
                            material.shader = Shader.Find(material.shader.name);
                        }
                    }
                }
            }
        }

        public static void AddCustomDoor(GameObject ob, int angle, Transform boat, BoatEmbarkCollider embark)
        {
            GPButtonCustomDoor door = ob.AddComponent<GPButtonCustomDoor>();
            door.angle = angle;
            door.importedActualBoat = boat;
            door.embarkCol = embark;
            door.Setup();
        }
    }
}
