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
    public class S3_Skybox_LavenderTiles : Stage
    {
        public S3_Skybox_LavenderTiles()
        {
            Name = "S3: Skybox (Lavender Tiles)";
            Scene = "FallGuy_SkeeFall";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
            GameObject.Destroy(GameObject.Find("----------------ENVIRONMENT"));
        }
    }
}
