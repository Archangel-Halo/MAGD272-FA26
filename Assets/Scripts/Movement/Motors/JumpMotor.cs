
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class JumpMotor : MonoBehaviour, IJump
{
    Rigidbody2D rb;

    [Tooltip("How high can I jump")]
    public float jumpHeight = 4f;

    [Tooltip("Gravity while ascending")]
    public float upGravityScale = 2f;

    [Tooltip("Gravity while falling")]
    public float downGravityScale = 3f;

    [Header("Jump Audio")]
    public AudioClip jumpSound;

    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private AudioSource jumpAudioSource;

    [Header("Multiple Jump Options")]
    [SerializeField]
    int numberOfJumps = 1;

    [SerializeField]
    float secondaryJumpHeightMultiplier = 0.5f;

    [Header("Ground Detection Options")]
    [SerializeField]
    Transform leftDetectorPoint;

    [SerializeField]
    Transform rightDetectorPoint;

    [SerializeField]
    float groundDetectionDistance = 0.5f;

    [SerializeField]
    float wallDetectionDistance = 0.25f;

    [SerializeField]
    LayerMask whatIsGround;

    int jumpCount = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (leftDetectorPoint == null)
        {
            Debug.LogError(
                gameObject.name +
                "'s jump script is missing a left detector point."
            );
        }

        if (rightDetectorPoint == null)
        {
            Debug.LogError(
                gameObject.name +
                "'s jump script is missing a right detector point."
            );
        }
    }

    void FixedUpdate()
    {
        UpdateGravityScale();
    }

    public bool Jump()
    {
        if (CheckGround())
        {
            jumpCount = numberOfJumps - 1;
        }
        else if (jumpCount > 0)
        {
            jumpCount--;
        }
        else
        {
            return false;
        }

        float h;

        if (jumpCount == numberOfJumps - 1)
        {
            h = jumpHeight;
        }
        else
        {
            h = jumpHeight *
                secondaryJumpHeightMultiplier;
        }

        float jumpVel = Mathf.Sqrt(
            2 * upGravityScale *
            Mathf.Abs(Physics.gravity.y) * h
        );

        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpVel
        );

        PlayJumpSound();

        return true;
    }

    private void PlayJumpSound()
    {
        if (jumpSound == null)
            return;

        // Create a dedicated jump audio source.
        if (jumpAudioSource == null)
        {
            jumpAudioSource =
                gameObject.AddComponent<AudioSource>();

            jumpAudioSource.playOnAwake = false;
            jumpAudioSource.loop = false;
            jumpAudioSource.spatialBlend = 0f;
        }

        jumpAudioSource.clip = jumpSound;
        jumpAudioSource.volume = soundVolume;

        // Stop the previous jump sound before
        // playing the next one.
        jumpAudioSource.Stop();
        jumpAudioSource.Play();
    }

    void UpdateGravityScale()
    {
        if (rb.linearVelocity.y < -0.01f)
        {
            rb.gravityScale = downGravityScale;
        }
        else
        {
            rb.gravityScale = upGravityScale;
        }
    }

    #region PhysicsDetection

    public bool CheckGround()
    {
        RaycastHit2D hitLeft = Physics2D.Raycast(
            leftDetectorPoint.position,
            -leftDetectorPoint.up,
            groundDetectionDistance,
            whatIsGround
        );

        RaycastHit2D hitRight = Physics2D.Raycast(
            rightDetectorPoint.position,
            -rightDetectorPoint.up,
            groundDetectionDistance,
            whatIsGround
        );

        return hitLeft.collider || hitRight.collider;
    }

    public bool CheckEdge()
    {
        RaycastHit2D hitLeft = Physics2D.Raycast(
            leftDetectorPoint.position,
            -leftDetectorPoint.up,
            groundDetectionDistance,
            whatIsGround
        );

        RaycastHit2D hitRight = Physics2D.Raycast(
            rightDetectorPoint.position,
            -rightDetectorPoint.up,
            groundDetectionDistance,
            whatIsGround
        );

        return (!hitLeft && hitRight) ||
               (hitLeft && !hitRight);
    }

    public bool CheckWall()
    {
        RaycastHit2D hitLeft = Physics2D.Raycast(
            leftDetectorPoint.position,
            -leftDetectorPoint.right,
            wallDetectionDistance,
            whatIsGround
        );

        RaycastHit2D hitRight = Physics2D.Raycast(
            rightDetectorPoint.position,
            rightDetectorPoint.right,
            wallDetectionDistance,
            whatIsGround
        );

        return hitLeft || hitRight;
    }

    #endregion
}
