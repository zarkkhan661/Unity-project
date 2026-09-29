using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float jumpForce = 10f;
    public int maxJumps = 2;

    [Header("Effects")]
    public GameObject pickupParticlePrefab; // Assign PickupBurst prefab here

    [Header("Sounds")]
    public AudioClip collectSound;
    public AudioClip jumpSound;

    private Rigidbody rb;
    private Animator animator;
    private int jumpCount = 0;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();

        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.freezeRotation = true;
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(h, 0, v).normalized;
        Vector3 move = direction * moveSpeed;

        rb.velocity = new Vector3(move.x, rb.velocity.y, move.z);

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 15f * Time.deltaTime);
        }

        // Ground check
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);
        if (isGrounded)
            jumpCount = 0;

        // Jumping
        if (Input.GetButtonDown("Jump") && jumpCount < maxJumps)
        {
            rb.velocity = new Vector3(rb.velocity.x, jumpForce, rb.velocity.z);
            jumpCount++;

            if (jumpSound != null)
                AudioSource.PlayClipAtPoint(jumpSound, transform.position);

            // if (animator != null)
            //     animator.SetTrigger("Jump");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Pickup"))
        {
            // Spawn particle effect
            if (pickupParticlePrefab != null)
            {
                Instantiate(pickupParticlePrefab, other.transform.position, Quaternion.identity);
            }

            // Play collect sound
            if (collectSound != null)
                AudioSource.PlayClipAtPoint(collectSound, other.transform.position);

            Destroy(other.gameObject);

            if (ScoreManager.instance != null)
                ScoreManager.instance.AddScore(10);
        }
    }
}