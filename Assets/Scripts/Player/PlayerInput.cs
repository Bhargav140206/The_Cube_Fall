using System;
using UnityEngine;

namespace Descent
{
    /// <summary>
    /// Reads keyboard and touch. All input code is in this file, so moving to
    /// Unity's newer Input System later only means changing this one script
    /// (plus the EventSystem object in each scene).
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        const float DoubleTapTime = 0.3f;
        const float DoubleTapDistanceInches = 0.5f;

        /// <summary>-1 is left, 1 is right, 0 is none.</summary>
        public float Direction { get; private set; }

        public event Action DoubleTapped;

        float lastTapTime = -1f;
        Vector2 lastTapPosition;

        void Update()
        {
            if (Time.timeScale == 0f)
            {
                Direction = 0f;
                lastTapTime = -1f;
                return;
            }

            float keys = Input.GetAxisRaw("Horizontal");
            float touchDirection = 0f;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase == TouchPhase.Began) RegisterTap(touch.position);
                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
                touchDirection = touch.position.x > Screen.width * 0.5f ? 1f : -1f;
            }

            // Mouse double click, for testing on a computer.
            if (Input.touchCount == 0 && Input.GetMouseButtonDown(0)) RegisterTap(Input.mousePosition);

            Direction = Mathf.Abs(keys) > 0.2f ? Mathf.Sign(keys) : touchDirection;
        }

        void RegisterTap(Vector2 position)
        {
            float dpi = Screen.dpi > 0f ? Screen.dpi : 160f;
            bool isDouble = lastTapTime >= 0f
                && Time.unscaledTime - lastTapTime <= DoubleTapTime
                && Vector2.Distance(position, lastTapPosition) <= dpi * DoubleTapDistanceInches;

            if (isDouble)
            {
                lastTapTime = -1f;
                DoubleTapped?.Invoke();
            }
            else
            {
                lastTapTime = Time.unscaledTime;
                lastTapPosition = position;
            }
        }
    }
}
