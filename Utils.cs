using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FG_Level_Loader
{
    static class Utils
    {
        public static void ChangeAlpha(this Material mat, float alphaValue)
        {
            Color oldColor = mat.color;
            Color newColor = new Color(oldColor.r, oldColor.g, oldColor.b, alphaValue);
            mat.SetColor("_Color", newColor);
        }
        public static GameObject ChildByName(this GameObject from, string name)
        {
            List<GameObject> children = new List<GameObject>();
            int count = 0;
            while (count < from.transform.childCount)
            {
                children.Add(from.transform.GetChild(count).gameObject);
                count++;
            }

            for (int i = 0; i < children.Count; i++)
            {
                if (children[i].name == name)
                {
                    return children[i];
                }
            }
            return new GameObject();
        }

        [Obsolete("GetFirstChildOfName(go, name) is deprecated, please use go.ChildByName(name) instead.")]
        public static GameObject GetFirstChildOfName(GameObject from, string name)
        {
            List<GameObject> children = new List<GameObject>();
            int count = 0;
            while (count < from.transform.childCount)
            {
                children.Add(from.transform.GetChild(count).gameObject);
                count++;
            }

            for(int i = 0; i < children.Count; i++)
            {
                if(children[i].name == name)
                {
                    return children[i];
                }
            }
            return new GameObject();
        }
        public static Vector3 DivideVector3(Vector3 one, Vector3 two)
        {
            return new Vector3(one.x / two.x, one.y / two.y, one.z / two.z);
        }

        public static Vector3 MultVector3(Vector3 one, Vector3 two)
        {
            return new Vector3(one.x * two.x, one.y * two.y, one.z * two.z);
        }
        public static void ConvertToSize(GameObject goToConvertFrom, GameObject goToConvertTo)
        {
            Vector3 returnVar = new Vector3(0, 0, 0);
            returnVar = DivideVector3(goToConvertFrom.GetComponent<Renderer>().bounds.size, goToConvertTo.GetComponent<Renderer>().bounds.size);
            goToConvertTo.transform.localScale = MultVector3(returnVar, goToConvertTo.transform.localScale);
        }
    }
}
