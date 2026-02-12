using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 2f;
    public int damage = 1;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D hitInfo)
    {
        // 1. ПУЛЯ ИГРОКА ПОПАДАЕТ ВО ВРАГА
        if (!gameObject.CompareTag("EnemyBullet") && hitInfo.CompareTag("Enemy"))
        {
            // Пытаемся найти скрипт Снайпера
            EnemySniper sniper = hitInfo.GetComponent<EnemySniper>();
            // Пытаемся найти скрипт Летучего врага
            FlyingEnemy flying = hitInfo.GetComponent<FlyingEnemy>();
            // Пытаемся найти скрипт обычного Врага
            Enemy enemy = hitInfo.GetComponent<Enemy>();

            if (sniper != null)
            {
                sniper.Die(); // Вызываем смерть снайпера (со звуком)
            }
            else if (flying != null)
            {
                flying.Die(); // ТЕПЕРЬ ЛЕТУЧАЯ МЫШЬ БУДЕТ ИЗДАВАТЬ ЗВУК
            }
            else if (enemy != null)
            {
                enemy.Die();
            }
            else 
            {
                // Если вообще никаких скриптов нет, просто удаляем
                Destroy(hitInfo.gameObject); 
            }

            Destroy(gameObject); // Удаляем пулю
        }

        // 2. ВРАЖЕСКАЯ ПУЛЯ ПОПАДАЕТ В ИГРОКА
        if (gameObject.CompareTag("EnemyBullet") && hitInfo.CompareTag("Player"))
        {
            PlayerMovement pm = hitInfo.GetComponent<PlayerMovement>();
            if (pm != null) pm.Die();
            Destroy(gameObject);
        }

        // 3. ПОПАДАНИЕ В БОССА
        if (hitInfo.CompareTag("Boss"))
        {
            hitInfo.GetComponent<BossHealth>().TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}