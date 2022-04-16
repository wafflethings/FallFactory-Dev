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
    public class S4_Skybox_PurpleTiles : Stage
    {
        public S4_Skybox_PurpleTiles()
        {
            Name = "S4: Skybox (Purple Tiles)";
            Scene = "FallGuy_HoverboardSurvival";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
            GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
        }
    }
}
