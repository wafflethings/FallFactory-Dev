using FGClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FallFactory
{
    public class LevelObject
    {
        public Dictionary<string, object> Properties = new Dictionary<string, object>();
        public GameObject self; // the gameobject of it, in scene
        public MeshFilter MeshFilter;

        public LevelObject()
        {
            Properties.Add("Position", new Vector3());
            Properties.Add("Scale", new Vector3());
            Properties.Add("Quaternion", new Quaternion());
        }

        public virtual LevelObject Create(Vector3 pos)
        {
            return null;
        }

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

      //      self.transform.position += new Vector3(0, 100, 0);
     //       GameObject amongUs = GameObject.CreatePrimitive(PrimitiveType.Cube);
   ///         amongUs.transform.parent = MeshFilter.gameObject.transform;
   // //        amongUs.name = "ColBox";
    //        amongUs.transform.localPosition = Vector3.zero;
      //      Utils.ConvertToSize(self, MeshFilter, amongUs.GetComponent<MeshFilter>());
        }

        public virtual string SaveData()
        {
            return "";
        }

        public virtual void ParseData(String data)
        {

        }

        public void Delete(List<LevelObject> list)
        {
            GameObject.Destroy(self);
            list.Remove(this);
        }
    }
}
