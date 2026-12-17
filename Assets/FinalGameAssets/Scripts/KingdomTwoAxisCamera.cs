using UnityEngine;

[RequireComponent(typeof(Camera))]
public class KingdomTwoAxisCamera : MonoBehaviour
{
    [Header("Follow Target")]
    [SerializeField] private Transform player;
    [SerializeField] private Vector2 followOffset = new Vector2(0f, 1f);
    [SerializeField, Min(0.01f)] private float smoothTime = 0.2f;

    [Header("Level Limits")]
    [SerializeField] private SpriteRenderer levelBackground;
    [SerializeField] private bool keepCameraInsideBackground = true;

    private Camera cameraComponent;
    private Vector3 followVelocity;

    private void Awake()
    {
        cameraComponent = GetComponent<Camera>();
    }

    private void Start()
    {
        if (player != null)
            transform.position = CalculateCameraPosition();
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 desiredPosition = CalculateCameraPosition();
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref followVelocity,
            smoothTime
        );
    }

    private Vector3 CalculateCameraPosition()
    {
        float x = player.position.x + followOffset.x;
        float y = player.position.y + followOffset.y;

        if (keepCameraInsideBackground && levelBackground != null && cameraComponent.orthographic)
        {
            Bounds bounds = levelBackground.bounds;
            float halfHeight = cameraComponent.orthographicSize;
            float halfWidth = halfHeight * cameraComponent.aspect;

            x = ClampCameraAxis(x, bounds.min.x + halfWidth, bounds.max.x - halfWidth, bounds.center.x);
            y = ClampCameraAxis(y, bounds.min.y + halfHeight, bounds.max.y - halfHeight, bounds.center.y);
        }

        return new Vector3(x, y, transform.position.z);
    }

    private static float ClampCameraAxis(float value, float min, float max, float center)
    {
        return min <= max ? Mathf.Clamp(value, min, max) : center;
    }
}
