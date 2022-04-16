using Levels.Obstacles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Fall_Factory.Components
{
    public class StupidFuckingGravFix : MonoBehaviour
    {
        public float str = 0.33f;
        public StupidFuckingGravFix(IntPtr obj0) : base(obj0)
        {
        }

        public void Start()
        {
            if(GetComponent<BoxCollider>().enabled == false || GetComponent<Collider>().enabled == false)
            {
                GetComponent<BoxCollider>().enabled = true;
                GetComponent<Collider>().enabled = true;
            }

            GetComponent<COMMON_GravityModifierVolume>()._currentGravityModifier = str;
            if (str > 1)
            {
                GetComponent<COMMON_GravityModifierVolume>().ToggleState();
            }
        }
    }
}
