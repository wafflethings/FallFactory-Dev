using AudioConsts;
using Events;
using FG.Common;
using FG.Common.CMS;
using FG_Level_Loader;
using FGClient;
using FGClient.CatapultServices;
using FGClient.UI;
using FMODUnity;
using Harmony;
using Il2CppSystem.Collections;
using MelonLoader;
using MPG.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnhollowerRuntimeLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

[assembly: MelonInfo(typeof(FGTools_Internal.Loader), "Fall Factory", "0.0.1", "Waffle")]
[assembly: MelonGame("Mediatonic", "FallGuys_client")]

namespace FGTools_Internal
{

    public class Loader : MelonMod
    {
        public int rst = 0;

        public static GlobalGameStateClient globalGameStateClient;
        public static ClientGameManager clientGameManager;
        public static bool isInGame = false;
        public static FallGuysCharacterController fallGuysCharacter;
        public static FallGuysCharacterControllerInput playerInput;
        public static CameraDirector cameraDirector;
        public static MultiplayerStartingPosition[] startingPositions;
        //stuff that is needed for guy spawning

        static string levelsPath = Path.Combine(MelonUtils.GameDirectory, @"Levels\TestLevelDemo.ffl");
        //string levelsPath = @"E:\ff\1.ffl";

        public static List<LevelObject> loList = new List<LevelObject>();
        // objects are added to the list when they are made

        static bool inEditor = false;

        // loading into a scene doesnt work right bc it takes too long
        // so the oneditor events now happen on scene load if the godoeditor bool == true, then it's set to false
        bool goDoEditor = false;

        // this is set to true if scenes should be wiped when loaded in to
        bool wipeScenes = true;
        Scene beforePreload; // the scene to come back for after preload
        Scene midPreload; // the scene you load into
        bool doSceneLoad = false; // should the preload stuff happen onsceneload

        string preloadScene;
        string preloadSaveName;
        string preloadGameobj; // these are set to the main preloads value so the second one can use it

        // this is for coloursetting on cubeobjects
        public static string rCube = "";
        public static string gCube = "";
        public static string bCube = "";

        //temporary string. used for the circle textbox
        string lol = "1";
        //also temp, for square size
        string asdasda = "2";

        //objects that have been ctrl c'd
        List<LevelObject> clipboard = new List<LevelObject>();

        // stuff used for demo release
        public static bool demo = false;
        //these 2 are for demo, to prevent double loading and multi spawning
        static bool hasGuy = false;
        static bool loadPress = false;

        RotationTypes rottype = RotationTypes.X;

        //current selected object type
        LevelObject pagman = new CubeObject();

        // the canvas for the editor and stuff
        static GameObject amogo;

        //bool, whether the speedrun press key 2 start thing should be happening rn
        static bool speedrunPause = false;

        //self expl
        public static bool speedrunMode = true;

        public static GameObject selectionCube;
        public override void OnApplicationStart()
        {
            ClassInjector.RegisterTypeInIl2Cpp<KillPlayer>();
            ClassInjector.RegisterTypeInIl2Cpp<OnClick>();
            ClassInjector.RegisterTypeInIl2Cpp<CheckPt>();
            ClassInjector.RegisterTypeInIl2Cpp<Interactor>();
            ClassInjector.RegisterTypeInIl2Cpp<EditorArrowClick>();
            ClassInjector.RegisterTypeInIl2Cpp<RPCHandler>();
            ClassInjector.RegisterTypeInIl2Cpp<SpeedrunTimer>();

            MelonCoroutines.Start(Sheesh());
        }

        public static void resetKek()
        {
            fagus(false);
            amogo.ChildByName("Timer").GetComponent<SpeedrunTimer>().Yeah.Stop();
            amogo.ChildByName("Timer").GetComponent<SpeedrunTimer>().Yeah.Reset();
        }

        void Amongu()
        {
            MelonLogger.Msg("AMONGU");
            MelonCoroutines.Start(DoPreload());
            EnableEditor(true);
        }

