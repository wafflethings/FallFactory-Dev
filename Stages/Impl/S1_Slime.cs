using Fall_Factory.Stages;
using FallFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Fall_Factory.Stages
{
    public class S1_Slime : Stage
    {
        public S1_Slime()
        {
            Name = "S1: Slime";
            Scene = "FallGuy_Block_Party";
        }

        public override void Clean()
        {
            base.Clean();
            foreach (GameObject go in GameObject.Find("STATIC(All environment in here will be lightmap)").ChildrenList())
            {
                if (go.name != "PB_FallGuy_BackGround")
                {
                    GameObject.Destroy(go);
                }
                else
                {
                    go.ChildByName("ENV_Terrain")
                        .ChildByName("ENV_Terrain")
                        .ChildByName("ENV_Terrain_NonStatic")
                        .ChildByName("Water").
                        GetComponent<MeshRenderer>().lightmapIndex = -1;
                }
            }
        }
    }
}
