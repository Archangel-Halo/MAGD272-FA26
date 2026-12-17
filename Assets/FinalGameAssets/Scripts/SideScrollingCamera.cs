
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class SideScrollingCamera : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public SpriteRenderer background;

    [Header("Camera Movement")]
    public float smoothTime = 0.15f;

    private Camera cam;
    private Vector3 velocity;
    private float fixedY;

    private void Start()
    {
        cam = GetComponent<Camera>();
        fixedY = background != null
            ? background.bounds.center.y
            : transform.position.y;
    }

    private void LateUpdate()
    {
        if (player == null || background == null)
            return;

        Bounds bounds = background.bounds;

        float halfWidth =
            cam.orthographicSize * cam.aspect;

        float minX = bounds.min.x + halfWidth;
        float maxX = bounds.max.x - halfWidth;

        float targetX;

        if (minX > maxX)
        {
            targetX = bounds.center.x;
        }
        else
        {
            targetX = Mathf.Clamp(
                player.position.x, minX, maxX
            );
        }

        Vector3 target = new Vector3(
            targetX,
            fixedY,
            transform.position.z
        );

        transform.position = Vector3.SmoothDamp(
            transform.position,
            target,
            ref velocity,
            smoothTime
        );
    }
}
