using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class InteractorDebugger : MonoBehaviour
{
    void Start()
    {
        Debug.Log($"{gameObject.name} XR Ray Interactor exists at Start");
    }


    void OnDisable()
    {
        Debug.Log($"{gameObject.name} is being DISABLED!");
    }
}