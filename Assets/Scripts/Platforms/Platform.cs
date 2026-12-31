using UnityEngine;

namespace Descent
{
    /// <summary>
    /// A normal platform, and the base for all special ones.
    /// Its trigger collider is the score zone just above the top edge.
    /// </summary>
    public class Platform : RisingBody
    {
        [SerializeField] int points = 1;
        [Tooltip("Off means landing here breaks the clean streak.")]
        [SerializeField] bool keepsStreak = true;
        [SerializeField] protected BoxCollider2D solid;
        [SerializeField] BoxCollider2D zone;

        bool hasScored;

        public void SetWidth(float multiplier)
        {
            Vector3 scale = sprite.transform.localScale;
            sprite.transform.localScale = new Vector3(scale.x * multiplier, scale.y, scale.z);
            solid.size = new Vector2(solid.size.x * multiplier, solid.size.y);
            zone.size = new Vector2(zone.size.x * multiplier, zone.size.y);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerController player) || player.IsDead) return;
            bool firstTime = !hasScored;
            hasScored = true;
            if (firstTime && points > 0) LevelController.Instance.AddPlatformScore(points, keepsStreak);
            OnPlayerEnter(player, firstTime);
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerController player)) OnPlayerExit(player);
        }

        protected virtual void OnPlayerEnter(PlayerController player, bool firstTime) { }
        protected virtual void OnPlayerExit(PlayerController player) { }
    }
}
