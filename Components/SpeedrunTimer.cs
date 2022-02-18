using MelonLoader;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FG_Level_Loader
{
    internal class SpeedrunTimer : MonoBehaviour
    {
        public Stopwatch Yeah = new Stopwatch();
        public SpeedrunTimer(IntPtr obj0) : base(obj0)
        {
        }

        public void Start()
        {
            MelonLogger.Msg("in start");
        }

        public void Update()
        {
            try
            {
                string bruj;

                string[] wot = Yeah.Elapsed.TotalSeconds.ToString().Split('.');
                bruj = wot[0] + "'" + wot[1].Substring(0, 2);

                GetComponent<UnityEngine.UI.Text>().text = bruj;
            } catch
            {
            }
        }
    }
}
