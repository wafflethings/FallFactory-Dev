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
    class LilyObject : LevelObject 
    {
        GameObject gameObjectType; // when creating, what gameobject should it make?
        String name = "Lily"; // when instantiating, what should the object be named?

        public LilyObject()
        {
            Properties.Add("Bounce", new Vector3());
        }

        public override LevelObject Create(Vector3 pos)
        {
            LilyObject lo = new LilyObject();
            lo.Properties["Position"] = pos;
            lo.Properties["Scale"] = new Vector3(0.34f, 0.34f, 0.34f);
            lo.Properties["Rotation"] = Loader.selectionCube.transform.rotation;
            lo.Properties["Bounce"] = new Vector3(0, 20, 0);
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

            LilyObject objForList = new LilyObject();
            objForList.Properties["Position"] = Properties["Position"];
            objForList.Properties["Scale"] = Properties["Scale"];
            objForList.Properties["Rotation"] = Properties["Rotation"];
            objForList.Properties["Bounce"] = Properties["Bounce"];
            objectList.Add(objForList); // creates a new object, applies the properties to it, and adds it to the list
        }

        public override void Update(GlobalGameStateClient ggsc)
        {
            gameObjectType = GameObject.Find("FoundLily");

            if (self == null)
            {
                gameObjectType.transform.position += gameObjectType.transform.forward * 999999; // have to do this because for some weird reason the only way to get a PrimitiveType to a gameobject is with CreatePrimitive
                // but when i do that it makes the GO so i have move it way off, cant destroy or then it only can update once
                self = GameObject.Instantiate(gameObjectType);
            }

            self.name = name;
            self.GetComponent<COMMON_Bouncer>()._bounceVelocity = (Vector3)Properties["Bounce"];
            self.transform.position = (Vector3)Properties["Position"];
            self.transform.rotation = (Quaternion)Properties["Rotation"];
            self.transform.localScale = (Vector3)Properties["Scale"]; // set all the object-specific properties here
            MelonLogger.Msg(self.transform.position.x + "|" + self.transform.position.y + "|" + self.transform.position.z);

            MeshFilter = self.ChildByName("Visuals").ChildByName("PB_S05_Drum_L").ChildByName("ENV_S05_Drum_L_MO").GetComponent<MeshFilter>();

            base.Update(ggsc);
        }

        public override string SaveData()
        {
            return
            name + "|" +
            ((Vector3)Properties["Position"]).x + "|" + ((Vector3)Properties["Position"]).y + "|" + ((Vector3)Properties["Position"]).z + "|" +
            ((Quaternion)Properties["Rotation"]).x + "|" + ((Quaternion)Properties["Rotation"]).y + "|" + ((Quaternion)Properties["Rotation"]).z + "|" + ((Quaternion)Properties["Rotation"]).w + "|" +
            ((Vector3)Properties["Scale"]).x + "|" + ((Vector3)Properties["Scale"]).y + "|" + ((Vector3)Properties["Scale"]).z + "|" +
            ((Vector3)Properties["Bounce"]).x + "|" + ((Vector3)Properties["Bounce"]).y + "|" + ((Vector3)Properties["Bounce"]).z;
        }

        public override void ParseData(string data)
        {
            string[] argList = data.Split('|');
            name = argList[0];
            Properties["Position"] = new Vector3(float.Parse(argList[1]), float.Parse(argList[2]), float.Parse(argList[3]));
            Properties["Rotation"] = new Quaternion(float.Parse(argList[4]), float.Parse(argList[5]), float.Parse(argList[6]), float.Parse(argList[7]));
            Properties["Scale"] = new Vector3(float.Parse(argList[8]), float.Parse(argList[9]), float.Parse(argList[10]));
            Properties["Bounce"] = new Vector3(float.Parse(argList[11]), float.Parse(argList[12]), float.Parse(argList[13]));
        }
    }
}
