using FGClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FallFactory
{
    public class PropsObject : LevelObject
    {
        String name = "LEVELPROPERTIES"; // when instantiating, what should the object be named?
        public override LevelObject Create(Vector3 pos)
        {
            PropsObject lo = new PropsObject();
            lo.Properties["Name"] = "Unnamed Level";
            lo.Properties["Author"] = "Me";
            lo.Properties["Difficulty"] = 0;
            lo.Properties["StageID"] = 0;
            lo.Update(Loader.globalGameStateClient);
            Loader.loList.Insert(0,lo);
            return lo;
        }

        public override string Name()
        {
            return name;
        }
        public override void Save(List<LevelObject> objectList)
        {
            base.Save(objectList);

            PropsObject objForList = new PropsObject();
            objForList.Properties["Name"] = Properties["Name"];
            objForList.Properties["Author"] = Properties["Author"];
            objForList.Properties["Difficulty"] = Properties["Difficulty"];
            objForList.Properties["StageID"] = Properties["StageID"];
            objectList.Insert(0, objForList); // creates a new object, applies the properties to it, and adds it to the list
        }

        public override void Update(GlobalGameStateClient ggsc)
        {
            if (self == null)
            {
                self = new GameObject();
            }

            self.name = name;

            MeshFilter = self.GetComponent<MeshFilter>();
            base.Update(ggsc);
        }

        public override string SaveData()
        {
            return
            name + "|" +
            Properties["Name"] + "|" +
            Properties["Author"] + "|" +
            Properties["Difficulty"] + "|" +
            Properties["StageID"];
        }

        public override void ParseData(string data)
        {
            string[] argList = data.Split('|');
            name = argList[0];
            Properties["Name"] = argList[1];
            Properties["Author"] = argList[2];
            Properties["Difficulty"] = int.Parse(argList[3]);
            Properties["StageID"] = int.Parse(argList[4]);
        }
    }
}
