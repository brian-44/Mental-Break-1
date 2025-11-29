using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

namespace NavKeypad
{
    public class RayInteractorListener : MonoBehaviour
    {
        [SerializeField] private XRRayInteractor rayInteractor;
        [SerializeField] private InputActionProperty selectAction; // The select/trigger action
        private KeypadButton lastHitButton;
        private bool wasPressed = false;

        private void Start()
        {
            if (rayInteractor == null)
            {
                rayInteractor = GetComponent<XRRayInteractor>();
            }
        }

        private void Update()
        {
            if (rayInteractor == null) return;

            // Get the ray from the interactor
            var ray = new Ray(rayInteractor.rayOriginTransform.position, rayInteractor.rayOriginTransform.forward);

            // Cast a ray to find buttons
            if (Physics.Raycast(ray, out var hit, 1000f))
            {
                KeypadButton button = hit.collider.GetComponent<KeypadButton>();

                if (button != null)
                {
                    lastHitButton = button;

                    // Check for select input (trigger pull)
                    float selectValue = selectAction.action?.ReadValue<float>() ?? 0f;

                    if (selectValue > 0.5f && !wasPressed)
                    {
                        wasPressed = true;
                        button.PressButton();
                    }
                    else if (selectValue <= 0.5f)
                    {
                        wasPressed = false;
                    }
                }
                else
                {
                    lastHitButton = null;
                    wasPressed = false;
                }
            }
            else
            {
                lastHitButton = null;
                wasPressed = false;
            }
        }
    }
}
