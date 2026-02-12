using UnityEngine;
using UnityEngine.SceneManagement; // Нужно для перезагрузки сцены при смерти

public class PlayerMovement : MonoBehaviour
{
    public GameObject gameOverPanel;
    public float speed = 8f;
    public float jumpForce = 8f;
    private Rigidbody2D rb;
    private bool isGrounded;
    private Animator anim;
    private bool isAlive = true; // Флаг для блокировки управления после смерти
    private float nextStepTime;

    public enum WeaponType { Normal, Spread, Rapid, Laser, Fireball }
    public WeaponType currentWeapon = WeaponType.Normal;

    [Header("Prefabs")]
    public GameObject bulletPrefab;
    public GameObject laserPrefab;
    public GameObject fireballPrefab;

    [Header("Settings")]
    public float fireRate = 0.3f;
    private float nextFireTime = 0f;

    public Transform firePoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>(); // Инициализируем аниматор
    }

    void Update()
    {
        // Если игрок мертв, прерываем выполнение Update, чтобы он не мог двигаться и стрелять
        if (!isAlive) return;

        float moveInput = Input.GetAxisRaw("Horizontal");

        // Поворот персонажа
        if (moveInput > 0)
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
        }
        else if (moveInput < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }

        // Движение
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        // ПЕРЕДАЧА ПАРАМЕТРОВ В АНИМАТОР
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("isGrounded", isGrounded);

        // Прыжок
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
            if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.jumpSound);
        }

        // Стрельба
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // Логика направления выстрела
        bool up = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow);
        bool down = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow);
        bool side = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.LeftArrow);

        float angle = 0;

        if (up && side) angle = 45f;
        else if (down && side) angle = -45f;
        else if (up) angle = 90f;
        else if (down) angle = -90f;
        else angle = 0f;

        firePoint.localEulerAngles = new Vector3(0, 0, angle);

        // Проигрываем анимацию выстрела (если создал триггер "Shot")
        anim.SetTrigger("Shot");
        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.shootSound);

        switch (currentWeapon)
        {
            case WeaponType.Normal:
                fireRate = 0.3f;
                CreateBullet(bulletPrefab, 0f, 1);
                break;
            case WeaponType.Rapid:
                fireRate = 0.1f;
                CreateBullet(bulletPrefab, 0f, 1);
                break;
            case WeaponType.Spread:
                fireRate = 0.4f;
                CreateBullet(bulletPrefab, 0f, 1);
                CreateBullet(bulletPrefab, 15f, 1);
                CreateBullet(bulletPrefab, -15f, 1);
                CreateBullet(bulletPrefab, 30f, 1);
                CreateBullet(bulletPrefab, -30f, 1);
                break;
            case WeaponType.Laser:
                fireRate = 0.5f;
                CreateBullet(laserPrefab, 0f, 5);
                break;
            case WeaponType.Fireball:
                fireRate = 0.4f;
                CreateBullet(fireballPrefab, 0f, 3);
                break;
        }
    }

    void CreateBullet(GameObject prefab, float offsetAngle, int weaponDamage)
    {
        if (prefab == null) return;
        Quaternion rotation = firePoint.rotation * Quaternion.Euler(0, 0, offsetAngle);
        GameObject bulletObj = Instantiate(prefab, firePoint.position, rotation);

        // Исправленная проверка скрипта пули
        Bullet bulletScript = bulletObj.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.damage = weaponDamage;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Проверяем тег Ground, который у тебя уже стоит на тайлмапе
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            anim.SetBool("isGrounded", true); // Сразу говорим аниматору
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            anim.SetBool("isGrounded", false); // Персонаж в воздухе
        }
    }

    public void PlayStepSound()
    {
        if (Time.timeScale == 0) return;

        float input = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(input) < 0.1f || !isGrounded || !isAlive) return;

        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlaySFX(SoundManager.instance.walkSound);
        }
    }

    public void Die()
    {
        if (!isAlive) return;
        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.playerDeathSound);
        isAlive = false;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("isDead");

        // ВКЛЮЧАЕМ МЕНЮ
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        GetComponent<Collider2D>().enabled = false;
        // Если хочешь, чтобы уровень НЕ перезагружался сам, закомментируй Invoke ниже
        Invoke("RestartLevel", 2f);
    }

    void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}