using System.Collections;
using UnityEngine;

namespace Descent
{
    /// <summary>Blinks faster and faster after the first landing, then breaks.</summary>
    public class GratingPlatform : Platform
    {
        [SerializeField] AudioSource breakSound;
        [SerializeField] int blinks = 25;
        [SerializeField] float firstBlink = 0.25f;
        [SerializeField] float blinkSpeedUp = 0.65f;

        protected override void OnPlayerEnter(PlayerController player, bool firstTime)
        {
            if (firstTime) StartCoroutine(BreakApart());
        }

        IEnumerator BreakApart()
        {
            float delay = firstBlink;
            for (int i = 0; i < blinks; i++)
            {
                SetAlpha(0.3f);
                yield return new WaitForSeconds(delay);
                SetAlpha(1f);
                yield return new WaitForSeconds(delay);
                delay *= blinkSpeedUp;
            }

            breakSound.Play();
            sprite.enabled = false;
            solid.enabled = false;
            Destroy(gameObject, 1f);
        }

        void SetAlpha(float alpha)
        {
            Color color = sprite.color;
            color.a = alpha;
            sprite.color = color;
        }
    }
}
