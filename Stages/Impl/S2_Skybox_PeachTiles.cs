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
    public class S2_Skybox_PeachTiles : Stage
    {
        public S2_Skybox_PeachTiles()
        {
            Name = "S2: Skybox (Peach Tiles)";
            Scene = "FallGuy_WallGuys";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
        }
    }
}
