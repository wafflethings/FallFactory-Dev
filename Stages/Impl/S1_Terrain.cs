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
    public class S1_Terrain : Stage
    {
        public S1_Terrain()
        {
            Name = "S1: Terrain";
            Scene = "FallGuy_DoorDash";
        }

        public override void Clean()
        {
            base.Clean();
            foreach (GameObject go in GameObject.Find("----------------ENVIRONMENT").ChildrenList())
            {
                if (go.name != "PB_FallGuy_BackGround_Terrain")
                {
                    GameObject.Destroy(go);
                }
                else
                {
                    go.ChildByName("ENV_Terrain")
                        .ChildByName("ENV_Terrain_02")
                        .ChildByName("ENV_Terrain").GetComponent<MeshRenderer>().lightmapIndex = -1;
                }
            }

            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
        }
    }
}
