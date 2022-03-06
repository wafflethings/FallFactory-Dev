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
using static FG.Common.FallguyCustomisationHandler;
using Object = UnityEngine.Object;

[assembly: MelonInfo(typeof(FGTools_Internal.Loader), "Fall Factory", "0.0.1", "Waffle")]
[assembly: MelonGame("Mediatonic", "FallGuys_client")]

namespace FGTools_Internal
{

    public class Loader : MelonMod
    {

        public int rst = 0;

        //name of level you wanna play
        static string levelSelected;

        public static GlobalGameStateClient globalGameStateClient;
        public static ClientGameManager clientGameManager;
        public static bool isInGame = false;
        public static FallGuysCharacterController fallGuysCharacter;
        public static FallGuysCharacterControllerInput playerInput;
        public static CameraDirector cameraDirector;
        public static MultiplayerStartingPosition[] startingPositions;
        //stuff that is needed for guy spawning

        static string levelsPath = Path.Combine(MelonUtils.GameDirectory, @"Levels\");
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
        public static bool speedrunMode = false;

        public static GameObject selectionCube;

        //mode picker ui
        GameObject okayge;

        //the objects that show in the UI where you pick what u wanna place
        //fuckshit[0] is env, 1 is deco, 3 is objs, 4 triggers, 5 gizmos
        ObjectPick[][] fuckshit;

        LevelObject lastpick;

        string[] LoadingScreens =
        {
            "clicky_blueprint",
            "pek_blueprint",
            "pek_fellows"
        };

        //current page for the level select ui
        int curPage;

        //loading screen lmaio
        public static GameObject loading;

        //the pause menu
        public static GameObject cool;

        public static bool doneMainMenu = false;

        //parent of the preloaded objects
        public static GameObject preloadParent;

        //list of preloaded objects
        static List<GameObject> preloadList = new List<GameObject>();

        //has the level Load();ed
        static bool loaded = false;

        void SelectLO(LevelObject lo)          
        { 
            lastpick = lo;
            var lol = lo.Create(new Vector3(0, 0, 0));
            if (pagman != lol) { pagman = lol; lol.Update(globalGameStateClient); } else { GameObject.Destroy(lol.self); } 
        }
        public override void OnApplicationStart()
        {
            Verify();

            ClassInjector.RegisterTypeInIl2Cpp<KillPlayer>();
            ClassInjector.RegisterTypeInIl2Cpp<CheckPt>();
            ClassInjector.RegisterTypeInIl2Cpp<Interactor>();
            ClassInjector.RegisterTypeInIl2Cpp<EditorArrowClick>();
            ClassInjector.RegisterTypeInIl2Cpp<RPCHandler>();
            ClassInjector.RegisterTypeInIl2Cpp<OnClick>();
            ClassInjector.RegisterTypeInIl2Cpp<SpeedrunTimer>();

            AssetBundle.LoadFromFile(Path.Combine(MelonUtils.GameDirectory, @"Mods\FFAssets\fallfactoryassets"));

            fuckshit = new ObjectPick[][]
            {

            //env
            new ObjectPick[]
            {
                new ObjectPick { Name = "Cube", icon = "cubeico", OnClick = () => SelectLO(new CubeObject()) },
                new ObjectPick { Name = "Slope", icon = "slopeico", OnClick = () => SelectLO(new SlopeObject()) },
                new ObjectPick { Name = "Cylinder", icon = "cylico", OnClick = () => SelectLO(new CylinderObject()) },
                new ObjectPick { Name = "Death", icon = "deathico", OnClick = () => SelectLO(new DeathObject()) },
                new ObjectPick { Name = "Spawn", icon = "spawnico", OnClick = () => SelectLO(new SpawnObject()) }
            },
            //dec
            new ObjectPick[]
            {
                new ObjectPick { Name = "Slime", icon = "slmico", OnClick = () => SelectLO(new SlimeObject()) }
            },
            //obj
            new ObjectPick[]
            {
                new ObjectPick { Name = "Checkpoint", icon = "cptico", OnClick = () => SelectLO(new CheckptObject()) },
                new ObjectPick { Name = "Lily", icon = "lilyico", OnClick = () => SelectLO(new LilyObject()) },
                new ObjectPick { Name = "Bar", icon = "barico", OnClick = () => SelectLO(new BarObject()) },
                new ObjectPick { Name = "Conveyor", icon = "convico", OnClick = () => SelectLO(new ConveyorObject()) },
                new ObjectPick { Name = "Gravity Zone", icon = "gravico", OnClick = () => SelectLO(new GravityObject()) }
            },
            //trig
            new ObjectPick[]
            {
            },
            //giz
            new ObjectPick[]
            {
            }

            };

            MelonCoroutines.Start(DoPreload());
        }

        public static void resetKek()
        {
            fagus(false);
            amogo.ChildByName("Timer").GetComponent<SpeedrunTimer>().Yeah.Stop();
            amogo.ChildByName("Timer").GetComponent<SpeedrunTimer>().Yeah.Reset();
        }


        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if(sceneName == "MainMenu")
            {
                doneMainMenu = false;
            }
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

            if (goDoEditor)
            {
                MelonCoroutines.Start(EnableEditor(false));
                goDoEditor = false;
                selectionCube.active = true;
            }
            

            if (wipeScenes)
            {
                Object.Destroy(GameObject.Find("----------------GAMEPLAY"));
                Object.Destroy(GameObject.Find("----------------ENVIRONMENT"));
            }

            if (doSceneLoad)
            {
                PreloadSceneLoad();
            }

            Camera.current.gameObject.AddComponent<Interactor>();
        }

