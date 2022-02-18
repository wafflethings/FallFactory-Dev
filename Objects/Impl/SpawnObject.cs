using FGClient;
using FGTools_Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FG_Level_Loader
{
    class SpawnObject : LevelObject 
    {
        GameObject gameObjectType = GameObject.CreatePrimitive(PrimitiveType.Cube); // when creating, what gameobject should it make?
        String name = "Spawn"; // when instantiating, what should the object be named?
        public override LevelObject Create(Vector3 pos)
        {
            SpawnObject so = new SpawnObject();
            so.pos = pos;
            so.scale = new Vector3(1, 1, 1);
            so.rotation = Loader.selectionCube.transform.rotation;
            so.Update(Loader.globalGameStateClient);
            Loader.loList.Add(so);
            return so;
        }

        public override string Name()
        {
            return name;
        }
        public override void Save(List<LevelObject> objectList)
        {
            base.Save(objectList);

            SpawnObject objForList = new SpawnObject();
            objForList.pos = pos;
            objForList.scale = scale;
            objForList.rotation = rotation;
            objectList.Add(objForList); // creates a new object, applies the properties to it, and adds it to the list
        }

        public override void Update(GlobalGameStateClient ggsc)
        {
            if (self == null)
            {
                gameObjectType.transform.position += gameObjectType.transform.forward * 999999; // have to do this because for some weird reason the only way to get a PrimitiveType to a gameobject is with CreatePrimitive
                // but when i do that it makes the GO so i have move it way off, cant destroy or then it only can update once
                self = GameObject.Instantiate(gameObjectType);
            }

            self.name = name;
            self.transform.position = pos;
            self.transform.rotation = rotation;
           // self.transform.localScale = new Vector3(0, 0, 0); // set all the object-specific properties here

            GameObject.Destroy(self.GetComponent<BoxCollider>());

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
            scale.x + "|" + scale.y + "|" + scale.z;
        }

        public override void ParseData(string data)
        {
            string[] argList = data.Split('|');
            name = argList[0];
            pos = new Vector3(float.Parse(argList[1]), float.Parse(argList[2]), float.Parse(argList[3]));
            rotation = new Quaternion(float.Parse(argList[4]), float.Parse(argList[5]), float.Parse(argList[6]), float.Parse(argList[7]));
            scale = new Vector3(float.Parse(argList[8]), float.Parse(argList[9]), float.Parse(argList[10]));
        }
    }
}
