using UnityEngine;

namespace Descent
{
    /// <summary>Brightens a sprite past its normal colour. Needs the SpriteBoost material.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteGlow : MonoBehaviour
    {
        static readonly int BoostId = Shader.PropertyToID("_Boost");

        MaterialPropertyBlock block;

        public void Set(float boost)
        {
            SpriteRenderer sprite = GetComponent<SpriteRenderer>();
            if (block == null) block = new MaterialPropertyBlock();
            sprite.GetPropertyBlock(block);
            block.SetFloat(BoostId, boost);
            sprite.SetPropertyBlock(block);
        }
    }
}
