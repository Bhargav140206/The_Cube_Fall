using UnityEngine;

namespace Descent
{
    /// <summary>
    /// Shows at least 7.2 x 12.8 units on any phone shape, lined up with the top of the screen.
    /// Also stretches the background to fill the view.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public class CameraFit : MonoBehaviour
    {
        const float Width = 7.2f;
        const float Height = 12.8f;

        [SerializeField] SpriteRenderer background;
        [Tooltip("Extra background size past the screen edges, in units.")]
        [SerializeField] Vector2 backgroundMargin = new Vector2(3.04f, 2.56f);

        Camera cam;

        void LateUpdate()
        {
            if (cam == null) cam = GetComponent<Camera>();

            float viewHeight = Mathf.Max(Height, Width / cam.aspect);
            float centerY = Height * 0.5f - viewHeight * 0.5f;
            cam.orthographicSize = viewHeight * 0.5f;
            transform.position = new Vector3(0f, centerY, -10f);

            if (background == null || background.sprite == null) return;
            Vector2 sprite = background.sprite.bounds.size;
            Vector2 target = new Vector2(viewHeight * cam.aspect, viewHeight) + backgroundMargin;
            float scale = Mathf.Max(target.x / sprite.x, target.y / sprite.y);
            background.transform.position = new Vector3(0f, centerY, 0f);
            background.transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
