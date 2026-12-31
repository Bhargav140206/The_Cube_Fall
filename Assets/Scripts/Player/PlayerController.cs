using System.Collections;
using UnityEngine;

namespace Descent
{
    public enum DeathCause { Void, Spike, Bomb }

    /// <summary>
    /// The falling cube (was player.gd). It does its own movement, in the same way as Godot's
    /// CharacterBody2D, so that landing, bouncing and riding platforms feel the same.
    /// LevelController calls Step() once per physics tick.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D), typeof(PlayerInput))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement (units per second)")]
        [SerializeField] float speed = 4f;
        [SerializeField] float gravity = 15f;
        [SerializeField] float fallGravityMultiplier = 2f;

        [Header("Landing bounce")]
        [SerializeField] float bounceDamping = 0.25f;
        [SerializeField] float minBounce = 1.5f;
        [SerializeField] float maxBounce = 3.5f;
        [SerializeField] float bounceKickX = 4.5f;
        [SerializeField] float bounceStunTime = 0.2f;

        [Header("Score")]
        [Tooltip("Going above this height gives near-miss points.")]
        [SerializeField] float nearMissY = 4.9f;

        [Header("Parts")]
        [SerializeField] SpriteRenderer sprite;
        [SerializeField] SpriteGlow glow;
        [SerializeField] AudioSource landSound;
        [SerializeField] AudioSource voidDeathSound;
        [SerializeField] AudioSource spikeDeathSound;
        [SerializeField] AudioSource abilitySound;

        const float Skin = 0.01f;
        const float SnapDistance = 0.06f;
        const int MaxSlides = 4;
        // 45 degrees plus a little, the same limit Godot uses for "this is a floor".
        static readonly float FloorNormalY = Mathf.Cos(45f * Mathf.Deg2Rad + 0.01f);

        readonly RaycastHit2D[] hits = new RaycastHit2D[16];
        readonly Collider2D[] overlaps = new Collider2D[16];

        BoxCollider2D box;
        ContactFilter2D solidOnly;
        Vector2 velocity;
        Vector2 previousPosition;
        Vector3 spriteOffset;
        RisingBody floor;
        bool onFloor;
        bool onWall;
        float bounceStun;
        bool isSettling;
        bool isSuperBouncing;
        bool nearMissAwarded;
        bool deadStopActive;

        public PlayerInput Input { get; private set; }
        public bool IsDead { get; private set; }
        public bool OnFloor => onFloor;
        public Vector2 Velocity => velocity;
        public float Top => transform.position.y + box.size.y * 0.5f;
        public float Bottom => transform.position.y - box.size.y * 0.5f;

        void Awake()
        {
            box = GetComponent<BoxCollider2D>();
            Input = GetComponent<PlayerInput>();
            solidOnly = new ContactFilter2D { useTriggers = false };
            previousPosition = transform.position;
            spriteOffset = sprite.transform.localPosition;
        }

        // Physics runs at 60 ticks per second. This smooths the picture between ticks.
        void LateUpdate()
        {
            Vector3 behind = (previousPosition - (Vector2)transform.position) * (1f - RisingBody.TickProgress());
            sprite.transform.localPosition = spriteOffset + behind;
        }

        public void Step(float dt)
        {
            previousPosition = transform.position;
            if (IsDead) return;

            bool wasInAir = !onFloor;
            float fallSpeed = -velocity.y;

            if (!onFloor)
                velocity.y -= gravity * (velocity.y < 0f ? fallGravityMultiplier : 1f) * dt;

            if (bounceStun > 0f) bounceStun -= dt;
            if (bounceStun <= 0f)
            {
                velocity.x = Input.Direction != 0f
                    ? Input.Direction * speed
                    : Mathf.MoveTowards(velocity.x, 0f, speed * 10f * dt);
            }

            if (transform.position.y > nearMissY && !nearMissAwarded)
            {
                nearMissAwarded = true;
                LevelController.Instance.AddBonusScore(isSuperBouncing ? 2 : 1);
            }

            Move(dt);

            if (wasInAir && onFloor) Land(fallSpeed);
        }

        void Land(float fallSpeed)
        {
            // The small second landing after a bounce makes no sound.
            if (!isSettling) landSound.Play();
            isSuperBouncing = false;
            nearMissAwarded = false;

            if (deadStopActive)
            {
                deadStopActive = false;
                glow.Set(1f);
                velocity.y = 0f;
                bounceStun = 0f;
                isSettling = false;
                return;
            }

            float bounce = fallSpeed * bounceDamping;
            if (bounce > minBounce)
            {
                velocity.y = Mathf.Min(bounce, maxBounce);
                float kick = velocity.x != 0f ? Mathf.Sign(velocity.x) : (Random.value > 0.5f ? 1f : -1f);
                velocity.x = kick * bounceKickX;
                bounceStun = bounceStunTime;
                isSettling = true;
            }
            else
            {
                isSettling = false;
            }
        }

        // --- Movement ---

