using UnityEngine;
using System;

namespace NavKeypad
{
    public class SocketDetector : MonoBehaviour
    {
        [SerializeField] private string correctObjectName;
        [SerializeField] private bool lockAfterPlacement = true; // Prevents retriggering

        public event Action OnCorrectObjectPlaced;
        public bool IsCorrectObjectPlaced { get; private set; } = false;

        private bool hasTriggered = false;

        private void OnTriggerEnter(Collider other)
        {
            // Check if the correct object has been placed in this socket
            if (other.gameObject.name == correctObjectName && !hasTriggered)
            {
                IsCorrectObjectPlaced = true;
                hasTriggered = true;
                OnCorrectObjectPlaced?.Invoke();
                Debug.Log($"{correctObjectName} placed in {gameObject.name}");
            }
        }

        private void OnTriggerExit(Collider other)
        {
            // Only allow removal if not locked
            if (other.gameObject.name == correctObjectName && !lockAfterPlacement)
            {
                IsCorrectObjectPlaced = false;
                hasTriggered = false;
                Debug.Log($"{correctObjectName} removed from {gameObject.name}");
            }
        }
    }
}