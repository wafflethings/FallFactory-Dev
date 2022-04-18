#region Imports
using AudioConsts;
using Events;
using Fall_Factory.Components;
using Fall_Factory.Stages;
using FG.Common;
using FG.Common.CMS;
using FG.Common.Definition;
using FGClient;
using FGClient.CatapultServices;
using FGClient.UI;
using FMOD.Studio;
using FMODUnity;
using Harmony;
using Il2CppSystem.Collections;
using Levels.Obstacles;
using MelonLoader;
using MPG.Utility;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnhollowerRuntimeLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using static FG.Common.FallguyCustomisationHandler;
#endregion

[assembly: MelonInfo(typeof(FallFactory.Loader), "Fall Factory", "0.3.0", "Waffle")]
[assembly: MelonGame("Mediatonic", "FallGuys_client")]

namespace FallFactory
{

    public class Loader : MelonMod
    {
        //Since Loader has some non-static fields that need to be used in a static context, we set this to the current instance of the Loader class.
        public static Loader mainclass;

        //Bool that toggles the old UI, should be removed in final release. Toggle on F6.
        bool OldUI = false;

        //Name of the level to be loaded. As of 11/04/22, only applies for PlayLevel, not the editor.
        static string levelSelected;

        #region Things that are needed for Fall Guy spawning.
        public static GlobalGameStateClient globalGameStateClient;
        public static ClientGameManager clientGameManager;
        public static FallGuysCharacterController fallGuysCharacter;
        public static FallGuysCharacterControllerInput playerInput;
        public static CameraDirector cameraDirector;
        public static MultiplayerStartingPosition[] startingPositions;
        #endregion

        static string levelsPath = Path.Combine(MelonUtils.GameDirectory, @"Levels\");

        //When reading from a file, or creating new objects, they're added to this list.
        public static List<LevelObject> loList = new List<LevelObject>();

        //Self expl - maybe refactor to make this an enum, only 1 variable.
        public static bool isInGame = false;
        static bool inEditor = false;

        //Unsure what this does. The only idea I have is this really old comment:

        // 'loading into a scene doesnt work right bc it takes too long
        // so the oneditor events now happen on scene load if the godoeditor bool == true, then it's set to false'

        bool goDoEditor = false;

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

        //also temp, for square size
        string asdasda = "2";
        string asdasda1 = "2";
        string asdasda2 = "2";

        //objects that have been ctrl c'd
        List<LevelObject> clipboard = new List<LevelObject>();

        // stuff used for demo release
        public static bool demo = false;
        //these 2 are for demo, to prevent double loading and multi spawning
        static bool hasGuy = false;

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
        //ObjectMenu[0] is env, 1 is deco, 3 is objs, 4 triggers, 5 gizmos
        ObjectPick[][] ObjectMenu;

        LevelObject lastpick;

        string[] LoadingScreens =
        {
            "clicky_blueprint",
            "pek_blueprint",
            "pek_fellows",
            "techro_keyartload",
            "kingb_whipandnaenae"
        };

        Stage[] Stages =
        {
            new S1_Clouds(),
            new S1_Skybox_BlueTiles(),
            new S1_Slime(),
            new S1_Terrain(),

            new S2_Clouds(),
            new S2_Skybox_PeachTiles(),
            new S2_Skybox_PinkTiles(),
            new S2_Terrain(),

            new S3_Clouds(),
            new S3_Skybox_LavenderTiles(),
            new S3_Slime(),
            new S3_Terrain(),

            new S4_Clouds(),
            new S4_Skybox_PurpleTiles(),
            new S4_Skybox_PurpOrangePinkGradient(),
            new S4_Slime(),

            new S5_Clouds(),
            new S5_Skybox_BluYellowGreenGradient(),
            new S5_Skybox_TreeBG(),
            new S5_Slime()
        };

        string[] Difficulties =
        {
            "Easy",
            "Normal",
            "Hard",
            "Very Hard",
            "Impossible"
        };

        //current page for the level select ui
        int curPage;

        //loading screen lmaio
        public static GameObject loading;

        //the pause menu
        public static GameObject cool;

        //parent of the preloaded objects
        public static GameObject preloadParent;

        //list of preloaded objects
        static List<GameObject> preloadList = new List<GameObject>();

        //has the level Load();ed
        static bool loaded = false;

        public string[][] PreloadRegistry = //which objects should be preloaded
        {
           new string[] { "FallGuy_DrumTop", "PB_Drum_Large_Season5 (10)", "FoundLily" },
           new string[] { "FallGuy_Gauntlet_03", "PB_SpinnerBarSingle", "FoundBar" },
           new string[] { "FallGuy_Lava_02", "LavaVisuals", "FoundSlime" },
           new string[] { "FallGuy_Obstacles_Season_4", "PB_GravityZone", "FoundGravity" },
           new string[] { "FallGuy_Gauntlet_03", "Prefab_Conveyor (15)", "FoundConv" },
           new string[] { "FallGuy_Obstacles_Season_3", "PB_Fan_Standing", "FoundBlizz" }

        };

        void SelectLO(LevelObject lo)          
        {
            try
            {
                lastpick = lo;
                var lol = lo.Create(new Vector3(0, 0, 0));
                if (pagman != lol) { pagman = lol; lol.Update(globalGameStateClient); } else { GameObject.Destroy(lol.self); }
            } catch (Exception e)
            {
                MelonLogger.Msg(e.ToString());
            }
        }
        
        public override void OnApplicationStart()
        {
            Verify();

            mainclass = this;
            ClassInjector.RegisterTypeInIl2Cpp<StupidFuckingGravFix>();
            ClassInjector.RegisterTypeInIl2Cpp<KillPlayer>();
            ClassInjector.RegisterTypeInIl2Cpp<CheckPt>();
            ClassInjector.RegisterTypeInIl2Cpp<Interactor>();
            ClassInjector.RegisterTypeInIl2Cpp<EditorArrowClick>();
            ClassInjector.RegisterTypeInIl2Cpp<RPCHandler>();
            ClassInjector.RegisterTypeInIl2Cpp<OnClick>();
            ClassInjector.RegisterTypeInIl2Cpp<SpeedrunTimer>();

            AssetBundle.LoadFromFile(Path.Combine(MelonUtils.GameDirectory, @"Mods\Fall Factory\MainAssets.KEL"));

            ObjectMenu = new ObjectPick[][]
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
                new ObjectPick { Name = "Gravity Zone", icon = "gravico", OnClick = () => SelectLO(new GravityObject()) },
                new ObjectPick { Name = "Fan", icon = "i have aids", OnClick = () => SelectLO(new FanObject()) }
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
            int inttest = 0;
            MelonLogger.Msg("among " + inttest);
            //Does the scene already have a FallGuy?
            hasGuy = false;

            try
            {
                GameObject.Destroy(selectionCube);
                selectionCube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                selectionCube.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f);
                selectionCube.active = false;
                selectionCube.transform.position = Camera.current.transform.position + Camera.current.transform.forward * 20;
                selectionCube.transform.localScale = new Vector3(2, 2, 2);
            } catch { }
            loList.Clear();

            inEditor = false;
            if (goDoEditor)
            {
                MelonCoroutines.Start(EnableEditor(false));
                goDoEditor = false;
                selectionCube.active = true;
            }

            if (doSceneLoad)
            {
                PreloadSceneLoad();
            }
            Camera.current.gameObject.AddComponent<Interactor>();

            try
            {
                AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
                Texture2D asset = assetBundle.LoadAsset("AwesomeLoading").Cast<Texture2D>();
                Sprite daSprite = Sprite.Create(asset, new Rect(0.0f, 0.0f, asset.width, asset.height), new Vector2(0.5f, 0.5f), 100.0f);
                GameObject.Find("Prefab_UI_BootSplash(Clone)").ChildByName("Sprite").GetComponent<UnityEngine.UI.Image>().sprite = daSprite;
            } catch { }
        }

