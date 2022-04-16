using System;
using FG.Common;
using MelonLoader;
using MPG.Utility;
using UnityEngine;

namespace FallFactory
{
	public class KillPlayer : MonoBehaviour
	{
		public KillPlayer(IntPtr obj0) : base(obj0)
		{
		}

		public void OnCollisionEnter(Collision collision)
		{
			GameObject MainGameobject = collision.gameObject;
			
			if (MainGameobject.name.Contains("FallGuy"))
			{
				GameObject FallGuy = GameObject.Find("FallGuy");
				FallGuy.transform.position = GameObject.Find("Spawn").transform.position;
				FallGuy.transform.rotation = GameObject.Find("Spawn").transform.rotation;
				FallGuy.GetComponent<Rigidbody>().velocity = Vector3.zero;
				Loader.mainclass.Verify();
			}

			if (Loader.speedrunMode)
			{
				//Loader.fagus(false);
				Loader.resetKek();
			}
		}

	}
}
