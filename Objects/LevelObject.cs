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
    public class LevelObject
    {
        public GameObject self; // the gameobject of it, in scene
        public Vector3 pos;
        public Vector3 scale;
        public Quaternion rotation;
        public bool Draggable = false;
        public virtual String Name()
        {
            return "";
        }
        public virtual void Save(List<LevelObject> objectList)
        {

        }


        public virtual void Update(GlobalGameStateClient ggsc)
        {
                try
                {
                    self.GetComponent<OnClick>().Update();
                }
                catch
                {
                    OnClick oc = self.AddComponent<OnClick>();
                    oc.myLo = this;
                }
        }

        public virtual string SaveData()
        {
            return "";
        }

        public virtual void ParseData(String data)
        {

        }

        public virtual LevelObject Create(Vector3 pos)
        {
            return null;
        }
    }
}
