using UnityEngine;

public class EnemySniper : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    private float nextFireTime;
    private Transform player;

    private Animator anim; // Ссылка на аниматор

    void Start()
    {
        anim = GetComponent<Animator>(); // Получаем аниматор

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void Update()
    {
        if (player == null) return;

        // Поворот спрайта за игроком
        if (player.position.x > transform.position.x) transform.eulerAngles = new Vector3(0, 0, 0);
        else transform.eulerAngles = new Vector3(0, 180, 0);

        // Наведение firePoint (если пуля летит под углом)
        Vector2 direction = player.position - firePoint.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        firePoint.rotation = Quaternion.Euler(0, 0, angle);

        if (Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    public void Die()
    {
        // Проигрываем звук смерти врага, который мы добавили в SoundManager
        if (SoundManager.instance != null && SoundManager.instance.enemyDeathSound != null)
        {
            SoundManager.instance.PlaySFX(SoundManager.instance.enemyDeathSound);
        }

        // Здесь можно запустить анимацию смерти, если она есть
        // if (anim != null) anim.SetTrigger("Die");

        Destroy(gameObject); // Удаляем снайпера
    }

    void Shoot()
    {
        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.shootSound);
        // Запускаем анимацию в Animator
        if (anim != null)
        {
            anim.SetTrigger("Shoot");
        }

        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}