        void EnableLoading()
        {
            loading.SetActive(true);
            System.Random rnd = new System.Random();
            string YEP = LoadingScreens[rnd.Next(LoadingScreens.Count())];
            loading.ChildByName("Image").GetComponent<UnityEngine.UI.Image>().sprite =
                Sprite.Create(Utils.TexByName(YEP), new Rect(0, 0, 1920, 1080), new Vector2(0.5f, 0.5f));
        }

        void Verify()
        {
        //    if((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds > 1645315200)
         //   {
         //       Application.Quit();
        //    }

            foreach (MelonMod mod in MelonHandler.Mods) 
            {
                if(mod != this || MelonHandler.Mods.Count > 1)
                {
                    if (false)
                    {
                        Application.Quit();
                    }
                }
            }
        }
        void OnMMClick()
        {
            GameObject balls = new GameObject();
            balls.AddComponent<RPCHandler>();
            Object.DontDestroyOnLoad(balls);
            balls.name = "YepRPC";

            preloadParent = new GameObject();
            Object.DontDestroyOnLoad(preloadParent);
            preloadParent.name = "Preload Parent";

            foreach (GameObject go in preloadList)
            {
                go.transform.parent = preloadParent.transform;
            }
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            GameObject prefab1 = assetBundle.LoadAsset("LoadingScreen").Cast<GameObject>();
            loading = GameObject.Instantiate(prefab1);
            loading.name = "LoadingScreen";
            Object.DontDestroyOnLoad(loading);
            loading.SetActive(false);

            GameObject zamne = assetBundle.LoadAsset("Pause Menu").Cast<GameObject>();
            cool = GameObject.Instantiate(zamne);
            cool.name = "PauseMenu";
            Object.DontDestroyOnLoad(cool);
            cool.SetActive(false);

            MelonLogger.Msg("mmclick");

            GameObject.Destroy(GameObject.Find("UICanvas_v2"));

            ShowAwesome();

            Action act = () => MelonCoroutines.Start(EnableEditor(true));
            UnityAction ua = (UnityAction)act;

            act = () => { cool.SetActive(false); Time.timeScale = 1; };
            ua = (UnityAction)act;
            cool.ChildByName("Resume").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => { MelonCoroutines.Start(Aweasome()); Time.timeScale = 1; };
            ua = (UnityAction)act;
            cool.ChildByName("Exit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
       }

        System.Collections.IEnumerator Aweasome()
        {
            SceneManager.LoadScene("StartUp");
            while (SceneManager.GetActiveScene().name != "StartUp")
            {
                yield return new WaitForSeconds(0.1f);
            }
            isInGame = false;
            cool.SetActive(false);
            preloadParent.SetActive(true);
            ShowAwesome();
        }

        void ShowAwesome()
        {
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];

            Action act = () => MelonCoroutines.Start(EnableEditor(true));
            UnityAction ua = (UnityAction)act;

            GameObject prefab = assetBundle.LoadAsset("Mode Pick Canvas").Cast<GameObject>();

            okayge = GameObject.Instantiate(prefab);

            MelonLogger.Msg("I LOVE LEAN");

            okayge.ChildByName("Make").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(1);
            ua = (UnityAction)act;
            okayge.ChildByName("Play").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => Application.Quit();
            ua = (UnityAction)act;
            okayge.ChildByName("Quit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => GameObject.Find("Client_UI_Canvas").ChildByName("Prefab_UI_Client_Game_Overlay").ChildByName("GameUI").ChildByName("PB_UI_InGameMenu").SetActive(true);
            ua = (UnityAction)act;
            okayge.ChildByName("FGSett").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => okayge.ChildByName("FFSetts").SetActive(true);
            ua = (UnityAction)act;
            okayge.ChildByName("FFSett").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(curPage - 1);
            ua = (UnityAction)act;
            okayge.ChildByName("Level Picker").ChildByName("Left").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(curPage + 1);
            ua = (UnityAction)act;
            okayge.ChildByName("Level Picker").ChildByName("Right").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            okayge.ChildByName("Level Picker").SetActive(false);
            okayge.ChildByName("FFSetts").SetActive(false);
        }

        public System.Collections.IEnumerator PlayLevel(string filen)
        {
            loList.Clear();
            inEditor = false;
            
            RPCHandler.Yes = long.Parse(DateTimeOffset.Now.ToUnixTimeSeconds().ToString());
            RPCHandler.Ln1 = "Playing level";
            EnableLoading();
            levelSelected = filen;
            MelonLogger.Msg(Path.Combine(levelsPath, levelSelected));
            isInGame = true;
            wipeScenes = true;
            SceneManager.LoadScene("FallGuy_DodgeFall");
            yield return new WaitForSeconds(1f);
            while (SceneManager.GetActiveScene().name != "FallGuy_DodgeFall")
            {
                 yield return new WaitForSeconds(0.1f);
            }
            GameObject introCams = GameObject.Find("IntroCams");
            introCams.active = false;
            yield return new WaitForSeconds(1f); 
            LoadFromAssetbundle();
            Load();
            while (!loaded)
            {
                yield return new WaitForSeconds(0.1f);
            }
            try
            {
                Object.Destroy(GameObject.Find("----------------GAMEPLAY"));
                Object.Destroy(GameObject.Find("----------------ENVIRONMENT"));
            } catch { }
            try
            {
                fagus(true);
            } catch { }
            loading.SetActive(false);
        }

        public void LevelList(int page)
        {
            DirectoryInfo d = new DirectoryInfo(levelsPath); //Assuming Test is your Folder
            FileInfo[] Files = d.GetFiles("*.ffl"); //Getting Text files

            if(page <= 0) { return; }

            if (Files.Count() >= ((page-1)* 5))
            {
                okayge.ChildByName("Level Picker").SetActive(true);

                curPage = page;
                okayge.ChildByName("Level Picker").ChildByName("Text (3)").GetComponent<UnityEngine.UI.Text>().text = 
                    String.Format("Page {0} of {1}", page, Math.Ceiling(float.Parse(Files.Count().ToString()) / 5));
                okayge.ChildByName("Level Picker").ChildByName("Text (2)").GetComponent<UnityEngine.UI.Text>().text = 
                    okayge.ChildByName("Level Picker").ChildByName("Text (3)").GetComponent<UnityEngine.UI.Text>().text;
                ClearLevelPick();
                try
                {
                    int y = 0;
                    int shift = -55;
                    GameObject temp = okayge.ChildByName("Level Picker").ChildByName("Template");

                    temp.active = true;

                    foreach (FileInfo file in Files)
                    {
                        int yepIndex = Files.ToList().IndexOf(file);
                        if (yepIndex >= (page-1) * 5 && yepIndex < page * 5)
                        {
                            GameObject go = GameObject.Instantiate(temp);
                            go.transform.SetParent(okayge.ChildByName("Level Picker").transform); 
                            go.transform.localScale = Vector2.one;
                            go.GetComponent<RectTransform>().anchoredPosition = new Vector3(temp.GetComponent<RectTransform>().anchoredPosition.x, (y * shift) + temp.GetComponent<RectTransform>().anchoredPosition.y, 0);
                            go.ChildByName("Text").GetComponent<UnityEngine.UI.Text>().text = file.Name;
                            //go.ChildByName("Text (1)").GetComponent<UnityEngine.UI.Text>().text = file.Name;

                            Action act = () => MelonCoroutines.Start(PlayLevel(file.Name));
                            UnityAction ua = (UnityAction)act;
                            go.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                            y++;
                        }
                    }
                    temp.active = false;
                }
                catch { }
            }
        }

        public override void OnUpdate()
        {
            if (levelSelected != null)
            {
                RPCHandler.Ln2 = levelSelected;
            }

            try
            {
                AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
                Sprite prefab = assetBundle.LoadAsset("FFactory-pattern-splash").Cast<Sprite>();

                GameObject.Find("UICanvas_v2")
                        .ChildByName("Default")
                        .ChildByName("Prefab_UI_TitleScreen(Clone)")
                        .ChildByName("TitleScreenBacking").GetComponent<UnityEngine.UI.Image>().sprite = prefab;
            } catch { }

       //     prefab = assetBundle.LoadAsset("hardlogo").Cast<Sprite>();

       ///     GameObject.Find("UICanvas_v2")
        //                .ChildByName("Default")
        //                .ChildByName("Prefab_UI_TitleScreen(Clone)")
        //                .ChildByName("TitleScreenContainer").ChildByName("TitleScreenLogo")
        //                .GetComponent<UnityEngine.UI.Image>().sprite = prefab;

            if (GameObject.Find("UICanvas_v2") != null)
            {
                if (SceneManager.GetActiveScene().name == "MainMenu" && GameObject.Find("UICanvas_v2")
                    .ChildByName("Default")
                    .ChildByName("Prefab_UI_TitleScreen(Clone)")
                    .ChildByName("TitleScreenBacking").active == false
                    && !doneMainMenu)
                {
                    doneMainMenu = true;
                    OnMMClick();
                }
            }

            if (speedrunPause && Input.anyKeyDown && speedrunMode)
            {
                Time.timeScale = 1;
                speedrunPause = false;
                amogo.ChildByName("Timer").GetComponent<SpeedrunTimer>().Yeah.Start();
            }
            globalGameStateClient = Singleton<GlobalGameStateClient>.Instance;

            if (inEditor)
            {
                RPCHandler.Ln1 = "In editor";
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                try
                {
                    selectionCube.active = true;
                    selectionCube.transform.position = Camera.current.transform.position + Camera.current.transform.forward * 20f;
                } catch { }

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
                if (Input.GetKeyDown(KeyCode.P))
                {
                    Utils.ConvertToSize(pagman.self, pagman.MeshFilter, selectionCube.GetComponent<MeshFilter>());
                }

                if (Input.GetKeyDown(KeyCode.R))
                {
                    if (rottype == RotationTypes.X)
                    {
                        pagman.self.transform.Rotate(22.5f, 0, 0);
                    }
                    if (rottype == RotationTypes.Y)
                    {
                        pagman.self.transform.Rotate(0, 22.5f, 0);
                    }
                    if (rottype == RotationTypes.Z)
                    {
                        pagman.self.transform.Rotate(0, 0, 22.5f);
                    }
                    pagman.Properties["Rotation"] = pagman.self.transform.rotation;
                }

                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    pagman.Delete(loList);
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
                    if(Input.GetKeyDown(KeyCode.Escape)) { cool.SetActive(true);  Time.timeScale = 0; Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
                    }
                    cameraDirector.HandlePlayerCameraControls();
                }
                catch
                {

                }

            }

            //ctrl c kek


           /* if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.C))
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

            }*/

            try
            {
                if (pagman != null && !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    var v3 = Input.mousePosition;
                    Vector3 YEP = Camera.current.transform.position + Camera.current.transform.forward * 20;
                    v3 = new Vector3(Screen.width - v3.x, Screen.height - v3.y, (Camera.current.transform.forward * 20).y);
                    pagman.Properties["Position"] = new Vector3((int)(Camera.main.ScreenToWorldPoint(v3).x), YEP.y, (int)(Camera.main.ScreenToWorldPoint(v3).z));
                    pagman.self.transform.position = (Vector3)pagman.Properties["Position"];

                    if (pagman != null && Input.GetMouseButtonDown(0))
                    {
                        pagman.Update(globalGameStateClient);
                        pagman = null;
                        SelectLO(lastpick);
                    }
                }

            }
            catch { }

        }

