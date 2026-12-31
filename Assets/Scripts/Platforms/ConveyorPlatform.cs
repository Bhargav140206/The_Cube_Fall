using UnityEngine;

namespace Descent
{
    /// <summary>Pushes the player left or right. The side is random.</summary>
    public class ConveyorPlatform : Platform
    {
        [SerializeField] float conveyorSpeed = 2.5f;

        float direction = 1f;

        public override Vector2 SurfaceVelocity => new Vector2(direction * conveyorSpeed, 0f);

        protected override void Awake()
        {
            base.Awake();
            direction = Random.value > 0.5f ? 1f : -1f;
            // The arrow in the picture points right.
            sprite.flipX = direction < 0f;
        }
    }
}
