using System;
using MelonLoader;
using UnityEngine;

namespace FGTools_Internal
{
    internal class Interactor : MonoBehaviour
    {
        private GameObject selectedObject;
        private Camera cam;

        public Interactor(IntPtr ptr) : base(ptr) { }

        private void Start()
        {
            cam = Camera.current; // change if this is null or wrong cam
        }

        private void Update()
        {
            var mousePos = Input.mousePosition;
            mousePos.z = 1f;
            var worldPos = cam.ScreenToWorldPoint(mousePos);
            var camPos = cam.transform.position;
            var didHit = Physics.Raycast(camPos, worldPos - camPos, out RaycastHit hit, 1000f, ~0, QueryTriggerInteraction.Ignore);
            var obj = didHit ? hit.transform.gameObject : null;
            if (!didHit || obj.tag != "Interactable")
            {
                selectedObject = null;
                return;
            }
            selectedObject = obj;

            MelonLogger.Msg("AMOGO!!!!!" + selectedObject.name);

            // Run your update code here (will only execute if selectedObject isnt null)
        }
    }
}