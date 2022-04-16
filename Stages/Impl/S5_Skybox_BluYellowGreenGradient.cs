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
    public class S5_Skybox_BluYellowGreenGradient : Stage
    {
        public S5_Skybox_BluYellowGreenGradient()
        {
            Name = "S5: Skybox (Gradient)";
            Scene = "FallGuy_DrumTop";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
        }
    }
}
