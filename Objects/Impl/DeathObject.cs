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
    class DeathObject : LevelObject 
    {
        public Color colour;

        GameObject gameObjectType = GameObject.CreatePrimitive(PrimitiveType.Cube); // when creating, what gameobject should it make?
        String name = "Death"; // when instantiating, what should the object be named?
        public override LevelObject Create(Vector3 pos)
        {
            DeathObject dtho = new DeathObject();
            dtho.pos = pos;
            dtho.scale = Loader.selectionCube.transform.localScale;
            dtho.rotation = Loader.selectionCube.transform.rotation;
            try { dtho.colour = new Color(float.Parse(Loader.rCube), float.Parse(Loader.gCube), float.Parse(Loader.bCube)); }
            catch { dtho.colour = new Color(0.2978f, 0.6573f, 0.9151f); }
            dtho.Update(Loader.globalGameStateClient);
            Loader.loList.Add(dtho);
            return dtho;
        }

        public override string Name()
        {
            return name;
        }
        public override void Save(List<LevelObject> objectList)
        {
            base.Save(objectList);

            DeathObject objForList = new DeathObject();
            objForList.pos = pos;
            objForList.scale = scale;
            objForList.rotation = rotation;
            objForList.colour = colour;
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

            self.GetComponent<Renderer>().material = Singleton<GlobalGameStateClient>.Instance.CommonConfig.materials[0];
            self.name = name;
            self.transform.position = pos;
            self.transform.rotation = rotation;
            self.transform.localScale = scale;
            self.GetComponent<Renderer>().material.color = colour;

            self.AddComponent<KillPlayer>();

            base.Update(ggsc);

            if (self.GetComponent<OnClick>().selected)
            {
                self.GetComponent<OnClick>().Deselect();
                self.GetComponent<OnClick>().Select();
            }
        }

        public override string SaveData()
        {
            return
            name + "|" +
            pos.x + "|" + pos.y + "|" + pos.z + "|" +
            rotation.x + "|" + rotation.y + "|" + rotation.z + "|" + rotation.w + "|" +
            scale.x + "|" + scale.y + "|" + scale.z + "|" +
            colour.r + "|" + colour.g +"|" + colour.b;
        }

        public override void ParseData(string data)
        {
            string[] argList = data.Split('|');
            name = argList[0];
            pos = new Vector3(float.Parse(argList[1]), float.Parse(argList[2]), float.Parse(argList[3]));
            rotation = new Quaternion(float.Parse(argList[4]), float.Parse(argList[5]), float.Parse(argList[6]), float.Parse(argList[7]));
            scale = new Vector3(float.Parse(argList[8]), float.Parse(argList[9]), float.Parse(argList[10]));
            colour = new Color(float.Parse(argList[11]), float.Parse(argList[12]), float.Parse(argList[13]));
        }
    }
}
