using UnityEngine;

namespace Descent
{
    /// <summary>Shoots upwards after the first landing.</summary>
    public class SpeedPlatform : Platform
    {
        [SerializeField] AudioSource speedSound;
        [SerializeField] float speedMultiplier = 2.5f;

        protected override void OnPlayerEnter(PlayerController player, bool firstTime)
        {
            if (!firstTime) return;
            speedSound.Play();
            riseSpeed *= speedMultiplier;
        }
    }
}
