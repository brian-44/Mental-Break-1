using UnityEngine;

public class DoorPuzzle : MonoBehaviour
{
    [Header("Socket References")]
    public SocketDetector gearSocket;
    public SocketDetector gemSocket;
    public SocketDetector batterySocket;

    [Header("Door Reference")]
    public GameObject door;

    [Header("Settings")]
    public float fadeDuration = 1f;

    private bool puzzleSolved = false;

    void Update()
    {
        if (!puzzleSolved && CheckPuzzleComplete())
        {
            puzzleSolved = true;
            DisappearDoor();
        }
    }

    bool CheckPuzzleComplete()
    {
        return gearSocket.IsCorrectObjectPlaced() &&
               gemSocket.IsCorrectObjectPlaced() &&
               batterySocket.IsCorrectObjectPlaced();
    }

    void DisappearDoor()
    {
        if (door != null)
        {
            StartCoroutine(FadeDoor());
        }
    }

    System.Collections.IEnumerator FadeDoor()
    {
        Renderer doorRenderer = door.GetComponent<Renderer>();
        Collider doorCollider = door.GetComponent<Collider>();

        if (doorCollider != null)
        {
            doorCollider.enabled = false;
        }

        if (doorRenderer != null && doorRenderer.material.HasProperty("_Color"))
        {
            Color originalColor = doorRenderer.material.color;
            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
                doorRenderer.material.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
                yield return null;
            }
        }

        door.SetActive(false);
    }
}