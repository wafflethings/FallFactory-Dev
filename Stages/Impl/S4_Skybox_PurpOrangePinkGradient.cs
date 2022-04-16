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
    public class S4_Skybox_PurpOrangePinkGradient : Stage
    {
        public S4_Skybox_PurpOrangePinkGradient()
        {
            Name = "S4: Skybox (Gradient)";
            Scene = "FallGuy_Gauntlet_06";
        }

        public override void Clean()
        {
            GameObject.Destroy(GameObject.Find("----------------NAVIGATION"));
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
            base.Clean();
        }
    }
}
