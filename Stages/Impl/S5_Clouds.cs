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
    public class S5_Clouds : Stage
    {
        public S5_Clouds()
        {
            Name = "S5: Clouds";
            Scene = "FallGuy_DrumTop";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("STATIC(All environment in here will be lightmap)"));
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
        }
    }
}
