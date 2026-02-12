using UnityEngine;

public class FlyingEnemy : MonoBehaviour
{
    public float speed = 3f;
    public float amplitude = 1f;
    public float frequency = 2f;

    private Transform player;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;
        // Замораживаем вращение, чтобы мышь не кувыркалась при ударе о стену
        rb.freezeRotation = true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // Направление к игроку
        Vector2 direction = (player.position - transform.position).normalized;
        // Волнообразное движение
        float wave = Mathf.Sin(Time.time * frequency) * amplitude;

        // Устанавливаем скорость напрямую. Физика сама остановит rb у стены.
        rb.linearVelocity = (direction * speed) + new Vector2(0, wave);

        // Поворот спрайта
        if (player.position.x > transform.position.x) transform.eulerAngles = Vector3.zero;
        else transform.eulerAngles = new Vector3(0, 180, 0);
    }

    public void Die()
    {
        // Проигрываем звук смерти врага из менеджера
        if (SoundManager.instance != null && SoundManager.instance.enemyDeathSound != null)
        {
            SoundManager.instance.PlaySFX(SoundManager.instance.enemyDeathSound);
        }

        // Удаляем объект врага
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement pm = other.GetComponent<PlayerMovement>();
            if (pm != null)
            {
                pm.Die(); // Вызываем напрямую
            }
        }
    }
}