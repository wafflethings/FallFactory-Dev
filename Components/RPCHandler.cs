using DiscordRPC;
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
        private DiscordRpcClient client;
        private RichPresence presence;
        private Timestamps timestamps;
        private Assets assets;
        public RPCHandler(IntPtr obj0) : base(obj0)
        {
        }

        public void Start()
        {
            MelonLogger.Msg("in start");
            MelonCoroutines.Start(RP());
        }

        System.Collections.IEnumerator RP()
        {
            client = new DiscordRpcClient(
            "930948694805729372"
            );
            client.Initialize();
            timestamps = new Timestamps();
            timestamps.Start = DateTime.Today;
            timestamps.End = DateTime.Now;

            while (true)
            {
                MelonLogger.Msg("in rpc loop");
                yield return new WaitForSeconds(5f);
                presence = new RichPresence();
                presence.Details = "yeah";
                presence.State = "test thnig";

                assets = new Assets();
                assets.LargeImageKey = "largetextlogo";
                assets.LargeImageText = "Fall Factory";
                presence.Timestamps = timestamps;
                presence.Assets = assets;


                client.SetPresence(presence);
            }
        }
    }
}
