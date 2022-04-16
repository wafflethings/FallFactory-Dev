using MelonLoader;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FallFactory
{
    static class Utils
    {
        public static Texture2D TexByName(string amog)
        {
            AssetBundle assetBundle = Resources.FindObjectsOfTypeAll<AssetBundle>()[0];
            return assetBundle.LoadAsset(amog).Cast<Texture2D>();
        }
        public static void ChangeAlpha(this Material mat, float alphaValue)
        {
            Color oldColor = mat.color;
            Color newColor = new Color(oldColor.r, oldColor.g, oldColor.b, alphaValue);
            mat.SetColor("_Color", newColor);
        }


        public static void Resize(this GameObject from, float amount, Vector3 direction)
        {
            from.transform.position += direction * amount / 2; // Move the object in the direction of scaling, so that the corner on ther side stays in place
            from.transform.localScale += direction * amount; // Scale object in the specified direction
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

        public static List<GameObject> ChildrenList(this GameObject from)
        {
            List<GameObject> children = new List<GameObject>();
            int count = 0;
            while (count < from.transform.childCount)
            {
                children.Add(from.transform.GetChild(count).gameObject);
                count++;
            }

            return children;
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

        public static void ConvertToSize(GameObject daGo, MeshFilter From, MeshFilter To)
        {
            Bounds from = From.mesh.bounds;
            Bounds to = To.mesh.bounds;

            if(from.size == to.size)
            {
                To.transform.localScale = daGo.transform.localScale;
                return;
            }

            float xMult = from.size.x / to.size.x / From.gameObject.transform.localScale.x;
            float yMult = from.size.y / to.size.y / From.gameObject.transform.localScale.y;
            float zMult = from.size.z / to.size.z / From.gameObject.transform.localScale.z;

            float localScaleX = To.gameObject.transform.localScale.x * xMult;
            float localScaleY = To.gameObject.transform.localScale.y * yMult;
            float localScaleZ = To.gameObject.transform.localScale.z * zMult;

            To.transform.localScale = new Vector3(
                (localScaleX / To.gameObject.transform.localScale.x) * daGo.transform.localScale.x, 
                (localScaleY / To.gameObject.transform.localScale.y) * daGo.transform.localScale.y, 
                (localScaleZ / To.gameObject.transform.localScale.z) * daGo.transform.localScale.z
            );
        }
    }
}
