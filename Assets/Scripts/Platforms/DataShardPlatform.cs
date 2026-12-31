using UnityEngine;

namespace Descent
{
    /// <summary>Tilts towards the side the player stands on.</summary>
    public class DataShardPlatform : Platform
    {
        [SerializeField] float tiltSpeed = 3f;
        [SerializeField] float maxTilt = 50f;
        [Tooltip("Standing closer to the middle than this does not tilt it.")]
        [SerializeField] float deadZone = 0.15f;
        [Tooltip("Distance from the middle that gives full tilt.")]
        [SerializeField] float fullTiltDistance = 0.8f;

        PlayerController rider;
        float angle;

        protected override void OnPlayerEnter(PlayerController player, bool firstTime) => rider = player;
        protected override void OnPlayerExit(PlayerController player) => rider = null;

        protected override void OnStep(float dt)
        {
            float target = 0f;
            if (rider != null)
            {
                float offset = rider.transform.position.x - transform.position.x;
                if (Mathf.Abs(offset) > deadZone)
                    target = -Mathf.Sign(offset) * Mathf.Clamp01(Mathf.Abs(offset) / fullTiltDistance) * maxTilt;
            }
            angle = Mathf.Lerp(angle, target, tiltSpeed * dt);
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }
}
