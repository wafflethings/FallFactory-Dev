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
    public class S1_Skybox_BlueTiles : Stage
    {
        public S1_Skybox_BlueTiles()
        {
            Name = "S1: Skybox (Blue Tiles)";
            Scene = "FallGuy_Block_Party";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
        }
    }
}
