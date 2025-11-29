using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace NavKeypad
{
    public class SocketPuzzleManager : MonoBehaviour
    {
        [Header("First Puzzle - Objects to Sockets")]
        [SerializeField] private SocketDetector socket1;
        [SerializeField] private SocketDetector socket2;
        [SerializeField] private SocketDetector socket3;

        [SerializeField] private GameObject cardGateBlue;
        [SerializeField] private GameObject cardGateYellow;
        [SerializeField] private GameObject cardGateRed;

        [Header("Keycard Spawn Positions")]
        [SerializeField] private Transform blueCardSpawnPoint;
        [SerializeField] private Transform yellowCardSpawnPoint;
        [SerializeField] private Transform redCardSpawnPoint;

        [Header("Second Puzzle - Keycards to Pad")]
        [SerializeField] private SocketDetector slot1;
        [SerializeField] private SocketDetector slot2;
        [SerializeField] private SocketDetector slot3;

        [SerializeField] private SlidingDoor mainGate;

        private void Start()
        {
            // Ensure keycards are inactive at start
            cardGateBlue.SetActive(false);
            cardGateYellow.SetActive(false);
            cardGateRed.SetActive(false);

            // Disable physics on keycards initially if they have Rigidbodies
            SetupKeycard(cardGateBlue);
            SetupKeycard(cardGateYellow);
            SetupKeycard(cardGateRed);

            // Subscribe to socket events for first puzzle
            socket1.OnCorrectObjectPlaced += OnSocket1Filled;
            socket2.OnCorrectObjectPlaced += OnSocket2Filled;
            socket3.OnCorrectObjectPlaced += OnSocket3Filled;

            // Subscribe to socket events for second puzzle
            slot1.OnCorrectObjectPlaced += CheckAllKeycardsPlaced;
            slot2.OnCorrectObjectPlaced += CheckAllKeycardsPlaced;
            slot3.OnCorrectObjectPlaced += CheckAllKeycardsPlaced;
        }

        private void SetupKeycard(GameObject keycard)
        {
            Rigidbody rb = keycard.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.useGravity = false;
                rb.isKinematic = true;
            }
        }

        private void ActivateKeycard(GameObject keycard, Transform spawnPoint)
        {
            // Position the keycard at spawn point if provided
            if (spawnPoint != null)
            {
                keycard.transform.position = spawnPoint.position;
                keycard.transform.rotation = spawnPoint.rotation;
            }

            keycard.SetActive(true);

            // Enable physics with a delay to ensure proper collision
            StartCoroutine(EnableKeycardPhysics(keycard));
        }

        private IEnumerator EnableKeycardPhysics(GameObject keycard)
        {
            // Wait for physics to initialize
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();

            Rigidbody rb = keycard.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;

                // Give it a tiny upward velocity to ensure it's "awake"
                rb.velocity = Vector3.up * 0.01f;
            }
        }

        private void OnDestroy()
        {
            // Unsubscribe to prevent memory leaks
            if (socket1 != null) socket1.OnCorrectObjectPlaced -= OnSocket1Filled;
            if (socket2 != null) socket2.OnCorrectObjectPlaced -= OnSocket2Filled;
            if (socket3 != null) socket3.OnCorrectObjectPlaced -= OnSocket3Filled;

            if (slot1 != null) slot1.OnCorrectObjectPlaced -= CheckAllKeycardsPlaced;
            if (slot2 != null) slot2.OnCorrectObjectPlaced -= CheckAllKeycardsPlaced;
            if (slot3 != null) slot3.OnCorrectObjectPlaced -= CheckAllKeycardsPlaced;
        }

        // First Puzzle - Activate keycards when correct objects placed
        private void OnSocket1Filled()
        {
            ActivateKeycard(cardGateBlue, blueCardSpawnPoint);
            Debug.Log("Camera placed correctly! Blue keycard activated.");
        }

        private void OnSocket2Filled()
        {
            ActivateKeycard(cardGateYellow, yellowCardSpawnPoint);
            Debug.Log("Book placed correctly! Yellow keycard activated.");
        }

        private void OnSocket3Filled()
        {
            ActivateKeycard(cardGateRed, redCardSpawnPoint);
            Debug.Log("Apple placed correctly! Red keycard activated.");
        }

        // Second Puzzle - Open gate when all keycards placed
        private void CheckAllKeycardsPlaced()
        {
            if (slot1.IsCorrectObjectPlaced &&
                slot2.IsCorrectObjectPlaced &&
                slot3.IsCorrectObjectPlaced)
            {
                mainGate.OpenDoor();
                Debug.Log("All keycards placed! Main gate opening.");
            }
        }
    }
}