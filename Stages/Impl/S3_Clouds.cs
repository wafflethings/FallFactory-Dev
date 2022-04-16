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
    public class S3_Clouds : Stage
    {
        public S3_Clouds()
        {
            Name = "S3: Clouds";
            Scene = "FallGuy_SkeeFall";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
            GameObject.Destroy(GameObject.Find("----------------NAVIGATION"));
        }
    }
}
