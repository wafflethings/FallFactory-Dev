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
    public class S3_Slime : Stage
    {
        public S3_Slime()
        {
            Name = "S3: Slime";
            Scene = "FallGuy_ThinIce";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("STATIC(All environment in here will be lightmap)").ChildByName("Group"));
        }
    }
}
