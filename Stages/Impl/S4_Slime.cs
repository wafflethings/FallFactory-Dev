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
    public class S4_Slime : Stage
    {
        public S4_Slime()
        {
            Name = "S4: Slime";
            Scene = "FallGuy_HoverboardSurvival";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
            GameObject.Find("ENV_Terrain_NonStatic_S04").ChildByName("Water").GetComponent<MeshRenderer>().lightmapIndex = -1;
        }
    }
}