        void Move(float dt)
        {
            Vector2 position = transform.position;
            RisingBody carrier = onFloor ? floor : null;
            bool wasOnFloor = onFloor;
            bool movingUp = velocity.y > 0f;
            Vector2 carryVelocity = Vector2.zero;
            onFloor = false;
            onWall = false;
            floor = null;

            // 1. Ride the platform we are standing on.
            if (carrier != null)
            {
                Vector2 feet = position + Vector2.down * (box.size.y * 0.5f);
                Vector2 carry = carrier.DeltaAt(feet) + carrier.SurfaceVelocity * dt;
                carryVelocity = carry / dt;
                position += carry;
            }

            // 2. Platforms may have moved into us. Get pushed out.
            PushOut(ref position);

            // 3. Move, and slide along anything we hit.
            Vector2 motion = velocity * dt;
            for (int i = 0; i < MaxSlides; i++)
            {
                float length = motion.magnitude;
                if (length < 1e-6f) break;
                Vector2 direction = motion / length;

                if (!Cast(position, direction, length, out RaycastHit2D hit))
                {
                    position += motion;
                    break;
                }

                float travel = Mathf.Clamp(hit.distance - Skin, 0f, length);
                position += direction * travel;
                Touch(hit.normal, hit.collider);

                // Falling straight down onto a slope: stay put, do not slide.
                if (onFloor && Mathf.Abs(velocity.x) < 1e-4f) break;

                if (movingUp && hit.normal.y < -FloorNormalY)
                    velocity = Slide(velocity, hit.normal);

                motion = Slide(motion - direction * travel, hit.normal);
                if (Vector2.Dot(motion, velocity) <= 0f) break;
            }

            // 4. Stick to the floor when walking down small slopes.
            if (!onFloor && wasOnFloor && !movingUp
                && Cast(position, Vector2.down, SnapDistance, out RaycastHit2D ground)
                && ground.normal.y >= FloorNormalY)
            {
                position += Vector2.down * Mathf.Max(0f, ground.distance - Skin);
                Touch(ground.normal, ground.collider);
            }

            if (onFloor && !movingUp) velocity.y = 0f;

            // 5. When we leave a platform we keep its speed.
            if (!onFloor && !onWall) velocity += carryVelocity;

            transform.position = position;
            Physics2D.SyncTransforms();
        }

        void PushOut(ref Vector2 position)
        {
            for (int pass = 0; pass < 3; pass++)
            {
                transform.position = position;
                Physics2D.SyncTransforms();

                bool moved = false;
                int count = Physics2D.OverlapBox(position, box.size, 0f, solidOnly, overlaps);
                for (int i = 0; i < count; i++)
                {
                    if (overlaps[i] == box) continue;
                    ColliderDistance2D gap = box.Distance(overlaps[i]);
                    if (!gap.isValid || gap.distance >= -0.001f) continue;

                    Vector2 push = gap.normal * gap.distance;
                    position += push;
                    moved = true;

                    RisingBody body = overlaps[i].GetComponentInParent<RisingBody>();
                    if (body != null && velocity.y <= body.riseSpeed) Touch(push.normalized, overlaps[i]);
                    break;
                }
                if (!moved) return;
            }
        }

        bool Cast(Vector2 position, Vector2 direction, float distance, out RaycastHit2D best)
        {
            best = default;
            bool found = false;
            Vector2 size = box.size - Vector2.one * (Skin * 2f);
            int count = Physics2D.BoxCast(position, size, 0f, direction, solidOnly, hits, distance + Skin);
            for (int i = 0; i < count; i++)
            {
                if (hits[i].collider == box) continue;
                if (Vector2.Dot(direction, hits[i].normal) > -1e-3f) continue;
                if (found && hits[i].distance >= best.distance) continue;
                best = hits[i];
                found = true;
            }
            return found;
        }

        void Touch(Vector2 normal, Collider2D other)
        {
            if (normal.y >= FloorNormalY)
            {
                onFloor = true;
                floor = other.GetComponentInParent<RisingBody>();
            }
            else if (normal.y > -FloorNormalY)
            {
                onWall = true;
            }
        }

        static Vector2 Slide(Vector2 vector, Vector2 normal)
        {
            return vector - normal * Vector2.Dot(vector, normal);
        }

        // --- Called by platforms and abilities ---

        public void SuperBounce(float power)
        {
            velocity.y = power;
            bounceStun = 0f;
            isSuperBouncing = true;
            nearMissAwarded = false;
            isSettling = false;
        }

        public void ActivateDeadStop()
        {
            deadStopActive = true;
            glow.Set(2f);
        }

        public void PlayAbilitySound()
        {
            abilitySound.Play();
        }

        public void Die(DeathCause cause)
        {
            if (IsDead) return;
            IsDead = true;

            // A bomb plays its own blast sound.
            if (cause == DeathCause.Spike) spikeDeathSound.Play();
            else if (cause == DeathCause.Void) voidDeathSound.Play();

            sprite.enabled = false;
            StartCoroutine(FinishRun());
        }

        IEnumerator FinishRun()
        {
            yield return new WaitForSeconds(0.5f);
            LevelController.Instance.FinishRun();
        }
    }
}
