using UnityEngine;

public class BossFlyer : MonoBehaviour
{
    public float followSpeed = 3f;
    public float hoverHeight = 4f;

    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 1.5f;

    public int bulletCount = 5;
    public float spreadAngle = 60f;

    private float nextFire;
    private Transform player;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Настраиваем физику программно, чтобы точно работало
        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.freezeRotation = true; // Чтобы тарелка не крутилась при ударах
        }

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void FixedUpdate() // Физику лучше обрабатывать в FixedUpdate
    {
        if (player != null && rb != null)
        {
            // 1. ДВИЖЕНИЕ (через Velocity, чтобы врезаться в стены)
            Vector3 targetPos = new Vector3(player.position.x, player.position.y + hoverHeight, 0);
            Vector2 direction = (targetPos - transform.position).normalized;
            float distance = Vector2.Distance(transform.position, targetPos);

            // Если босс далеко от целевой точки — летим, если почти на месте — тормозим
            if (distance > 0.1f)
            {
                rb.linearVelocity = direction * followSpeed;
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }

            // 2. РАЗВОРОТ (Flip)
            // Разворачиваем тарелку в сторону игрока
            if (player.position.x > transform.position.x)
            {
                transform.eulerAngles = new Vector3(0, 0, 0); // Смотрит вправо
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 180, 0); // Смотрит влево
            }
        }
    }

    void Update()
    {
        // Стрельбу оставляем в Update
        if (player != null && Time.time > nextFire)
        {
            Shoot();
            nextFire = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.shootSound);

        float startAngle = -spreadAngle / 2f;
        float angleStep = (bulletCount > 1) ? spreadAngle / (bulletCount - 1) : 0;

        for (int i = 0; i < bulletCount; i++)
        {
            float currentAngle = startAngle + (angleStep * i);
            GameObject newBullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

            // Пули летят вниз относительно босса
            newBullet.transform.rotation = Quaternion.Euler(0, 0, -90f + currentAngle);
        }
    }
}