using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float jumpForce = 8f;

    [Header("Ground check (empty child object at the cat's feet)")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    [Header("Sounds (optional - leave empty for silence)")]
    public AudioClip jumpSound;
    public AudioClip fishSound;
    public AudioClip hitSound;

    Rigidbody2D rb;
    Animator anim;
    AudioSource audioSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            Jump();

        if (anim) anim.SetBool("Grounded", IsGrounded());
    }

    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    public void Jump()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsPlaying) return;
        if (!IsGrounded()) return;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        PlaySound(jumpSound);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            PlaySound(hitSound);
            GameManager.Instance.PlayerHit();
        }
        else if (other.CompareTag("Fish"))
        {
            PlaySound(fishSound);
            GameManager.Instance.AddFish();
            Destroy(other.gameObject);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null) audioSource.PlayOneShot(clip);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
