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
    public class S5_Slime : Stage
    {
        public S5_Slime()
        {
            Name = "S5: Slime";
            Scene = "FallGuy_KingOfTheHill2";
        }

        public override void Clean()
        {
            base.Clean();
            GameObject.Destroy(GameObject.Find("PB_Level_Structure"));
            GameObject.Destroy(GameObject.Find("----------------GAMEPLAY"));
        }
    }
}
