
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private AudioSource playerAudio;
    public InputAction jumpAction;
    public float jumpForce = 10;
    public float gravityModifier;
    public bool isOnGround = true;
    public bool gameOver = false;
    private Animator playerAnim;
    public AudioClip jumpSound;
    public AudioClip crashSound;

    [Header("Effects")]
    public ParticleSystem explosionParticle;

    public ParticleSystem dirtParticle;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAudio = GetComponent<AudioSource>();
        jumpAction.Enable();
        Physics.gravity *= gravityModifier;
        playerAnim = GetComponent<Animator>();
    }

    void Update()
    {
        if (jumpAction.triggered && isOnGround && !gameOver)
        {
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            playerAnim.SetTrigger("Jump_trig");

            // Plays the jump sound
            playerAudio.PlayOneShot(jumpSound, 1.0f);

            // Stops the running dirt particles when jumping
            if (dirtParticle != null)
            {
                dirtParticle.Stop();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;

            // Plays the dirt particles when landing back on the ground
            if (dirtParticle != null)
            {
                dirtParticle.Play();
            }
        }
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over");
            gameOver = true;
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);

            // Plays the crash sound
            playerAudio.PlayOneShot(crashSound, 1.0f);

            // Plays the explosion particle effect on impact
            if (explosionParticle != null)
            {
                explosionParticle.Play();
            }

            // Stops the dirt particles when dead
            if (dirtParticle != null)
            {
                dirtParticle.Stop();
            }
        }
    }
}
