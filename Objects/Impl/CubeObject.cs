using FGClient;
using FGTools_Internal;
using MelonLoader;
using MPG.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FG_Level_Loader
{
    class CubeObject : LevelObject 
    {
        GameObject gameObjectType = GameObject.CreatePrimitive(PrimitiveType.Cube); // when creating, what gameobject should it make?
        String name = "Cube"; // when instantiating, what should the object be named?

        public CubeObject()
        {
            Properties.Add("Colour", new Color());
        }

        public override LevelObject Create(Vector3 pos)
        {
            CubeObject lo = new CubeObject();
            lo.Properties["Position"] = pos;
            lo.Properties["Scale"] = Loader.selectionCube.transform.localScale;
            lo.Properties["Rotation"] = Loader.selectionCube.transform.rotation;
            try { lo.Properties["Colour"] = new Color(float.Parse(Loader.rCube), float.Parse(Loader.gCube), float.Parse(Loader.bCube)); }
            catch { lo.Properties["Colour"] = new Color(0.2978f, 0.6573f, 0.9151f); }
            lo.Update(Loader.globalGameStateClient);
            Loader.loList.Add(lo);
            return lo;
        }

        public override string Name()
        {
            return name;
        }
        public override void Save(List<LevelObject> objectList)
        {
            base.Save(objectList);

            CubeObject objForList = new CubeObject();
            objForList.Properties["Position"] = Properties["Position"];
            objForList.Properties["Scale"] = Properties["Scale"];
            objForList.Properties["Rotation"] = Properties["Rotation"];
            objForList.Properties["Colour"] = Properties["Colour"];
            objectList.Add(objForList); // creates a new object, applies the properties to it, and adds it to the list
        }

        public override void Update(GlobalGameStateClient ggsc)
        {
            MelonLogger.Msg("clash royale 1");
            if (self == null)
            {
                gameObjectType.transform.position += gameObjectType.transform.forward * 999999; // have to do this because for some weird reason the only way to get a PrimitiveType to a gameobject is with CreatePrimitive
                // but when i do that it makes the GO so i have move it way off, cant destroy or then it only can update once
                self = GameObject.Instantiate(gameObjectType);
            }

            MelonLogger.Msg("clash royale 2");

            self.GetComponent<Renderer>().material = Singleton<GlobalGameStateClient>.Instance.CommonConfig.materials[0];
            MelonLogger.Msg("clash royale 3");
            self.name = name;
            self.transform.position = (Vector3)Properties["Position"];
            self.transform.rotation = (Quaternion)Properties["Rotation"];
            self.transform.localScale = (Vector3)Properties["Scale"]; // set all the object-specific properties here
            MelonLogger.Msg("clash royale 4");
            self.GetComponent<Renderer>().material.color = (Color)Properties["Colour"];
            MelonLogger.Msg("clash royale 5");
            
            MelonLogger.Msg("clash royale 6");


            self.AddComponent<StaticGeometryHashID>();
            self.GetComponent<StaticGeometryHashID>().HashID = (int)69.420;

            MelonLogger.Msg("clash royale 7");
            MeshFilter = self.GetComponent<MeshFilter>();

            base.Update(ggsc);
        }

        public override string SaveData()
        {
            return
            name + "|" +
            ((Vector3)Properties["Position"]).x + "|" + ((Vector3)Properties["Position"]).y + "|" + ((Vector3)Properties["Position"]).z + "|" +
            ((Quaternion)Properties["Rotation"]).x + "|" + ((Quaternion)Properties["Rotation"]).y + "|" + ((Quaternion)Properties["Rotation"]).z + "|" + ((Quaternion)Properties["Rotation"]).w + "|" +
            ((Vector3)Properties["Scale"]).x + "|" + ((Vector3)Properties["Scale"]).y + "|" + ((Vector3)Properties["Scale"]).z + "|" +
            ((Color)Properties["Colour"]).r + "|" + ((Color)Properties["Colour"]).g +"|" + ((Color)Properties["Colour"]).b;
        }

        public override void ParseData(string data)
        {
            string[] argList = data.Split('|');
            name = argList[0];
            Properties["Position"] = new Vector3(float.Parse(argList[1]), float.Parse(argList[2]), float.Parse(argList[3]));
            Properties["Rotation"] = new Quaternion(float.Parse(argList[4]), float.Parse(argList[5]), float.Parse(argList[6]), float.Parse(argList[7]));
            Properties["Scale"] = new Vector3(float.Parse(argList[8]), float.Parse(argList[9]), float.Parse(argList[10]));
            Properties["Colour"] = new Color(float.Parse(argList[11]), float.Parse(argList[12]), float.Parse(argList[13]));
        }
    }
}
