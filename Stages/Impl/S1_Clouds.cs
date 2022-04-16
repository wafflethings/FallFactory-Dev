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
    public class S1_Clouds : Stage
    {
        public S1_Clouds()
        {
            Name = "S1: Clouds";
            Scene = "FallGuy_DodgeFall";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
            GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
        }
    }
}