        public void MoveCam(Vector3 v3)
        {
            Camera.current.transform.position += v3;
            if (Input.GetKey(KeyCode.LeftAlt))
            {
                foreach (LevelObject lo in loList)
                {
              //      if (lo.self.GetComponent<OnClick>().selected)
              //      {
              //          lo.pos += v3;
              //          lo.Update(globalGameStateClient);
               //     }

                }
            }
        }

        public static void ValidateLOs()
        {
            for (int i = 0; i < loList.Count; i++)
            {
                if (loList[i] != null && loList[i].self != null)
                {
                    loList.Remove(loList[i]);
                }
            }
        }
        public void Save()
        {
          //  ValidateLOs();

            FileInfo fi = new FileInfo(Path.Combine(levelsPath, "temp-editorlevel.ffl"));
            using (StreamWriter sw = fi.CreateText())
            {
                MelonLogger.Msg(loList.Count() + "amongus");
                foreach (LevelObject lo in loList)
                {
                    MelonLogger.Msg("joemama");
                    try
                    {
                        if (lo.self != null)
                        {
                            MelonLogger.Msg(lo.SaveData());
                            sw.WriteLine(lo.SaveData());
                        }
                    } catch { }
                }
            }
        }

        public static void Load()
        {
            loaded = false;
            if(inEditor)
            {
                levelSelected = "temp-editorlevel.ffl";
            }


            if (!File.Exists(Path.Combine(levelsPath, levelSelected)))
            {
                using (StreamWriter sw = File.CreateText(Path.Combine(levelsPath, levelSelected)))
                {
                    sw.Flush();
                    sw.Dispose();
                }
            }

            //MelonLogger.Msg("i am going to shoot myself in the fucking head");
            if (!loadPress)
            {
                loadPress = true;
                string loadedLevel;

                using (StreamReader r = new StreamReader(Path.Combine(levelsPath, levelSelected)))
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
                        if (argList[0] == "Cylinder")
                        {
                            CylinderObject co = new CylinderObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                        }
                    }
                }
            }
            loaded = true;
        }

        public System.Collections.IEnumerator EnableEditor(bool doSceneLoad)
        {
            EnableLoading();
            isInGame = false;
            wipeScenes = true;
            // enable editor mode. enables controls and does stuff to camera
            if (doSceneLoad)
            {
                SceneManager.LoadScene("FallGuy_DodgeFall");
                goDoEditor = true;
            }
            while (SceneManager.GetActiveScene().name != "FallGuy_DodgeFall")
            {
                yield return new WaitForSeconds(0.1f);
            }
            GameObject introCams = GameObject.Find("IntroCams");
            introCams.active = false;
            GameObject mainCam = GameObject.Find("Main Camera Brain");
            mainCam.transform.rotation = new Quaternion(0.7071068f, 0, 0, 0.7071068f);
            mainCam.transform.position = new Vector3(0, 104, -136);
            selectionCube.transform.localScale = new Vector3(2, 2, 2);
            inEditor = true;
            LoadFromAssetbundle();
            try
            {
                Object.Destroy(GameObject.Find("----------------GAMEPLAY"));
                Object.Destroy(GameObject.Find("----------------ENVIRONMENT"));
            } catch { }
            loading.SetActive(false);

            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            AudioClip prefab = assetBundle.LoadAsset("just add water").Cast<AudioClip>();

            AudioSource source = GameObject.Find("YepRPC").AddComponent<AudioSource>();
            source.clip = prefab;
            source.loop = true;
            source.Play();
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
                    preloadList.Add(newObj);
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

            MelonCoroutines.Start(EnableEditor(false));
        }

        void SpawnYEP()
        {
            fagus(true);
        }

        public static void fagus(bool Yeah)
        {
            try
            {
                foreach (LevelObject cpo in loList)
                {
                    if (cpo.self != null)
                    {
                        if (cpo.self.name.Equals("Spawn"))
                            cpo.Update(globalGameStateClient);
                    }
                }
            } catch { }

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
            amogo.ChildByName("Bottom Bar").active = false;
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
            yield return new WaitForSeconds(0.1f);
            Preload("FallGuy_Obstacles_Season_4", "PB_GravityZone", "FoundGravity");
            yield return new WaitForSeconds(0.1f);
            Preload("FallGuy_Gauntlet_03", "Prefab_Conveyor (15)", "FoundConv");
        }

        public void OptClick()
        {
            amogo.ChildByName("Options Menu").SetActive(!amogo.ChildByName("Options Menu").active);
        }

        public void SaveOn()
        {
            amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(true);
        }

        public void SaveOff()
        {
            amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(false);
        }

        public void SaveBtn()
        {
            Save();
            SaveOff();
        }

        void ShowOkayge()
        {
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            GameObject prefab = assetBundle.LoadAsset("Mode Pick Canvas").Cast<GameObject>();
            okayge = GameObject.Instantiate(prefab);
            GameObject.Destroy(GameObject.Find("UICanvas_v2"));

            Action act = () => MelonCoroutines.Start(EnableEditor(true));
            UnityAction ua = (UnityAction)act;
            okayge.ChildByName("Make").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(1);
            ua = (UnityAction)act;
            okayge.ChildByName("Play").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => Application.Quit();
            ua = (UnityAction)act;
            okayge.ChildByName("Quit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => GameObject.Find("Client_UI_Canvas").ChildByName("Prefab_UI_Client_Game_Overlay").ChildByName("GameUI").ChildByName("PB_UI_InGameMenu").SetActive(true);
            ua = (UnityAction)act;
            okayge.ChildByName("FGSett").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(curPage - 1);
            ua = (UnityAction)act;
            okayge.ChildByName("Level Picker").ChildByName("Left").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(curPage + 1);
            ua = (UnityAction)act;
            okayge.ChildByName("Level Picker").ChildByName("Right").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            okayge.ChildByName("Level Picker").SetActive(false);
        }

        void FromBundle(string from)
        {
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];

            GameObject prefab2 = assetBundle.LoadAsset(from).Cast<GameObject>();
            var iloveamongus = GameObject.Instantiate(prefab2);
            iloveamongus.name = from;
            iloveamongus.transform.position += amogo.transform.up * 99999999999;
        }

        public void LoadFromAssetbundle()
        {
            Action act;
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            GameObject prefab = assetBundle.LoadAsset("Editor Canvas").Cast<GameObject>();

            if (assetBundle == null)
            {
                Debug.LogError("Failed to load AssetBundle!");
                return;
            }

            amogo = GameObject.Instantiate(prefab);
            amogo.ChildByName("Top Bar").ChildByName("Arrow").ChildByName("Button").gameObject.AddComponent<EditorArrowClick>();
            amogo.ChildByName("Bottom Bar").ChildByName("Arrow").ChildByName("Button").gameObject.AddComponent<EditorArrowClick>().down = true;
            amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(true);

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

            FromBundle("SlopeLel");
            FromBundle("Cylinder");

            UnityAction ua;
            ua = (UnityAction)(Action)SpawnYEP;
            amogo.ChildByName("Top Bar").ChildByName("Play").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            GameObject opt = amogo.ChildByName("Options Menu");
            ua = (UnityAction)(Action)OptClick;
            amogo.ChildByName("Top Bar").ChildByName("Settings").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            ua = (UnityAction)(() => MelonCoroutines.Start(Aweasome()));
            opt.ChildByName("Quit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            ua = (UnityAction)(Action)SaveOn;
            opt.ChildByName("Save Level").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            ua = (UnityAction)(Action)Load;
            opt.ChildByName("Load Level").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            ua = (UnityAction)(Action)SaveBtn;
            try
            {
                GameObject.Find("Yeah").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                ua = (UnityAction)(Action)SaveOff;
                GameObject.Find("Nah").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                //  ua = (UnityAction)(Action)IDunnoWhyItWontWorkNormally;
                loadPress = false;
            } catch { }

            try
            {
                act = () => ShowPicker(0);
                ua = (UnityAction)act;
                amogo.ChildByName("Top Bar").ChildByName("Geometry").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                act = () => ShowPicker(1);
                ua = (UnityAction)act;
                amogo.ChildByName("Top Bar").ChildByName("Decor").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                act = () => ShowPicker(2);
                ua = (UnityAction)act;
                amogo.ChildByName("Top Bar").ChildByName("Objects").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                act = () => ShowPicker(3);
                ua = (UnityAction)act;
                amogo.ChildByName("Top Bar").ChildByName("Triggers").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                act = () => ShowPicker(4);
                ua = (UnityAction)act;
                amogo.ChildByName("Top Bar").ChildByName("Gizmos").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                act = () => amogo.ChildByName("Object Selection").active = false;
                ua = (UnityAction)act;
                amogo.ChildByName("Object Selection").ChildByName("Exit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                act = () => amogo.ChildByName("Watermark").ChildByName("Image").GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(Utils.TexByName("i have aids"), new Rect(0, 0, 940, 477), new Vector2(0.5f, 0.5f));
                ua = (UnityAction)act;
                amogo.ChildByName("Object Selection").ChildByName("EasterEgg").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            } catch
            {
            }

            amogo.ChildByName("Timer").AddComponent<SpeedrunTimer>();
            amogo.ChildByName("Options Menu").SetActive(false);
            amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(false);

            GameObject rot = amogo.ChildByName("Top Bar").ChildByName("Rotator");

            GameObject camYEP = GameObject.Find("Main Camera Brain");
            Transform camTrans = camYEP.GetComponent<Cinemachine.CinemachineBrain>().transform;

            act = () => camTrans.RotateAround(selectionCube.transform.position, -1 * Camera.main.transform.up, 90);
            ua = (UnityAction)act;
            rot.ChildByName("LEFT").ChildByName("Button").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => camTrans.RotateAround(selectionCube.transform.position, Camera.main.transform.up, 90);
            ua = (UnityAction)act;
            rot.ChildByName("RIGHT").ChildByName("Button").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => camTrans.RotateAround(selectionCube.transform.position, -1 * Camera.main.transform.right, 90);
            ua = (UnityAction)act;
            rot.ChildByName("DOWN").ChildByName("Button").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => camTrans.RotateAround(selectionCube.transform.position, Camera.main.transform.right, 90);
            ua = (UnityAction)act;
            rot.ChildByName("UP").ChildByName("Button").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            amogo.ChildByName("Object Selection").active = false;
        }

        void ClearFuckshit()
        {
            for(int i2 = 0; i2 < amogo.ChildByName("Object Selection").transform.childCount; i2++)
            {
                var obj = amogo.ChildByName("Object Selection").transform.GetChild(i2).gameObject;

                if(obj.name.Contains("ObjectBtn(Clone)"))
                {
                    GameObject.Destroy(obj);
                }
            }
        }

        void ClearLevelPick()
        {
            for (int i2 = 0; i2 < okayge.ChildByName("Level Picker").transform.childCount; i2++)
            {
                var obj = okayge.ChildByName("Level Picker").transform.GetChild(i2).gameObject;

                if (obj.name.Contains("Template(Clone)"))
                {
                    GameObject.Destroy(obj);
                }
            }
        }

        void ShowPicker(int whichFuckShit)
        {
            //angry birds
            amogo.ChildByName("Object Selection").active = true;
            int row = -1;
            int col = 0;
            int shift = 50;
            GameObject template = amogo.ChildByName("Object Selection").ChildByName("ObjectBtn");
            template.active = true;
            var morgu = new GameObject();
            try
            { 
                ClearFuckshit();
            } catch (Exception ex) { MelonLogger.Msg(ex.ToString()); }

            foreach (ObjectPick a in fuckshit[whichFuckShit])
            {
                row++;
                if (row == 5)
                {
                    row = 0;
                    col--;
                }
                MelonLogger.Msg(row + "|" + col);

                var sasdasdasd = GameObject.Instantiate(template);
                sasdasdasd.GetComponent<RectTransform>().SetParent(template.transform.parent);
                sasdasdasd.transform.localScale = Vector2.one;
                try
                {
                    sasdasdasd.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(a.OnClick);

                    Action act = () => amogo.ChildByName("Object Selection").active = false;
                    UnityAction ua = (UnityAction)act;

                    sasdasdasd.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                    sasdasdasd.ChildByName("Image").GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(Utils.TexByName(a.icon), new Rect(0, 0, 300, 300), new Vector2(0.5f, 0.5f));
                }
                catch (Exception ex) { MelonLogger.Msg(ex.ToString() + "|" + sasdasdasd.ChildByName("Image").GetComponent<UnityEngine.UI.Image>() + "|" + a.icon); }
                sasdasdasd.GetComponent<RectTransform>().anchoredPosition = new Vector3(template.GetComponent<RectTransform>().anchoredPosition.x + (row * shift), (col * shift) + template.GetComponent<RectTransform>().anchoredPosition.y, 0);
            }

            template.active = false;
        }

        public static void SpawnFallGuy()
        {
            try
            {
                try
                {
                    preloadParent.SetActive(false);
                }
                catch { }

                if (!hasGuy || !demo)
                {
                    hasGuy = true;

                    inEditor = false;

                    isInGame = true;
                    var fallGuysCharacterPrefab = GetFallGuy(globalGameStateClient.CommonConfig);
                    var fallGuysCharacterObj = UnityEngine.Object.Instantiate(fallGuysCharacterPrefab);;
                    fallGuysCharacter = fallGuysCharacterObj.GetComponent<FallGuysCharacterController>();
                    Singleton<CustomisationManager>.Instance.ApplyCustomisationsToFallGuy(fallGuysCharacter.CachedGameObject, Singleton<GlobalGameStateClient>.Instance.PlayerProfile.CustomisationSelections, -1);
                    playerInput = fallGuysCharacterObj.AddComponent<FallGuysCharacterControllerInput>();
                    playerInput.enabled = true;

                    FallguyCustomisationHandler customise = fallGuysCharacterObj.GetComponent<FallguyCustomisationHandler>();

                    Color col = new Color(0.98f, 0.22f, 0.45f, 1);
                    customise.UpdateBodyColours(col, col);
                    customise.UpdateSmoothness(0,0);
                    customise.UpdateMetallic(0,0);
                //    FaceplateOption fo = new FaceplateOption();
                 //   fo.eyesColour = Color.red;
                  //  fo.faceColour = Color.blue;
                   // customise.UpdateFaceplateColours(fo);

                    fallGuysCharacter.name = "FallGuy";
                    fallGuysCharacter.transform.position = GameObject.Find("Spawn").transform.position;
                    fallGuysCharacter.transform.rotation = GameObject.Find("Spawn").transform.rotation;
                    fallGuysCharacter.IsControlledLocally = true;
                    fallGuysCharacter.IsLocalPlayer = true;
                    fallGuysCharacter.Lod = FG.Common.LODs.LodLevel.High;
                    //           fallGuysCharacter.MantleMotorFunction = new FG.Common.Character.TutorialMotorFunctionMantle();

                    playerInput.Start();
                    playerInput.SetPlayerIndex(0);
                    playerInput.AcceptInput = true;

                    cameraDirector = Object.FindObjectOfType<CameraDirector>();
                    cameraDirector.AddCloseCameraTarget(fallGuysCharacter.CachedGameObject, true);
                    cameraDirector.SetDesiredCloseTarget(fallGuysCharacter.CachedGameObject);
                    cameraDirector.UseCloseShot();

                    Singleton<RewiredManager>.Instance.SetActiveMap(0);

                    //clientGameManager = new ClientGameManager(GamePermission.Player, globalGameStateClient.ClientPlayerManager, globalGameStateClient.CommonConfig.VFXPrefabs, globalGameStateClient.NetObjectManager, true);
                    //globalGameStateClient.GameStateView.SetClientGameManager(clientGameManager);
                }
            } catch (Exception ex)
            {
                MelonLogger.Msg(ex.ToString());
            }
        }

    }
}