        System.Collections.IEnumerator Sheesh()
        {
            yield return new WaitForSeconds(5f);
            MelonLogger.Msg("SHEESH");
            GameObject rpcHandler = new GameObject();
            rpcHandler.AddComponent<RPCHandler>();
            rpcHandler.name = "WaflRPCFFThing";
            UnityEngine.Object.DontDestroyOnLoad(rpcHandler);
            try
            {
                UnityAction ua;
                ua = (UnityAction)(Action)Amongu;
                MelonLogger.Msg("UA");
                GameObject.Destroy(GameObject.Find("Prefab_UI_TitleScreen(Clone)"));
                //MelonLogger.Msg("LISTENER");
            }
            catch(Exception ex) { MelonLogger.Msg("WHOOPS" + ex.ToString()); }
        
        }


        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            hasGuy = false;
            loadPress = false;
            GameObject.Destroy(selectionCube);
            selectionCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            selectionCube.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f);
            selectionCube.active = false;
            selectionCube.transform.position = Camera.current.transform.position + Camera.current.transform.forward * 20;
            selectionCube.transform.localScale = new Vector3(2, 2, 2);

            MelonLogger.Log("ok we loaded into a new scene, clear the cube list");
            loList.Clear();

            inEditor = false;

            if(goDoEditor)
            {
                EnableEditor(false);
                goDoEditor = false;
                selectionCube.active = true;
            }

            if (wipeScenes)
            {
                Object.Destroy(GameObject.Find("----------------GAMEPLAY"));
                Object.Destroy(GameObject.Find("----------------ENVIRONMENT"));
            }

            if(doSceneLoad)
            {
                PreloadSceneLoad();
            }

