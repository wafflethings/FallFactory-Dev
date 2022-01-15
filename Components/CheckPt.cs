using System;
using FG.Common;
using MelonLoader;
using MPG.Utility;
using UnityEngine;

namespace FGTools_Internal
{
	public class CheckPt : MonoBehaviour
	{
		public CheckPt(IntPtr obj0) : base(obj0)
		{
		}

		public void Start()
        {
			GetComponent<BoxCollider>().isTrigger = true;
        }

		public void OnTriggerEnter(Collider collider)
		{
			if (collider.gameObject.name.Contains("FallGuy") && !Loader.speedrunMode)
			{
				GameObject.Find("Spawn").transform.position = transform.position;
			}
		}
	}
}
