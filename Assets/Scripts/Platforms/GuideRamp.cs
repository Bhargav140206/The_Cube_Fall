using UnityEngine;

namespace Descent
{
    /// <summary>A slope placed beside a platform by the Guide Ramp ability.</summary>
    public class GuideRamp : RisingBody
    {
        [Tooltip("Tilts with the picture. Its collider is the solid part.")]
        [SerializeField] Transform solidPart;

        public void Setup(Platform target, float playerX)
        {
            riseSpeed = target.riseSpeed;
            sprite.sprite = target.Sprite.sprite;
            sprite.color = target.Sprite.color;

            float halfWidth = target.Sprite.transform.lossyScale.x;
            Vector2 center = target.transform.position;
            bool isLeft = playerX < center.x;

            Quaternion tilt = Quaternion.Euler(0f, 0f, isLeft ? -45f : 45f);
            sprite.transform.localRotation = tilt;
            solidPart.localRotation = tilt;

            float x = isLeft ? center.x - halfWidth - 0.1f : center.x + halfWidth + 1.05f;
            transform.position = new Vector2(x, center.y + 0.8f);
            RememberPose();
        }
    }
}