            Camera.current.gameObject.AddComponent<Interactor>();
        }

        public override void OnUpdate()
        {
            if(speedrunPause && Input.anyKeyDown && speedrunMode)
            {
                Time.timeScale = 1;
                speedrunPause = false;
                amogo.ChildByName("Timer").GetComponent<SpeedrunTimer>().Yeah.Start();
            }
            globalGameStateClient = Singleton<GlobalGameStateClient>.Instance;
            
            if (inEditor)
            {
                selectionCube.active = true;
                selectionCube.transform.position = Camera.current.transform.position + Camera.current.transform.forward * 20.0001f;
                float movementSpeed = 1f * float.Parse(asdasda) / 2; 
                if (Input.GetKeyDown(KeyCode.C))
                {
                    rottype = RotationTypes.X;
                }
                if (Input.GetKeyDown(KeyCode.V))
                {
                    rottype = RotationTypes.Y;
                }
                if (Input.GetKeyDown(KeyCode.B))
                {
                    rottype = RotationTypes.Z;
                }

                if (Input.GetKeyDown(KeyCode.R))
                {
                    if(rottype == RotationTypes.X)
                    {
                        selectionCube.transform.Rotate(5.625f, 0, 0);
                    }
                    if (rottype == RotationTypes.Y)
                    {
                        selectionCube.transform.Rotate(0, 5.625f, 0);
                    }
                    if (rottype == RotationTypes.Z)
                    {
                        selectionCube.transform.Rotate(0, 0, 5.625f);
                    }
                }

                if (Input.GetKeyDown(KeyCode.A))
                {
                    MoveCam(-Camera.current.transform.right * movementSpeed);
                }

                if (Input.GetKeyDown(KeyCode.D))
                {
                    MoveCam(Camera.current.transform.right * movementSpeed);
                }

                if (Input.GetKeyDown(KeyCode.Q))
                {
                    MoveCam(Camera.current.transform.forward * movementSpeed);
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    MoveCam(-Camera.current.transform.forward * movementSpeed);
                }

                if (Input.GetKeyDown(KeyCode.W))
                {
                    MoveCam(Camera.current.transform.up * movementSpeed);
                }

                if (Input.GetKeyDown(KeyCode.S))
                {
                    MoveCam(-Camera.current.transform.up * movementSpeed);
                }
            } else
            {
                selectionCube.active = false;
            }

            if (isInGame)
            {
                try
                {
                    cameraDirector.HandlePlayerCameraControls();
                }
                catch
                {

                }

            }

            //ctrl c kek


            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.C))
            {
                clipboard.Clear();
                foreach (LevelObject lo in loList)
                {
                    if (lo.self.GetComponent<OnClick>().selected)
                    {
                        clipboard.Add(lo);
                    }
                }
            }

            if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.V))
            {

            }
        }

        public void MoveCam(Vector3 v3)
        {
            Camera.current.transform.position += v3;
            if (Input.GetKey(KeyCode.LeftAlt))
            {
                foreach (LevelObject lo in loList)
                {
                    if (lo.self.GetComponent<OnClick>().selected)
                    {
                        lo.pos += v3;
                        lo.Update(globalGameStateClient);
                    }

                }
            }
        }
        public void Save()
        {
            FileInfo fi = new FileInfo(levelsPath);
            using (StreamWriter sw = fi.CreateText())
            {
                for (int i = 0; i < loList.Count; i++)
                {
                    sw.WriteLine(loList[i].SaveData());
                }
            }
        }

        public static void Load()
        {
            if (!loadPress)
            {
                loadPress = true;
                string loadedLevel;

                using (StreamReader r = new StreamReader(levelsPath))
                {
                    loadedLevel = r.ReadToEnd();
                }

                using (var lineReader = new StringReader(loadedLevel))
                {
                    for (string readLine = lineReader.ReadLine(); readLine != null; readLine = lineReader.ReadLine())
                    {
                        string[] argList = readLine.Split('|');
                        if (argList[0] == "Cube")
                        {
                            CubeObject co = new CubeObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                        }
                        if (argList[0] == "Spawn")
                        {
                            SpawnObject so = new SpawnObject();
                            so.ParseData(readLine);
                            so.Update(globalGameStateClient);
                            loList.Add(so);
                        }
                        if (argList[0] == "Conveyor")
                        {
                            ConveyorObject coo = new ConveyorObject();
                            coo.ParseData(readLine);
                            coo.Update(globalGameStateClient);
                            loList.Add(coo);
                            Utils.ConvertToSize(Utils.GetFirstChildOfName(Utils.GetFirstChildOfName(coo.self, "Conveyor_Renderers"), "PRP_Conveyor"), Loader.selectionCube);
                        }
                        if (argList[0] == "Bar")
                        {
                            BarObject bo = new BarObject();
                            bo.ParseData(readLine);
                            bo.Update(globalGameStateClient);
                            loList.Add(bo);
                        }
                        if (argList[0] == "Lily")
                        {
                            LilyObject llo = new LilyObject();
                            llo.ParseData(readLine);
                            llo.Update(globalGameStateClient);
                            loList.Add(llo);
                        }
                        if (argList[0] == "Death")
                        {
                            DeathObject dtho = new DeathObject();
                            dtho.ParseData(readLine);
                            dtho.Update(globalGameStateClient);
                            loList.Add(dtho);
                        }
                        if (argList[0] == "Slime")
                        {
                            SlimeObject slmo = new SlimeObject();
                            slmo.ParseData(readLine);
                            slmo.Update(globalGameStateClient);
                            loList.Add(slmo);
                        }
                        if (argList[0] == "Checkpt")
                        {
                            CheckptObject cpo = new CheckptObject();
                            cpo.ParseData(readLine);
                            cpo.Update(globalGameStateClient);
                            loList.Add(cpo);
                        }
                        if (argList[0] == "Slope")
                        {
                            SlopeObject co = new SlopeObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                        }
                    }
                }
            }
        }

        public void EnableEditor(bool doSceneLoad)
        {
            isInGame = false;
            wipeScenes = true;
            // enable editor mode. enables controls and does stuff to camera
            if (doSceneLoad)
            {
                SceneManager.LoadScene("FallGuy_DodgeFall");
                goDoEditor = true;
            }
            GameObject introCams = GameObject.Find("IntroCams");
            introCams.active = false;
            GameObject mainCam = GameObject.Find("Main Camera Brain");
            mainCam.transform.rotation = new Quaternion(0.7071068f, 0, 0,  0.7071068f);
            mainCam.transform.position = new Vector3(0, 104, -136);
            inEditor = true;
        }

        public static GameObject GetObject(CommonConfig config, string prefabName)
        {
            GameObject prefab = null;
            foreach (var obj in config.networkedObjectPrefabs)
            {
                MelonLogger.Msg(obj.name);
                if (obj.name == prefabName) prefab = obj;
            }
            return prefab;
        }

        private static GameObject GetFallGuy(CommonConfig config)
        {
            GameObject prefab = null;
            foreach (var obj in config.networkedObjectPrefabs)
            {
                MelonLogger.Msg(obj.name);
                if (obj.name == "FallGuy") prefab = obj;
            }
            return prefab;
        }

        List<GameObject> FindSceneObjects(String sceneName)
        {
            List<GameObject> objs = new List<GameObject>();
            foreach (GameObject obj in GameObject.FindObjectsOfType<GameObject>())
            {
                if (obj.scene.name == sceneName)
                {
                    objs.Add(obj);
                }
            }

            return objs;
        }

        public void Preload(String scene, String goName, String saveName)
        {
            preloadGameobj = goName;
            preloadScene = scene;
            preloadSaveName = saveName;

            wipeScenes = false;
            beforePreload = SceneManager.GetActiveScene();
            SceneManager.LoadScene(preloadScene, LoadSceneMode.Additive);
            doSceneLoad = true;
        }

        public void PreloadSceneLoad()
        {
            doSceneLoad = false;
            midPreload = SceneManager.GetSceneByName(preloadScene);
            List<GameObject> objs = FindSceneObjects(preloadScene);
            GameObject newObj;
            for (int i = 0; i < objs.Count; i++)
            {
                objs[i].active = true;
                MelonLogger.Msg(objs[i].name + "|" + objs[i].name.Equals(preloadGameobj));
                if (objs[i].name.Equals(preloadGameobj))
                {
                    GameObject foundObject = objs[i];
                    newObj = GameObject.Instantiate(foundObject);
                    newObj.name = preloadSaveName;
                    newObj.transform.position = new Vector3(999999999999999999, 99999999999999999, 999999999999999999);
                    MelonLogger.Msg("cheeseburger in the mailbox\nbitch");
                    break;
                }
            }

            for (int i = 0; i < objs.Count; i++)
            {
                if (objs[i].name.Equals(preloadSaveName))
                {
                    GameObject actuallyFound = objs[i];
                    SceneManager.MoveGameObjectToScene(actuallyFound, beforePreload);
                }
            }

            SceneManager.UnloadSceneAsync(midPreload);

            EnableEditor(false);
        }

        void SpawnYEP()
        {
            fagus(true);
        }

        public static void fagus(bool Yeah)
        {
            foreach (LevelObject cpo in loList)
            {
                if (cpo.self.name.Equals("Spawn"))
                    cpo.Update(globalGameStateClient);
            }
            if (Yeah)
            {
                SpawnFallGuy();
            }
            for (int i = 0; i < UnityEngine.Object.FindObjectsOfType<COMMON_Rotator>().Count; i++)
            {
                UnityEngine.Object.FindObjectsOfType<COMMON_Rotator>()[i]._waitForRoundStart = false;
                UnityEngine.Object.FindObjectsOfType<COMMON_Rotator>()[i]._syncToServer = false;
            }
            amogo.ChildByName("Top Bar").active = false;
            if (speedrunMode)
            {
                speedrunPause = true;
                Time.timeScale = 0;
            }
        }

        public override void OnGUI()
        {
            if (Input.GetKey(KeyCode.F6))
            {
                if (!demo)
                {
                    if (GUI.Button(new Rect(20, 60, 90, 20), "Editor"))
                    {
                        MelonCoroutines.Start(DoPreload());
                        EnableEditor(true);
                    }
                    if (GUI.Button(new Rect(20, 80, 90, 20), "Cube"))
                    {
                        pagman = new CubeObject();
                    }
                    if (GUI.Button(new Rect(20, 100, 90, 20), "FallGuy"))
                    {
                        fagus(true);
                    }
                    if (GUI.Button(new Rect(20, 120, 90, 20), "Spawnpoint"))
                    {
                        pagman = new SpawnObject();
                    }
                    if (GUI.Button(new Rect(20, 140, 90, 20), "Conveyor"))
                    {
                        pagman = new ConveyorObject();
                    }
                    if (GUI.Button(new Rect(20, 160, 90, 20), "Save"))
                    {
                        Save();
                    }
                    if (GUI.Button(new Rect(20, 180, 90, 20), "Load"))
                    {
                        Load();
                    }
                    rCube = GUI.TextField(new Rect(20, 200, 90, 20), rCube);
                    gCube = GUI.TextField(new Rect(20, 220, 90, 20), gCube);
                    bCube = GUI.TextField(new Rect(20, 240, 90, 20), bCube);
                    if (GUI.Button(new Rect(20, 260, 90, 20), "Bar"))
                    {
                        pagman = new BarObject();
                    }
                    if (GUI.Button(new Rect(20, 280, 90, 20), "Lily"))
                    {
                        pagman = new LilyObject();
                    }
                    if (GUI.Button(new Rect(20, 300, 90, 20), "Death"))
                    {
                        pagman = new DeathObject();
                    }
                    if (GUI.Button(new Rect(20, 320, 90, 20), "Slime"))
                    {
                        pagman = new SlimeObject();
                    }
                    if (GUI.Button(new Rect(20, 340, 200, 20), "Assetbundle Debug Shit"))
                    {
                        LoadFromAssetbundle();
                    }
                    if (GUI.Button(new Rect(20, 400, 90, 20), "Checkpoint"))
                    {
                        pagman = new CheckptObject();
                    }
                    if (GUI.Button(new Rect(20, 450, 90, 20), "Create selected"))
                    {
                        pagman.Create(Camera.current.transform.position + Camera.current.transform.forward * 20);
                    }
                    if (GUI.Button(new Rect(20, 420, 90, 20), "Slope"))
                    {
                        pagman = new SlopeObject();
                    }
                    lol = GUI.TextField(new Rect(70, 360, 90, 20), lol);
                    if (GUI.Button(new Rect(20, 360, 50, 20), "Circle"))
                    {
                        for (int i = 0; i < 90 * float.Parse(lol); i++)
                        {
                            selectionCube.transform.localScale = new Vector3(float.Parse(lol), 2, float.Parse(lol));
                            // CreateCube();
                            selectionCube.transform.Rotate(0, 1, 0);
                        }
                    }
                    asdasda = GUI.TextField(new Rect(70, 380, 90, 20), asdasda);
                    selectionCube.transform.localScale = new Vector3(float.Parse(asdasda), 2, float.Parse(asdasda));
                }
                else
                {
                    if (GUI.Button(new Rect(20, 20, 90, 90), "Start Level"))
                    {
                        foreach (LevelObject cpo in loList)
                        {
                            if (cpo.self.name.Equals("Spawn"))
                                cpo.Update(globalGameStateClient);
                        }
                        SpawnFallGuy();
                        for (int i = 0; i < UnityEngine.Object.FindObjectsOfType<COMMON_Rotator>().Count; i++)
                        {
                            UnityEngine.Object.FindObjectsOfType<COMMON_Rotator>()[i]._waitForRoundStart = false;
                            UnityEngine.Object.FindObjectsOfType<COMMON_Rotator>()[i]._syncToServer = false;
                        }
                    }
                    if (GUI.Button(new Rect(110, 20, 90, 90), "Load Level"))
                    {
                        Load();
                    }
                }
            }
        }
        
        private System.Collections.IEnumerator DoPreload()
        {
            yield return new WaitForSeconds(0.1f);
            Preload("FallGuy_DrumTop", "PB_Drum_Large_Season5 (10)", "FoundLily");
            yield return new WaitForSeconds(0.1f);
            Preload("FallGuy_Gauntlet_03", "PB_SpinnerBarSingle", "FoundBar");
            yield return new WaitForSeconds(0.1f);
            Preload("FallGuy_Lava_02", "LavaVisuals", "FoundSlime");
        }

        public void LoadFromAssetbundle()
        {
            AssetBundle assetBundle = AssetBundle.LoadFromFile(Path.Combine(MelonUtils.GameDirectory, @"Mods\FFAssets\fallfactoryassets"));
            GameObject prefab = assetBundle.LoadAsset("TestCanvas").Cast<GameObject>();

            if (assetBundle == null)
            {
                Debug.LogError("Failed to load AssetBundle!");
                return;
            }

            amogo = GameObject.Instantiate(prefab);
            amogo.ChildByName("Top Bar").ChildByName("Arrow").ChildByName("Button").gameObject.AddComponent<EditorArrowClick>();
            amogo.ChildByName("Timer").AddComponent<SpeedrunTimer>();

            UnityAction ua;
            ua = (UnityAction)(Action)SpawnYEP;
            amogo.ChildByName("Top Bar").ChildByName("Play").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            /*         AssetBundle assetBundle = AssetBundle.LoadFromFile(Path.Combine(MelonUtils.GameDirectory, @"Mods\FFAssets\testscene"));

                     if (assetBundle.isStreamedSceneAssetBundle)
                     {
                         string[] scenePaths = assetBundle.GetAllScenePaths();
                         string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePaths[0]);
                         SceneManager.LoadScene(sceneName);
                     }
                     //   MelonLogger.Msg(asset.name);
                     // Sprite daSprite = Sprite.Create(asset, new Rect(0.0f, 0.0f, asset.width, asset.height), new Vector2(0.5f, 0.5f), 100.0f);
                     //Sprite fgLogo = GameObject.Find("Fall Guys logo").GetComponent<UnityEngine.UI.Image>().sprite = daSprite;
                     // GameObject.Find("Fall Guys logo").transform.localScale = new Vector3(2.76f, 1.7f, 1); */



            GameObject prefab2 = assetBundle.LoadAsset("SlopeLel").Cast<GameObject>();
            var amogo2 = GameObject.Instantiate(prefab2);
            amogo2.name = "ElSlope";
            amogo2.transform.position += amogo.transform.up * 99999999999;

            assetBundle.Unload(false);
        }

        public static void SpawnFallGuy()
        {
            if (!hasGuy || !demo) 
            {
                hasGuy = true;

                foreach (LevelObject lo in loList)
                {
                    GameObject.Destroy(lo.self.GetComponent<OnClick>());
                }

                inEditor = false;

                isInGame = true;
                var fallGuysCharacterPrefab = GetFallGuy(globalGameStateClient.CommonConfig);
                var fallGuysCharacterObj = UnityEngine.Object.Instantiate(fallGuysCharacterPrefab);
                fallGuysCharacter = fallGuysCharacterObj.GetComponent<FallGuysCharacterController>();
                Singleton<CustomisationManager>.Instance.ApplyCustomisationsToFallGuy(fallGuysCharacter.CachedGameObject, Singleton<GlobalGameStateClient>.Instance.PlayerProfile.CustomisationSelections, -1);
                playerInput = fallGuysCharacterObj.AddComponent<FallGuysCharacterControllerInput>();
                playerInput.enabled = true;

                cameraDirector = UnityEngine.Object.FindObjectOfType<CameraDirector>();

                fallGuysCharacter.name = "FallGuy";
                fallGuysCharacter.transform.position = GameObject.Find("Spawn").transform.position;
                fallGuysCharacter.transform.rotation = GameObject.Find("Spawn").transform.rotation;
                fallGuysCharacter.IsControlledLocally = true;
                fallGuysCharacter.IsLocalPlayer = true;
                fallGuysCharacter.Lod = FG.Common.LODs.LodLevel.High;

                playerInput.Start();
                playerInput.SetPlayerIndex(0);
                playerInput.AcceptInput = true;

                cameraDirector.DisableIntroCameras();
                cameraDirector.AddCloseCameraTarget(fallGuysCharacter.CachedGameObject, true);
                cameraDirector.SetDesiredCloseTarget(fallGuysCharacter.CachedGameObject);
                cameraDirector.UseCloseShot();

                Singleton<RewiredManager>.Instance.SetActiveMap(0);

                //clientGameManager = new ClientGameManager(GamePermission.Player, globalGameStateClient.ClientPlayerManager, globalGameStateClient.CommonConfig.VFXPrefabs, globalGameStateClient.NetObjectManager, true);
                //globalGameStateClient.GameStateView.SetClientGameManager(clientGameManager);
            }
        }

    }
}
