using System.Collections;
using UnityEngine;

namespace NavKeypad
{
    public class SlidingDoor : MonoBehaviour
    {
        [SerializeField] private Animator anim;
        [SerializeField] private float slideSpeed = 2f;
        [SerializeField] private float slideDistance = 2f;

        public bool IsOpen => isOpen;
        private bool isOpen = false;
        private Vector3 closedPosition;
        private Vector3 openPosition;

        private void Start()
        {
            closedPosition = transform.position;
            openPosition = closedPosition + Vector3.up * slideDistance;
        }

        public void ToggleDoor()
        {
            isOpen = !isOpen;
            anim.SetBool("isOpen", isOpen);
            StartCoroutine(SlideDoor(isOpen));
        }

        public void OpenDoor()
        {
            if (!isOpen)
            {
                isOpen = true;
                anim.SetBool("isOpen", isOpen);
                StartCoroutine(SlideDoor(true));
            }
        }

        public void CloseDoor()
        {
            if (isOpen)
            {
                isOpen = false;
                anim.SetBool("isOpen", isOpen);
                StartCoroutine(SlideDoor(false));
            }
        }

        private IEnumerator SlideDoor(bool open)
        {
            Vector3 targetPos = open ? openPosition : closedPosition;
            while (Vector3.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * slideSpeed);
                yield return null;
            }
            transform.position = targetPos;
        }
    }
}