using UnityEngine;

namespace Descent
{
    /// <summary>Makes an AudioSource louder than Unity's normal maximum of 1.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioGain : MonoBehaviour
    {
        [SerializeField] float gain = 1f;

        void OnAudioFilterRead(float[] data, int channels)
        {
            for (int i = 0; i < data.Length; i++)
                data[i] = Mathf.Clamp(data[i] * gain, -1f, 1f);
        }
    }
}
