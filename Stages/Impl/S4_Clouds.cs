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
    public class S4_Clouds : Stage
    {
        public S4_Clouds()
        {
            Name = "S4: Clouds";
            Scene = "FallGuy_Gauntlet_06";
        }

        public override void Clean()
        {
            GameObject.Destroy(GameObject.Find("----------------NAVIGATION"));
            
            base.Clean();
            foreach (GameObject go in GameObject.Find("----------------GAMEPLAY").ChildrenList())
            {
                if (go.name != "PB_FallGuy_BackGround_Respawn_S04")
                {
                    GameObject.Destroy(go);
                }
            }
        }
    }
}
