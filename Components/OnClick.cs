using System;
using FG_Level_Loader;
using UnityEngine;

namespace FGTools_Internal
{
	public class OnClick : MonoBehaviour
	{
		private Color startColour;
		public bool isIn = false;
		public bool selected = false;
		public LevelObject myLo;
		public Color selectColour = Color.yellow;
		public OnClick(IntPtr obj0) : base(obj0)
		{
		}

		public void OnMouseDown()
		{
			if (!selected)
			{
				Select();
			} else
            {
				Deselect();
            }
		}

		public void OnMouseExit()
		{
			isIn = false;
		}

		public void OnMouseOver()
		{
			isIn = true;
		}

		public void Update()
        {
			if (!isIn && Input.GetMouseButtonDown(0) && !Input.GetKey(KeyCode.LeftShift))
			{
				Deselect();
			}
			if(selected && Input.GetKeyDown(KeyCode.Delete) && !Loader.isInGame) 
			{
				Delete();
			}
			if(Loader.isInGame)
            {
				Deselect();
            }
		}

		public void Select()
        {
			if (!selected)
			{
				selected = true;
				startColour = GetComponent<Renderer>().material.color;
				GetComponent<Renderer>().material.color = selectColour;
			}
		}

		public void Deselect()
        {
			if (selected)
			{
				selected = false;
				GetComponent<Renderer>().material.color = startColour;
			}
		}

		public void Delete()
        {
			Loader.loList.Remove(myLo);
			Destroy(gameObject);
		}

		public void Start()
        {
			
		}
	}
}
