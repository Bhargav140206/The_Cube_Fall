using System.Collections.Generic;
using UnityEngine;

namespace Descent
{
    /// <summary>Anything solid that rises up the screen and can carry the player.</summary>
    public abstract class RisingBody : MonoBehaviour
    {
        const float RemoveAboveY = 7.4f;

        static readonly List<RisingBody> active = new List<RisingBody>();

        [HideInInspector] public float riseSpeed;
        [SerializeField] protected SpriteRenderer sprite;

        Vector2 previousPosition;
        float previousAngle;
        Vector3 spriteOffset;

        public SpriteRenderer Sprite => sprite;

        /// <summary>Extra push on whoever stands here. Used by conveyors.</summary>
        public virtual Vector2 SurfaceVelocity => Vector2.zero;

        protected virtual void Awake()
        {
            spriteOffset = sprite.transform.localPosition;
            RememberPose();
        }

        void OnEnable() => active.Add(this);
        void OnDisable() => active.Remove(this);

        public static void StepAll(float dt)
        {
            for (int i = active.Count - 1; i >= 0; i--) active[i].Step(dt);
        }

        void Step(float dt)
        {
            RememberPose();
            transform.position += Vector3.up * (riseSpeed * dt);
            OnStep(dt);
            if (transform.position.y > RemoveAboveY) Destroy(gameObject);
        }

        protected virtual void OnStep(float dt) { }

        protected void RememberPose()
        {
            previousPosition = transform.position;
            previousAngle = transform.eulerAngles.z;
        }

        /// <summary>How far a point on this body moved in the last tick, including rotation.</summary>
        public Vector2 DeltaAt(Vector2 point)
        {
            float turn = Mathf.DeltaAngle(previousAngle, transform.eulerAngles.z);
            Vector2 arm = Quaternion.Euler(0f, 0f, turn) * (point - previousPosition);
            return (Vector2)transform.position + arm - point;
        }

        /// <summary>0 just after a physics tick, 1 just before the next one.</summary>
        public static float TickProgress()
        {
            return Mathf.Clamp01((Time.time - Time.fixedTime) / Time.fixedDeltaTime);
        }

        // Smooths the picture between physics ticks.
        void LateUpdate()
        {
            Vector3 behind = (previousPosition - (Vector2)transform.position) * (1f - TickProgress());
            sprite.transform.position = transform.TransformPoint(spriteOffset) + behind;
        }
    }
}
