using UnityEngine;

public class BossJumper : MonoBehaviour
{
    public float jumpForce = 12f;
    public float moveSpeed = 4f;
    public float jumpInterval = 2.5f;

    private Rigidbody2D rb;
    private Animator anim; // Добавили аниматор
    private Transform player;
    private float nextJumpTime;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); // Инициализируем аниматор

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        rb.freezeRotation = true; // Чтобы босс не падал на спину
    }

    void Update()
    {
        // Передаем состояние приземления в аниматор
        anim.SetBool("isGrounded", isGrounded);

        if (Time.time > nextJumpTime && player != null && isGrounded)
        {
            Jump();
            nextJumpTime = Time.time + jumpInterval;
        }
    }

    void Jump()
    {
        float direction = (player.position.x > transform.position.x) ? 1 : -1;

        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.jumpSound);

        anim.SetTrigger("Jump");

        rb.linearVelocity = new Vector2(direction * moveSpeed, jumpForce);
        isGrounded = false;

        if (direction > 0) transform.eulerAngles = new Vector3(0, 0, 0);
        else transform.eulerAngles = new Vector3(0, 180, 0);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    // Смерть игрока при касании
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerMovement>()?.SendMessage("Die");
        }
    }
}