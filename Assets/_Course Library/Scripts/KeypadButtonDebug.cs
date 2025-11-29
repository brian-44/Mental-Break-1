using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ButtonDebug : MonoBehaviour
{
    private void Start()
    {
        var interactable = GetComponent<XRSimpleInteractable>();
        if (interactable != null)
        {
            interactable.selectEntered.AddListener((args) => Debug.Log("SELECT ENTERED"));
            interactable.activated.AddListener((args) => Debug.Log("ACTIVATED"));
            interactable.hoverEntered.AddListener((args) => Debug.Log("HOVER ENTERED"));
        }
    }
}
