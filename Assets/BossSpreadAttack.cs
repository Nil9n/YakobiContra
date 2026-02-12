using UnityEngine;

public class BossSpreadAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 2f;
    public int bulletCount = 5;
    public float spreadAngle = 60f;

    private float nextFire;

    void Update()
    {
        if (Time.time > nextFire)
        {
            ShootSpread();
            nextFire = Time.time + fireRate;
        }
    }

    void ShootSpread()
    {
        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.shootSound);
        float startRotation = -spreadAngle / 2f;
        float angleStep = spreadAngle / (bulletCount - 1);

        for (int i = 0; i < bulletCount; i++)
        {
            float currentBulletAngle = startRotation + (angleStep * i);
            Quaternion rotation = Quaternion.Euler(0, 0, currentBulletAngle + 180f);
            Instantiate(bulletPrefab, firePoint.position, rotation);
        }
    }
}