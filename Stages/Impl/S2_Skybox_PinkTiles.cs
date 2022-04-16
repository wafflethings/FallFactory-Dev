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
    public class S2_Skybox_PinkTiles : Stage
    {
        public S2_Skybox_PinkTiles()
        {
            Name = "S2: Skybox (Pink Tiles)";
            Scene = "FallGuy_Gauntlet_04";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
            GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
        }
    }
}
