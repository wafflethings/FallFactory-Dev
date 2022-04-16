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
    public class S2_Terrain : Stage
    {
        public S2_Terrain()
        {
            Name = "S2: Terrain";
            Scene = "FallGuy_WallGuys";
        }

        public override void Clean()
        {
            base.Clean();
            foreach (GameObject go in GameObject.Find("STATIC(All environment in here will be lightmap)").ChildrenList())
            {
                if(go.name != "PB_FallGuy_BackGround_Terrain_S02")
                {
                    GameObject.Destroy(go);
                } else
                {
                    go.ChildByName("ENV_Terrain")
                        .ChildByName("ENV_Terrain_02")
                        .ChildByName("ENV_Terrain").GetComponent<MeshRenderer>().lightmapIndex = -1;
                }
            }
        }
    }
}
