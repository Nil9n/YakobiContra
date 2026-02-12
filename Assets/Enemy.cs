using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 4f;
    public float attackRange = 1.5f; // Дистанция, на которой враг начинает атаку
    private Rigidbody2D rb;
    private Transform player;
    private Animator anim; // Ссылка на аниматор
    private bool isDead = false; // Флаг, чтобы мертвый враг не двигался

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); // Получаем аниматор при старте

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (isDead) return; // Если враг мертв, ничего не делаем

        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            // Если игрок далеко — бежим к нему
            if (distanceToPlayer > attackRange)
            {
                float direction = (player.position.x > transform.position.x) ? 1 : -1;
                rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

                if (direction > 0) transform.eulerAngles = new Vector3(0, 0, 0);
                else transform.eulerAngles = new Vector3(0, 180, 0);

                // Устанавливаем скорость для перехода Idle -> Run
                anim.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
            }
            else
            {
                // Если подошли вплотную — останавливаемся и атакуем
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                anim.SetFloat("Speed", 0);
                anim.SetTrigger("Attack"); // Запускаем анимацию атаки
            }
        }
    }

    // Метод для вызова смерти (вызови его, когда пуля попадает во врага)
    public void Die()
    {
        if (isDead) return;
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("Die"); // Твой триггер смерти

        // Отключаем коллайдер, чтобы он не мешал игроку после смерти
        GetComponent<Collider2D>().enabled = false;

        SoundManager.instance.PlaySFX(SoundManager.instance.enemyDeathSound);

        // Удаляем объект через 3 секунды, чтобы анимация смерти доиграла
        Destroy(gameObject, 3f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isDead)
        {
            PlayerMovement playerScript = other.GetComponent<PlayerMovement>();
            if (playerScript != null)
            {
                playerScript.Die(); // Вызываем напрямую, БЕЗ SendMessage
                Debug.Log("Игрок убит обычным врагом");
            }
        }
    }
}