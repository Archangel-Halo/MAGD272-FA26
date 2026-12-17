using UnityEngine;

// Attach once to PlayerPlatformer. Works with your existing
// PlayerSwordAttack, KnightHealth, HeroKnight_Ready.controller,
// and your existing JumpMotor's separate Jump Sound field.
[RequireComponent(typeof(AudioSource))]
public class KingdomPlayerSFX : MonoBehaviour
{
    [Header("References (auto-detected when left blank)")]
    [SerializeField] private Animator heroAnimator;
    [SerializeField] private KnightHealth knightHealth;
    [SerializeField] private AudioSource effectsSource;

    [Header("Sword Attack Clips")]
    [SerializeField] private AudioClip swordSwing1;
    [SerializeField] private AudioClip swordSwing2;
    [SerializeField] private AudioClip swordSwing3;

    [Header("Player Damage Clips")]
    [SerializeField] private AudioClip hurtSound;
    [SerializeField] private AudioClip deathSound;

    [Header("Playback")]
    [Range(0f, 1f)]
    [SerializeField] private float effectsVolume = 0.8f;

    private static readonly int Attack1Hash = Animator.StringToHash("Attack1");
    private static readonly int Attack2Hash = Animator.StringToHash("Attack2");
    private static readonly int Attack3Hash = Animator.StringToHash("Attack3");

    private int lastAttackState;
    private int previousHealth;

    private void Awake()
    {
        if (heroAnimator == null)
            heroAnimator = GetComponent<Animator>();

        if (knightHealth == null)
            knightHealth = GetComponent<KnightHealth>();

        if (effectsSource == null)
            effectsSource = GetComponent<AudioSource>();

        if (effectsSource != null)
        {
            effectsSource.playOnAwake = false;
            effectsSource.spatialBlend = 0f; // 2D sound
        }
    }

    private void OnEnable()
    {
        if (knightHealth != null)
            knightHealth.HealthChanged += OnHealthChanged;
    }

    private void Start()
    {
        if (knightHealth != null)
            previousHealth = knightHealth.CurrentHealth;
    }

    private void OnDisable()
    {
        if (knightHealth != null)
            knightHealth.HealthChanged -= OnHealthChanged;
    }

    private void LateUpdate()
    {
        if (heroAnimator == null || !heroAnimator.isActiveAndEnabled ||
            heroAnimator.runtimeAnimatorController == null)
            return;

        // The existing controller already selects Attack1/2/3.
        // Listen for those state changes without changing attack code.
        AnimatorStateInfo state = heroAnimator.GetCurrentAnimatorStateInfo(0);
        int currentAttackState = 0;
        AudioClip sound = null;

        if (state.shortNameHash == Attack1Hash)
        {
            currentAttackState = Attack1Hash;
            sound = swordSwing1;
        }
        else if (state.shortNameHash == Attack2Hash)
        {
            currentAttackState = Attack2Hash;
            sound = swordSwing2;
        }
        else if (state.shortNameHash == Attack3Hash)
        {
            currentAttackState = Attack3Hash;
            sound = swordSwing3;
        }

        if (currentAttackState != 0 && currentAttackState != lastAttackState)
            Play(sound);

        lastAttackState = currentAttackState;
    }

    private void OnHealthChanged(int currentHealth)
    {
        if (currentHealth < previousHealth)
        {
            if (currentHealth <= 0)
                Play(deathSound);
            else
                Play(hurtSound);
        }

        previousHealth = currentHealth;
    }

    private void Play(AudioClip clip)
    {
        if (clip != null && effectsSource != null)
            effectsSource.PlayOneShot(clip, effectsVolume);
    }
}
