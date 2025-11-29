using UnityEngine;

public class SocketDetector : MonoBehaviour
{
    [Header("Expected Object")]
    public string correctObjectTag; // Set to "Gear", "Gem", or "Battery"

    private GameObject placedObject = null;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(correctObjectTag))
        {
            placedObject = other.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == placedObject)
        {
            placedObject = null;
        }
    }

    public bool IsCorrectObjectPlaced()
    {
        return placedObject != null;
    }
}
