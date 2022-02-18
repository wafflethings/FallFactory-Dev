using MelonLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace FG_Level_Loader
{
    internal class RPCHandler : MonoBehaviour
    {
        Discord.Discord discord;
        Discord.ActivityManager ActivityManager;

        public static string Ln1 = "FG Level Editor";
        public static string Ln2 = "Currently loading!";
        public static string BigImg = "largelogotext";
        public static string SmallImg = "";
        public static long Yes = 0;

        public RPCHandler(IntPtr obj0) : base(obj0)
        {
        }

        public void Start()
        {
            MelonLogger.Msg("in start");
            MelonCoroutines.Start(RP());
        }

        System.Collections.IEnumerator RefreshRP()
        {
            while (true)
            {
                var Activity = new Discord.Activity
                {
                    Details = Ln1,
                    State = Ln2,
                    Assets =
                    {
                        LargeImage = BigImg,
                        SmallImage = SmallImg,
                        LargeText = "Fall Factory by Waffle"
                    },
                    Timestamps =
                    {
                        Start = Yes
                    }
                };

                ActivityManager.UpdateActivity(Activity, (res) =>
                {
                    if (res == Discord.Result.Ok)
                    {
                        MelonLogger.Msg("discord set");
                    }
                    else
                    {
                        MelonLogger.Msg("discord fail");
                    }
                });
                yield return new WaitForSeconds(8f);
            }
        }
        System.Collections.IEnumerator RP()
        {
            discord = new Discord.Discord(930948694805729372, (UInt64)Discord.CreateFlags.NoRequireDiscord);
            ActivityManager = discord.GetActivityManager();
            MelonCoroutines.Start(RefreshRP());

            while (true)
            {
                discord.RunCallbacks();
                yield return null;
            }
        }
    }
}
