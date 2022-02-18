using FG.Common;
using FGClient;
using FGTools_Internal;
using Levels.Obstacles;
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
    class ConveyorObject : LevelObject
    {
        public float speed;

        GameObject gameObjectType; // when creating, what gameobject should it make?
        string name = "Conveyor";
        public override string Name()
        {
            return name;
        }
        public override LevelObject Create(Vector3 pos)
        {
            ConveyorObject coo = new ConveyorObject();
            coo.pos = pos;
            coo.pos = new Vector3(coo.pos.x, coo.pos.y + 1, coo.pos.z);
            coo.scale = new Vector3(1, 1, 1);
            coo.rotation = Loader.selectionCube.transform.rotation;
            coo.speed = 1f;
            coo.Update(Loader.globalGameStateClient);
            Loader.loList.Add(coo);
            Utils.ConvertToSize(self, Loader.selectionCube);
            return coo;
        }

        public override void Save(List<LevelObject> objectList)
        {
            base.Save(objectList);

            ConveyorObject objForList = new ConveyorObject();
            objForList.pos = pos;
            objForList.scale = scale;
            objForList.rotation = rotation;
            objForList.speed = speed;
            objectList.Add(objForList); // creates a new object, applies the properties to it, and adds it to the list
        }

        public override void Update(GlobalGameStateClient ggsc)
        {
            gameObjectType = Loader.GetObject(ggsc.CommonConfig, "PB_Conveyor_S01");

            if (self == null)
            {
                gameObjectType.transform.position += gameObjectType.transform.forward * 999999; // have to do this because for some weird reason the only way to get a PrimitiveType to a gameobject is with CreatePrimitive
                // but when i do that it makes the GO so i have move it way off, cant destroy or then it only can update once
                self = GameObject.Instantiate(gameObjectType);
            }

            MelonLogger.Msg(self.name);
            self.name = name;
            self.transform.position = pos;
            self.transform.rotation = rotation;
            self.ChildByName("Conveyor_Code_Physics").GetComponent<COMMON_ConveyorBelt>()._speed = speed;
            self.transform.localScale = scale; // set all the object-specific properties here

            base.Update(ggsc);

            if (self.GetComponent<OnClick>().selected)
                self.GetComponent<Renderer>().material.color = self.GetComponent<OnClick>().selectColour;
        }

        public override string SaveData()
        {
            return
            name + "|" +
            pos.x + "|" + pos.y + "|" + pos.z + "|" +
            rotation.x + "|" + rotation.y + "|" + rotation.z + "|" + rotation.w + "|" +
            scale.x + "|" + scale.y + "|" + scale.z + "|" +
            speed;
        }

        public override void ParseData(string data)
        {
            string[] argList = data.Split('|');
            name = argList[0];
            pos = new Vector3(float.Parse(argList[1]), float.Parse(argList[2]), float.Parse(argList[3]));
            rotation = new Quaternion(float.Parse(argList[4]), float.Parse(argList[5]), float.Parse(argList[6]), float.Parse(argList[7]));
            scale = new Vector3(float.Parse(argList[8]), float.Parse(argList[9]), float.Parse(argList[10]));
            speed = float.Parse(argList[11]);
        }
    }
}
