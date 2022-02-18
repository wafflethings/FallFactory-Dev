using System;
using DG.Tweening;
using FG.Common;
using MelonLoader;
using MPG.Utility;
using UnityEngine;
using UnityEngine.Events;

namespace FGTools_Internal
{
	public class EditorArrowClick : MonoBehaviour
	{
		int muga = 0;
		public bool down = false;
		GameObject sussy;
		Vector3 target;
		bool canDoClick = true;
		Quaternion targetArrow;
		int ChangeBy = Screen.height / 1080 * 160;
		public EditorArrowClick(IntPtr obj0) : base(obj0)
		{
		}

		public void Start()
		{
			targetArrow = transform.parent.transform.rotation;
			sussy = transform.parent.transform.parent.gameObject;
			UnityAction ua;
			ua = (UnityAction)(Action)ClickEvent;
			GetComponent<UnityEngine.UI.Button>().onClick.RemoveAllListeners();
			GetComponent<UnityEngine.UI.Button>().onClick.AddListener(ua);
			target = sussy.transform.position;
		}

		public void ClickEvent()
        {
			Vector3 rot = targetArrow.eulerAngles;
			rot = new Vector3(rot.x + 180, rot.y, rot.z);
			targetArrow = Quaternion.Euler(rot);

			if (down)
			{
				target = target + new Vector3(0, ChangeBy * -1, 0);
			}
			else
			{
				target = target + new Vector3(0, ChangeBy, 0);
			}
			down = !down;
			MelonLogger.Msg("amoug");
		}

		public void Update()
        {
			transform.rotation = Quaternion.Euler(0, 0, 0);
			transform.parent.transform.rotation = Quaternion.Lerp(transform.parent.transform.rotation, targetArrow, Time.deltaTime * 5);
			sussy.transform.position = Vector3.Lerp(sussy.transform.position, target, Time.deltaTime * 5);
			//if(target.y != sussy.transform.position.y)
			//  {
			//	canDoClick = false;
			//  } else
			//  {
			//	canDoClick = true;
			//  }
			//MelonLogger.Msg(targetArrow.eulerAngles.z);
        }
	}
}
