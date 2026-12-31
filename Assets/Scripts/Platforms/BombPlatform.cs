using System.Collections;
using UnityEngine;

namespace Descent
{
    /// <summary>Landing lights a short fuse. Get off in time for bonus points.</summary>
    public class BombPlatform : Platform
    {
        [SerializeField] SpriteGlow glow;
        [SerializeField] AudioSource fuseSound;
        [SerializeField] AudioSource blastSound;
        [SerializeField] int blinks = 3;
        [SerializeField] float blinkTime = 0.1f;
        [SerializeField] int escapeBonus = 2;

        PlayerController playerOnBomb;

        protected override void OnPlayerEnter(PlayerController player, bool firstTime)
        {
            playerOnBomb = player;
            if (firstTime) StartCoroutine(Fuse());
        }

        protected override void OnPlayerExit(PlayerController player)
        {
            playerOnBomb = null;
        }

        IEnumerator Fuse()
        {
            fuseSound.Play();
            for (int i = 0; i < blinks; i++)
            {
                sprite.color = Color.red;
                yield return new WaitForSeconds(blinkTime);
                sprite.color = new Color(1f, 0.5f, 0f);
                yield return new WaitForSeconds(blinkTime);
            }

            fuseSound.Stop();
            blastSound.Play();
            sprite.color = Color.white;
            glow.Set(5f);
            yield return new WaitForSeconds(0.1f);

            if (playerOnBomb != null) playerOnBomb.Die(DeathCause.Bomb);
            else LevelController.Instance.AddBonusScore(escapeBonus);

            // Hide it now, but let the blast sound finish.
            sprite.enabled = false;
            solid.enabled = false;
            Destroy(gameObject, blastSound.clip.length);
        }
    }
}