        void EnableLoading()
        {
            loading.SetActive(true);
            System.Random rnd = new System.Random();
            string YEP = LoadingScreens[rnd.Next(LoadingScreens.Count())];
            loading.ChildByName("Image").GetComponent<UnityEngine.UI.Image>().sprite =
                Sprite.Create(Utils.TexByName(YEP), new Rect(0, 0, 1920, 1080), new Vector2(0.5f, 0.5f));
        }

        public void Verify()
        {
            //    if((int)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds > 1645315200)
        //    { }

            foreach (MelonMod mod in MelonHandler.Mods) 
            {
                if(mod != this || MelonHandler.Mods.Count > 1)
                {
                    Application.Quit();
                }
            }
        }
        void OnMMClick()
        {
            //Destroys the Fall Guys UI, so it doesn't cover FF's.
            GameObject.Destroy(GameObject.Find("UICanvas_v2"));

            //Creates and DDOLs the object that manages Discord RPC.
            GameObject rpcGameObj = new GameObject();
            rpcGameObj.AddComponent<RPCHandler>();
            GameObject.DontDestroyOnLoad(rpcGameObj);
            rpcGameObj.name = "YepRPC";

            //Moves all preloaded objects to a parent, non destroy-on-load object, so they can be deactivated when not in use.
            preloadParent = new GameObject();
            GameObject.DontDestroyOnLoad(preloadParent);
            preloadParent.name = "Preload Parent";

            foreach (GameObject go in preloadList)
            {
                go.transform.parent = preloadParent.transform;
            }

            //Loads the LoadingScreen from AssetBundle, sets the 'loading' variable to an instance of it.
            //This is done for access later.
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            GameObject prefab1 = assetBundle.LoadAsset("LoadingScreen").Cast<GameObject>();
            loading = GameObject.Instantiate(prefab1);
            loading.name = "LoadingScreen";
            GameObject.DontDestroyOnLoad(loading);
            loading.SetActive(false);

            //Loads the Pause Menu from AssetBundle, sets the 'cool' variable to an instance of it.
            //This is done for access later.
            GameObject zamne = assetBundle.LoadAsset("Pause Menu").Cast<GameObject>();
            cool = GameObject.Instantiate(zamne);
            cool.name = "PauseMenu";
            GameObject.DontDestroyOnLoad(cool);
            cool.SetActive(false);

            //Assigns actions to Pause Menu buttons.
            Action act;
            UnityAction ua;

            act = () => { cool.SetActive(false); Time.timeScale = 1; };
            ua = (UnityAction)act;
            cool.ChildByName("Resume").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => { MelonCoroutines.Start(FFMainMenu_NotOnInit()); Time.timeScale = 1; };
            ua = (UnityAction)act;
            cool.ChildByName("Exit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            //Finally, shows the FF main screen.
            ShowFFMainMenu();
       }

        System.Collections.IEnumerator FFMainMenu_NotOnInit()
        {
            //Exits from in game -> FF menu.

            //This is just a nice empty scene, nothing but I think 1 sprite and a camera.
            SceneManager.LoadScene("StartUp");
            while (SceneManager.GetActiveScene().name != "StartUp")
            {
                yield return new WaitForSeconds(0.1f);
            }

            isInGame = false;

            //Disable pausemenu, enabled preloads, shows FF menu.
            cool.SetActive(false);
            preloadParent.SetActive(true);
            ShowFFMainMenu();
        }

        void ShowFFMainMenu()
        {
            //Load AssetBundle, load FF MM, create it.
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            GameObject prefab = assetBundle.LoadAsset("Mode Pick Canvas").Cast<GameObject>();
            okayge = GameObject.Instantiate(prefab);

            #region Big section - assigning actions to all MM buttons.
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

            act = () => okayge.ChildByName("FFSetts").SetActive(true);
            ua = (UnityAction)act;
            okayge.ChildByName("FFSett").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => okayge.ChildByName("FFSetts").SetActive(false);
            ua = (UnityAction)act;
            okayge.ChildByName("FFSetts").ChildByName("Close").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(curPage - 1);
            ua = (UnityAction)act;
            okayge.ChildByName("Level Picker").ChildByName("Left").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => LevelList(curPage + 1);
            ua = (UnityAction)act;
            okayge.ChildByName("Level Picker").ChildByName("Right").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            act = () => okayge.ChildByName("Level Picker").SetActive(false);
            ua = (UnityAction)act;
            okayge.ChildByName("Level Picker").ChildByName("Close").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            #endregion

            //And we're done, just disable the sub menus.
            okayge.ChildByName("Level Picker").SetActive(false);
            okayge.ChildByName("FFSetts").SetActive(false);
        }

        public System.Collections.IEnumerator PlayLevel(string filen)
        {
            //Clear all objects - last level's objects may still be loaded in the list.
            loList.Clear();

            RPCHandler.Yes = long.Parse(DateTimeOffset.Now.ToUnixTimeSeconds().ToString());
            RPCHandler.Ln1 = "Playing level";

            EnableLoading();

            //Set metadata - what level we're in, if we're in editor, and tell FF whether it should clear scenes of objects on load.
            levelSelected = filen;
            inEditor = false;

            int StageID = 0;
            string theScene = "FallGuy_DodgeFall";
            try
            {
                StageID = int.Parse(File.ReadLines(Path.Combine(levelsPath, levelSelected)).First().Split('|')[4]);
                theScene = Stages[StageID].Scene;
            } catch { }

            SceneManager.LoadScene(theScene);
            yield return new WaitForSeconds(1f);
            while (SceneManager.GetActiveScene().name != theScene)
            {
                 yield return new WaitForSeconds(0.1f);
            }

            try
            {
                //Disable stupid intro cams, so the main camera is the FallGuy player cam.
                GameObject introCams = GameObject.Find("IntroCams");
                introCams.active = false;
            }
            catch { }
            yield return new WaitForSeconds(1f);

            //Dear god, this code is really bad.
            //FF needs to load its 'gameplay UI'.
            //This is the actual ingame UI and the editor one, so it does that.
            //And since we're loading from the bundle (and whenever you use the gameplay UI you'll need them), FF also loads the obstacles in the bundle.
            //Then it finally adds button actions to our gameplay UI.
            LoadFromAssetbundle();

            Load();

            while (!loaded)
            {
                //Wait till level fully loads...
                yield return new WaitForSeconds(0.1f);
            }
                //Then wipe the scene.
                try
                {
                    Stages[StageID].Clean();
                } catch 
                {
                    GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
                    GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
                }

            fagus(true);
            loading.SetActive(false);
        }

        public override void OnUpdate()
        {

            if (Input.GetKeyDown(KeyCode.F6))
            {
                OldUI = !OldUI;
            }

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
                    .ChildByName("TitleScreenBacking").active == false)
                {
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
                    selectionCube.GetComponent<Renderer>().enabled = false;
                    selectionCube.transform.position = Camera.current.transform.position + Camera.current.transform.forward * 20f;
                    selectionCube.transform.position -= new Vector3(0, 0.4f, 0);
                } catch { }

                float FatJump = ((Camera.main.fieldOfView - 200) / 20) * 1.5f;

                if (Input.GetAxis("Mouse ScrollWheel") > 0 && Camera.main.fieldOfView + (int)FatJump < 179)
                {
                    Camera.main.fieldOfView += (int)FatJump;
                }

                if (Input.GetAxis("Mouse ScrollWheel") < 0 && Camera.main.fieldOfView-(int)FatJump > 1)
                {
                    Camera.main.fieldOfView -= (int)FatJump;
                }

                float movementSpeed = 1f;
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

                float camMulti = 3;
                if(Input.GetKey(KeyCode.LeftShift))
                {
                    camMulti = 15;
                }


                if (Input.GetKey(KeyCode.A))
                {
                    MoveCam(-Camera.current.transform.right * movementSpeed * Time.deltaTime *camMulti);
                }

                if (Input.GetKey(KeyCode.D))
                {
                    MoveCam(Camera.current.transform.right * movementSpeed * Time.deltaTime * camMulti);
                }

                if (Input.GetKeyDown(KeyCode.Q))
                {
                    MoveCam(Camera.current.transform.forward * movementSpeed);
                }

                if (Input.GetKeyDown(KeyCode.E))
                {
                    MoveCam(-Camera.current.transform.forward * movementSpeed);
                }

                if (Input.GetKey(KeyCode.W))
                {
                    MoveCam(Camera.current.transform.up * movementSpeed * Time.deltaTime * camMulti);
                }

                if (Input.GetKey(KeyCode.S))
                {
                    MoveCam(-Camera.current.transform.up * movementSpeed * Time.deltaTime * camMulti);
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

                    if(Input.GetKeyDown(KeyCode.R))
                    {
                        GameObject FallGuy = GameObject.Find("FallGuy");
                        FallGuy.transform.position = GameObject.Find("Spawn").transform.position;
                        FallGuy.transform.rotation = GameObject.Find("Spawn").transform.rotation;
                        FallGuy.GetComponent<Rigidbody>().velocity = Vector3.zero;
                        Loader.mainclass.Verify();

                        if (Loader.speedrunMode)
                        {
                            //Loader.fagus(false);
                            Loader.resetKek();
                        }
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
                    v3 = new Vector3(Screen.width - v3.x, Screen.height - v3.y, (Camera.current.transform.forward * 20).y);;
              //      MelonLogger.Msg("abog1");
                    pagman.Properties["Position"] = new Vector3((int)(Camera.main.ScreenToWorldPoint(v3).x) * 1, YEP.y, (int)(Camera.main.ScreenToWorldPoint(v3).z) * 1);
               //     MelonLogger.Msg("abog2");
                    pagman.self.transform.position = (Vector3)pagman.Properties["Position"];
               //     MelonLogger.Msg("abog3");
                    if (pagman != null && Input.GetMouseButtonDown(0))
                    {
                        pagman.Update(globalGameStateClient);
                        pagman = null;
                        SelectLO(lastpick);
                    }
                }

            }
            catch { /*(Exception ex) { MelonLogger.Msg("joe lol" + ex.ToString()); */}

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
                        lo.Properties["Position"] = (Vector3)lo.Properties["Position"] + v3;
                        lo.Update(globalGameStateClient);
                    }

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
            FileInfo fi = new FileInfo(Path.Combine(levelsPath, "temp-editorlevel.ffl"));
            using (StreamWriter sw = fi.CreateText())
            {
                MelonLogger.Msg(loList.Count() + "amongus");
                foreach (LevelObject lo in loList)
                {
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

        public static void Load(bool FromLoadSceneButton = false)
        {
            string err = "**--- Fall Factory Error Report ---**";
            string lastLine = "NO LAST LINE DONE - SEND FULL FILE";
            try {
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
                        lastLine = readLine;

                        if (inEditor && FromLoadSceneButton)
                        {
                            if(argList[0] == "LEVELPROPERTIES")
                            {
                                MelonCoroutines.Start(Loader.mainclass.EnableEditor(true, mainclass.Stages[int.Parse(argList[4])], true));
                                return;
                            }
                        }

                        #region IMPORTANT PART - Object registry
                        if (argList[0] == "LEVELPROPERTIES")
                        {
                            PropsObject co = new PropsObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Insert(0,co);
                        }
                        else
                        if (argList[0] == "Cube")
                        {
                            CubeObject co = new CubeObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                        } else
                        if (argList[0] == "Gravity")
                        {
                            GravityObject co = new GravityObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                        } else
                        if (argList[0] == "Fan")
                        {
                            FanObject co = new FanObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                        } else
                        if (argList[0] == "Spawn")
                        {
                            SpawnObject so = new SpawnObject();
                            so.ParseData(readLine);
                            so.Update(globalGameStateClient);
                            loList.Add(so);
                        } else 
                        if (argList[0] == "Conveyor")
                        {
                            ConveyorObject coo = new ConveyorObject();
                            coo.ParseData(readLine);
                            coo.Update(globalGameStateClient);
                            loList.Add(coo);
                        } else 
                        if (argList[0] == "Bar")
                        {
                            BarObject bo = new BarObject();
                            bo.ParseData(readLine);
                            bo.Update(globalGameStateClient);
                            loList.Add(bo);
                        } else 
                        if (argList[0] == "Lily")
                        {
                            LilyObject llo = new LilyObject();
                            llo.ParseData(readLine);
                            llo.Update(globalGameStateClient);
                            loList.Add(llo);
                        } else 
                        if (argList[0] == "Death")
                        {
                            DeathObject dtho = new DeathObject();
                            dtho.ParseData(readLine);
                            dtho.Update(globalGameStateClient);
                            loList.Add(dtho);
                        } else 
                        if (argList[0] == "Slime")
                        {
                            SlimeObject slmo = new SlimeObject();
                            slmo.ParseData(readLine);
                            slmo.Update(globalGameStateClient);
                            loList.Add(slmo);
                        } else 
                        if (argList[0] == "Checkpt")
                        {
                            CheckptObject cpo = new CheckptObject();
                            cpo.ParseData(readLine);
                            cpo.Update(globalGameStateClient);
                            loList.Add(cpo);
                        } else 
                        if (argList[0] == "Slope")
                        {
                            SlopeObject co = new SlopeObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                        } else 
                        if (argList[0] == "Cylinder")
                        {
                            CylinderObject co = new CylinderObject();
                            co.ParseData(readLine);
                            co.Update(globalGameStateClient);
                            loList.Add(co);
                            #endregion
                        }
                        else 
                        {
                            if (argList[0] != "" || !argList[0].StartsWith("//"))
                            {
                                //kill yourself
                                MelonLogger.Msg("a".Substring(4));
                            }
                        }
                    }
                }
            loaded = true;
            }
            catch (Exception ex)
            {
                string gaming = ex.ToString();
                if (ex.ToString().Contains("startIndex"))
                {
                    gaming = "Self-induced crash - invalid levelobject fault.";
                }
                //Load need to be in trycatch in all cases, as it is prone to error (due to the program or bad level files) and bad levels shouldn't cause crashing.
                System.Windows.Forms.MessageBox.Show("Fall Factory has encountered an error with the level you just tried to load :(.\n" +
                    "\nI have no idea why this is happening, so please send me a crash report?" +
                    "\nJoin the Fall Factory Discord, discord.gg/Q5hqfFckas, and send a report in the channel called #[]〕internal-error." +
                    "\nThe details I need have been copied to your clipboard." +
                    "\n\nThanks for your help keeping FF barely functional.\n\nIf it is possible, FF will try to load the level, but things may be broken.", "Fall Factory Error!", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);

                err += "\nThe exception is: \n```" + gaming + "```"; 
                err += "\nThe last line is: \n```" + lastLine + "```";

                System.Windows.Forms.Clipboard.SetText(err);

                if (ex.ToString().Contains("startIndex"))
                {
                    MelonCoroutines.Start(mainclass.FFMainMenu_NotOnInit());
                }
            }
        }

