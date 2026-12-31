using UnityEngine;

namespace Descent
{
    /// <summary>Launches the player high up.</summary>
    public class BouncePlatform : Platform
    {
        [SerializeField] AudioSource bounceSound;
        [SerializeField] float bouncePower = 10f;

        protected override void OnPlayerEnter(PlayerController player, bool firstTime)
        {
            bounceSound.Play();
            player.SuperBounce(bouncePower);
        }
    }
}