        public System.Collections.IEnumerator EnableEditor(bool doSceneLoad, Stage stage = null, bool shouldLoad = false)
        {
            if (stage == null)
            {
                stage = Stages[0];
            }

            MelonLogger.Msg("bruh");
            EnableLoading();
            isInGame = false;
            // enable editor mode. enables controls and does stuff to camera
            if (doSceneLoad)
            {
                SceneManager.LoadScene(stage.Scene);
                goDoEditor = true;
            }
            while (SceneManager.GetActiveScene().name != stage.Scene)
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
                stage.Clean();
            } catch { }
            if(shouldLoad)
            {
                Load();
            }
            loading.SetActive(false);
        }

        public static GameObject GetObject(CommonConfig config, string prefabName)
        {
            GameObject prefab = null;
            foreach (var obj in config.networkedObjectPrefabs)
            {
                if (obj.name == prefabName) prefab = obj;
            }
            return prefab;
        }

        private static GameObject GetFallGuy(CommonConfig config)
        {
            GameObject prefab = null;
            foreach (var obj in config.networkedObjectPrefabs)
            {
                if (obj.name == "FallGuy") prefab = obj;
            }
            return prefab;
        }

        #region Preload stuff, probably don't mess with it unless you can optimise or fix it (code is bad and old)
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

        private System.Collections.IEnumerator DoPreload()
        {
            float PerScene_Interval = 0.1f;
            foreach (string[] s in PreloadRegistry) 
            {
         //       while(!PreloadComplete) {
                yield return new WaitForSeconds(PerScene_Interval);
          //          }
                Preload(s[0], s[1], s[2]);
            }
        }

        public void Preload(String scene, String goName, String saveName)
        {
            preloadGameobj = goName;
            preloadScene = scene;
            preloadSaveName = saveName;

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

        #endregion

        #region Spawning Fall Guy

        public static void SpawnFallGuy()
        {

            try
            {
                try
                {
                    preloadParent.SetActive(false);
                }
                catch { }

                if (!hasGuy)
                {
                    hasGuy = true;

                    inEditor = false;

                    isInGame = true;
                    var fallGuysCharacterPrefab = GetFallGuy(globalGameStateClient.CommonConfig);
                    var fallGuysCharacterObj = UnityEngine.Object.Instantiate(fallGuysCharacterPrefab); ;
                    fallGuysCharacter = fallGuysCharacterObj.GetComponent<FallGuysCharacterController>();
                    Singleton<CustomisationManager>.Instance.ApplyCustomisationsToFallGuy(fallGuysCharacter.CachedGameObject, Singleton<GlobalGameStateClient>.Instance.PlayerProfile.CustomisationSelections, -1);
                    playerInput = fallGuysCharacterObj.AddComponent<FallGuysCharacterControllerInput>();
                    playerInput.enabled = true;

                    FallguyCustomisationHandler customise = fallGuysCharacterObj.GetComponent<FallguyCustomisationHandler>();

                    Color col = new Color(0.98f, 0.22f, 0.45f, 1);
                    customise.UpdateBodyColours(col, col);
                    customise.UpdateSmoothness(0, 0);
                    customise.UpdateMetallic(0, 0);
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

                    cameraDirector = GameObject.FindObjectOfType<CameraDirector>();
                    cameraDirector.AddCloseCameraTarget(fallGuysCharacter.CachedGameObject, true);
                    cameraDirector.SetDesiredCloseTarget(fallGuysCharacter.CachedGameObject);
                    cameraDirector.UseCloseShot();

                    Singleton<RewiredManager>.Instance.SetActiveMap(0);

                    //clientGameManager = new ClientGameManager(GamePermission.Player, globalGameStateClient.ClientPlayerManager, globalGameStateClient.CommonConfig.VFXPrefabs, globalGameStateClient.NetObjectManager, true);
                    //globalGameStateClient.GameStateView.SetClientGameManager(clientGameManager);

                    //    PlayFMOD("BNK_Music_Menu_Default", "MUS_MainMenu_LP");
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Msg(ex.ToString());
            }
        }

        public static void fagus(bool Yeah)
        {
            preloadParent.SetActive(false);
            try
            {
                foreach (LevelObject cpo in loList)
                {
                    if (cpo.self != null)
                    {
                        if (cpo.self.name.Equals("Spawn") || cpo.self.name.Equals("Gravity"))
                            cpo.Update(globalGameStateClient);
                    }
                }
            } catch { }

            foreach (COMMON_Rotator r in GameObject.FindObjectsOfType<COMMON_Rotator>())
            {
                r._waitForRoundStart = false;
                r._syncToServer = false;
            }

            amogo.ChildByName("Top Bar").active = false;
            amogo.ChildByName("Bottom Bar").active = false;
            if (speedrunMode)
            {
                speedrunPause = true;
                Time.timeScale = 0;
            }

            if (Yeah)
            {
                SpawnFallGuy();
            }

            /*foreach (GameObject g in GameObject.FindObjectsOfType<GameObject>())
            {
                try
                {
                    //   MelonLogger.Msg(g.name);
                    if (g.name == "Gravity")
                    {
                        MelonLogger.Msg(g.GetComponent<BoxCollider>().enabled + "i sure do love among us");
                        g.GetComponent<BoxCollider>().enabled = true;
                        MelonLogger.Msg(g.GetComponent<BoxCollider>().enabled + "and now");
                    }
                }
                catch (Exception ex)
                {
                    MelonLogger.Msg("i hate among us" + ex.ToString());
                }
            }*/
        }

        #endregion

        #region Old 0.2.3 demo UI - remove soon!
        public override void OnGUI()
        {

            if (OldUI)
            {
                if (!demo)
                {
                    if (GUI.Button(new Rect(123, 100+80, 90, 20), "FallGuy"))
                    {
                        fagus(true);
                    }
                    if (GUI.Button(new Rect(123, 160 + 80, 90, 20), "Save"))
                    {
                        Save();
                    }
                    if (GUI.Button(new Rect(123, 180 + 80, 90, 20), "Load"))
                    {
                        Load();
                    }
                    rCube = GUI.TextField(new Rect(20, 200 + 80, 90, 20), rCube);
                    gCube = GUI.TextField(new Rect(20, 220 + 80, 90, 20), gCube);
                    bCube = GUI.TextField(new Rect(20, 240 + 80, 90, 20), bCube);
                    if (GUI.Button(new Rect(20, 450 + 80, 90, 20), "Create selected"))
                    {
                        pagman.Create(Camera.current.transform.position + Camera.current.transform.forward * 20);
                    }

                    asdasda = GUI.TextField(new Rect(70, 380 + 80, 30, 20), asdasda);
                    asdasda1 = GUI.TextField(new Rect(100, 380 + 80, 30, 20), asdasda1);
                    asdasda2 = GUI.TextField(new Rect(130, 380 + 80, 30, 20), asdasda2);
                    selectionCube.transform.localScale = new Vector3(float.Parse(asdasda), float.Parse(asdasda1), float.Parse(asdasda2));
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

        #endregion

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
            // This is one of the biggest methods in the FF program, but it isn't that bad.

            // Firstly, we load the AssetBundle, and get our Gameplay Canvas.
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            GameObject prefab = assetBundle.LoadAsset("Gameplay Canvas").Cast<GameObject>();

            if (assetBundle == null)
            {
                Debug.LogError("Failed to load AssetBundle!");
                return;
            }

            // We instantiate it, and add the component that makes the dropdown arrow work.
            amogo = GameObject.Instantiate(prefab);
            amogo.ChildByName("Top Bar").ChildByName("Arrow").ChildByName("Button").gameObject.AddComponent<EditorArrowClick>();
            amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(true);

            #region Unused code, but keep it since I might need it later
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
            #endregion

            #region This part is big - just assigning actions to buttons.
            Action act;
            UnityAction ua;

            ua = (UnityAction)(() => { fagus(true); amogo.ChildByName("Options Menu").SetActive(false); });
            amogo.ChildByName("Top Bar").ChildByName("Play").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            GameObject opt = amogo.ChildByName("Options Menu");

            ua = (UnityAction)(() => amogo.ChildByName("Options Menu").SetActive(!amogo.ChildByName("Options Menu").active));
            amogo.ChildByName("Top Bar").ChildByName("Settings").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            ua = (UnityAction)(() => MelonCoroutines.Start(FFMainMenu_NotOnInit()));
            opt.ChildByName("Quit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            ua = (UnityAction)(() => amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(true));
            opt.ChildByName("Save Level").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            ua = (UnityAction)(() => 
            { 
                foreach (LevelObject o in loList)
                {
                    GameObject.Destroy(o.self);
                    loList.Remove(o);
                }
                Load(true); 
            });
            opt.ChildByName("Load Level").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            ua = (UnityAction)(() => amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(true));
            opt.ChildByName("Save Level").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            ua = (UnityAction)(Action)DetailsMenu;
            opt.ChildByName("Details").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

            try
            {
                ua = (UnityAction)(() => { Save(); amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(false); });
                amogo.ChildByName("Options Menu").ChildByName("Confirm").ChildByName("Yeah").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                ua = (UnityAction)(() => amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(false));
                amogo.ChildByName("Options Menu").ChildByName("Confirm").ChildByName("Nah").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            } catch { }

            try
            {
                ua = (UnityAction)(() => ShowPicker(0));
                amogo.ChildByName("Top Bar").ChildByName("Geometry").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                ua = (UnityAction)(() => ShowPicker(1));
                amogo.ChildByName("Top Bar").ChildByName("Decor").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                ua = (UnityAction)(() => ShowPicker(2));
                amogo.ChildByName("Top Bar").ChildByName("Objects").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                ua = (UnityAction)(() => ShowPicker(3));
                amogo.ChildByName("Top Bar").ChildByName("Triggers").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                ua = (UnityAction)(() => ShowPicker(4));
                amogo.ChildByName("Top Bar").ChildByName("Gizmos").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                ua = (UnityAction)(() => amogo.ChildByName("Object Selection").active = false);
                amogo.ChildByName("Object Selection").ChildByName("Exit").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                act = () => amogo.ChildByName("Watermark").ChildByName("Image").GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(Utils.TexByName("i have aids"), new Rect(0, 0, 940, 477), new Vector2(0.5f, 0.5f));
                ua = (UnityAction)act;
                amogo.ChildByName("Object Selection").ChildByName("EasterEgg").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            } catch
            {
            }

            //This is for the cam rotator.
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
            #endregion

            //Add speedrun timer component, and hide submenus
            amogo.ChildByName("Timer").AddComponent<SpeedrunTimer>();
            amogo.ChildByName("Options Menu").SetActive(false);
            amogo.ChildByName("Options Menu").ChildByName("Confirm").SetActive(false);
            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").SetActive(false);
            amogo.ChildByName("Object Selection").active = false;

            //Since every time the gameplay UI is needed so are the obstacles from assetbundle, we load those as well.
            FromBundle("SlopeLel");
            FromBundle("Cylinder");
        }

        #region For the weird menus with objects, namely LevelSelect + ObjectPicker
        void ClearObjectMenu()
        {
            //Name self explanatory 
            for (int i2 = 0; i2 < amogo.ChildByName("Object Selection").transform.childCount; i2++)
            {
                var obj = amogo.ChildByName("Object Selection").transform.GetChild(i2).gameObject;

                if(obj.name.Contains("ObjectBtn(Clone)"))
                {
                    GameObject.Destroy(obj);
                }
            }
        }

        public void LevelList(int page)
        {
            DirectoryInfo d = new DirectoryInfo(levelsPath);
            FileInfo[] Files = d.GetFiles("*.ffl");

            if (page <= 0) { return; }

            if (Files.Count()-1 >= ((page - 1) * 5))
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
                        if (yepIndex >= (page - 1) * 5 && yepIndex < page * 5)
                        {
                            GameObject go = GameObject.Instantiate(temp);
                            go.transform.SetParent(okayge.ChildByName("Level Picker").transform);
                            go.transform.localScale = Vector2.one;
                            go.GetComponent<RectTransform>().anchoredPosition = new Vector3(temp.GetComponent<RectTransform>().anchoredPosition.x, (y * shift) + temp.GetComponent<RectTransform>().anchoredPosition.y, 0);
                            go.ChildByName("LegacyLabel").GetComponent<UnityEngine.UI.Text>().text = file.Name + "\n(No metadata?)";
                            go.ChildByName("LegacyLabel (1)").GetComponent<UnityEngine.UI.Text>().text = file.Name + "\n(No metadata?)";

                            go.ChildByName("LevelName").GetComponent<UnityEngine.UI.Text>().text = "";
                            go.ChildByName("LevelName (1)").GetComponent<UnityEngine.UI.Text>().text = "";

                            go.ChildByName("Author").GetComponent<UnityEngine.UI.Text>().text = "";
                            go.ChildByName("Author (1)").GetComponent<UnityEngine.UI.Text>().text = "";

                            go.ChildByName("Difficulty").GetComponent<UnityEngine.UI.Text>().text = "";
                            go.ChildByName("Difficulty (1)").GetComponent<UnityEngine.UI.Text>().text = "";

                            string firstLine = File.ReadLines(file.FullName).First();
                            if(File.ReadLines(file.FullName).First().Split('|')[0].Equals("LEVELPROPERTIES"))
                            {
                                go.ChildByName("LegacyLabel").GetComponent<UnityEngine.UI.Text>().text = "";
                                go.ChildByName("LegacyLabel (1)").GetComponent<UnityEngine.UI.Text>().text = "";

                                string levelname = firstLine.Split('|')[1];
                                string author = firstLine.Split('|')[2];
                                string diff = Difficulties[int.Parse(firstLine.Split('|')[3])];

                                go.ChildByName("LevelName").GetComponent<UnityEngine.UI.Text>().text = levelname;
                                go.ChildByName("LevelName (1)").GetComponent<UnityEngine.UI.Text>().text = levelname;

                                go.ChildByName("Author").GetComponent<UnityEngine.UI.Text>().text = author;
                                go.ChildByName("Author (1)").GetComponent<UnityEngine.UI.Text>().text = author;

                                go.ChildByName("Difficulty").GetComponent<UnityEngine.UI.Text>().text = diff;
                                go.ChildByName("Difficulty (1)").GetComponent<UnityEngine.UI.Text>().text = diff;
                            }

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

        void ClearLevelPick()
        {
            //Name self explanatory 
            for (int i2 = 0; i2 < okayge.ChildByName("Level Picker").transform.childCount; i2++)
            {
                var obj = okayge.ChildByName("Level Picker").transform.GetChild(i2).gameObject;

                if (obj.name.Contains("Template(Clone)"))
                {
                    GameObject.Destroy(obj);
                }
            }
        }

        void ShowPicker(int whichObjectMenu)
        {
            //angry birds

            //Update from 11/04/22: I don't understand the above comment.

            amogo.ChildByName("Object Selection").active = true;

            //This code is pretty bad.  It's a bunch of magic numbers, but I'll try to explain.

            //Row and column - fairly self explanatory.
            int row = -1;
            int col = 0;

            //How much the button should shift for every row and col.
            int shift = 50;

            //The template is the button that is cloned for the object buttons.
            GameObject template = amogo.ChildByName("Object Selection").ChildByName("ObjectBtn");
            template.active = true;

            var morgu = new GameObject();

            // Since there is only one canvas for the object selector, we clear so last time's buttons disappear.
            ClearObjectMenu();

            foreach (ObjectPick IncrementObject in ObjectMenu[whichObjectMenu])
            {
                //Increment it, this code it a little wack but it doesn't need changing.
                row++;
                if (row == 5)
                {
                    row = 0;
                    col--;
                }

                var currentButton = GameObject.Instantiate(template);
                currentButton.GetComponent<RectTransform>().SetParent(template.transform.parent);
                currentButton.transform.localScale = Vector2.one;

                //Current object gets its stuff, the OnClick, icon, etc.
                currentButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(IncrementObject.OnClick);

                Action act = () => amogo.ChildByName("Object Selection").active = false;
                UnityAction ua = (UnityAction)act;

                currentButton.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
                currentButton.ChildByName("Image").GetComponent<UnityEngine.UI.Image>().sprite = Sprite.Create(Utils.TexByName(IncrementObject.icon), new Rect(0, 0, 300, 300), new Vector2(0.5f, 0.5f));
                
                //And finally set the position.
                currentButton.GetComponent<RectTransform>().anchoredPosition = new Vector3(template.GetComponent<RectTransform>().anchoredPosition.x + (row * shift), (col * shift) + template.GetComponent<RectTransform>().anchoredPosition.y, 0);
            }

            //Work is done with the template, so it's gone.
            template.active = false;
        }
        #endregion

        #region The entire Level Details functionality 

        public void DetailsMenu()
        {

            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").SetActive(true);
            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Confirm").SetActive(false);
            UnityAction act = (UnityAction)(() => 
            {
                Racism();
            });

            UnityEngine.UI.Dropdown StageDropdown = amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Stages").GetComponent<UnityEngine.UI.Dropdown>();
            StageDropdown.ClearOptions();

            Il2CppSystem.Collections.Generic.List<string> SDlist = new Il2CppSystem.Collections.Generic.List<string>();
            foreach (Stage yep in Stages)
            {
                SDlist.Add(yep.Name);
            }
            StageDropdown.AddOptions(SDlist);

            UnityEngine.UI.Dropdown DiffsDropdown = amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Difficulty").GetComponent<UnityEngine.UI.Dropdown>();
            DiffsDropdown.ClearOptions();

            Il2CppSystem.Collections.Generic.List<string> DDlist = new Il2CppSystem.Collections.Generic.List<string>();
            foreach (string yep in Difficulties)
            {
                DDlist.Add(yep);
            }
            DiffsDropdown.AddOptions(DDlist);

            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Save").GetComponent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();
            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Save").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(act);

            PropsObject daProperties = CurLevelObject();
            
            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Name").GetComponent<UnityEngine.UI.InputField>().text = 
                (string)daProperties.Properties["Name"];
            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Author").GetComponent<UnityEngine.UI.InputField>().text =
                (string)daProperties.Properties["Author"];
            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Difficulty").GetComponent<UnityEngine.UI.Dropdown>().value =
                (int)daProperties.Properties["Difficulty"];
            amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Stages").GetComponent<UnityEngine.UI.Dropdown>().value =
                (int)daProperties.Properties["StageID"];
        }

        void Racism()
        {
            PropsObject daProperties = CurLevelObject();
            MelonLogger.Msg((int)daProperties.Properties["StageID"] + "yes" + amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Stages").GetComponent<UnityEngine.UI.Dropdown>().value);
            bool HasThingyChanged = 
                (int)daProperties.Properties["StageID"] != 
                amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Stages").GetComponent<UnityEngine.UI.Dropdown>().value;



            daProperties.Properties["Name"] =
                    amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Name").GetComponent<UnityEngine.UI.InputField>().text;
            daProperties.Properties["Author"] =
                amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Author").GetComponent<UnityEngine.UI.InputField>().text;
            daProperties.Properties["Difficulty"] =
                amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Difficulty").GetComponent<UnityEngine.UI.Dropdown>().value;
            daProperties.Properties["StageID"] =
                amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Stages").GetComponent<UnityEngine.UI.Dropdown>().value;
            MelonLogger.Msg("floppa");
            daProperties.Update(globalGameStateClient);
            MelonLogger.Msg("floppa1");
            daProperties.Save(loList);
            MelonLogger.Msg("floppa2");

            if (HasThingyChanged)
            {
                GameObject confirm = amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").ChildByName("Confirm");
                MelonLogger.Msg(confirm.active + "conf active");
                confirm.SetActive(true);

                confirm.ChildByName("Yeah").GetComponent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();
                confirm.ChildByName("Nah").GetComponent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();

                confirm.ChildByName("Yeah").GetComponent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();

                UnityAction ua = (Action)(() => { amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").SetActive(false); });
                confirm.ChildByName("Nah").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);

                ua = (Action)(() => { Save(); MelonLogger.Msg("bruj"); MelonCoroutines.Start(EnableEditor(true, Stages[(int)daProperties.Properties["StageID"]], true)); });
                confirm.ChildByName("Yeah").GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
            } else
            {
                amogo.ChildByName("Options Menu").ChildByName("DetailsMenu").SetActive(false);
            }
        }

        public PropsObject CurLevelObject()
        {
            foreach (LevelObject lo in loList)
            {
                if(lo.GetType() == typeof(PropsObject))
                {
                    return (PropsObject)lo;
                }
            }
            return (PropsObject)new PropsObject().Create(Vector3.zero);
        }

        #endregion
        static void PlayFMOD(string bankname, string trackname)
        {
            //I did the code for this method at literally 2 am
            //Not only do I not know how it works, but the code is also terrible and only works for like 2 soundbanks
            //This program is open source, please do my job for me

            SceneSoundBanksSO sbs = new SceneSoundBanksSO();
            sbs.SoundBanksToLoad = new string[1] { bankname };

            SoundBankLoader sbl = new FMODUnity.SoundBankLoader();
            sbl._soundbanksToLoad = sbs;
            sbl.LoadBanks();

            EventInstance? _musicEvt;
            _musicEvt = Singleton<AudioManager>.Instance.CreateAudioEventWithKey(trackname).Value;
            Singleton<AudioManager>.Instance.StartAudioEvent(_musicEvt.Value);
        }
    }
}