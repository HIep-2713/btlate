using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnightShooting : MonoBehaviour
{
    public GameObject bulletPrefabs;
    public float shootingInterval = 0.5f;
    public Vector3 bulletOffset = new Vector3(1f, 0f, 0f);
    public float bulletSpeed = 10f;

    private float lastBulletTime;

    void Update()
    {
        if (Input.GetKey(KeyCode.Keypad1))
        {
            UpdateFiring();
        }
    }

    private void UpdateFiring()
    {
        if (Time.time - lastBulletTime > shootingInterval)
        {
            ShootBullet();
            lastBulletTime = Time.time;
        }
    }

    private void ShootBullet()
    {
        // Xác ??nh h??ng nhân v?t (1: ph?i, -1: trái)
        float direction = transform.localScale.x > 0 ? 1f : -1f;

        // Tính v? trí spawn viên ??n d?a trên h??ng
        Vector3 spawnOffset = new Vector3(bulletOffset.x * direction, bulletOffset.y, 0f);
        Vector3 spawnPosition = transform.position + spawnOffset;

        // T?o ??n
        GameObject bullet = Instantiate(bulletPrefabs, spawnPosition, Quaternion.identity);

        // Gán v?n t?c cho ??n
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = new Vector2(direction * bulletSpeed, 0f);
        }

        // L?t sprite viên ??n theo h??ng b?n
        Vector3 scale = bullet.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        bullet.transform.localScale = scale;

        // Không va ch?m v?i chính ng??i b?n
        Collider2D bulletCol = bullet.GetComponent<Collider2D>();
        Collider2D selfCol = GetComponent<Collider2D>();
        if (bulletCol != null && selfCol != null)
        {
            Physics2D.IgnoreCollision(bulletCol, selfCol);
        }

        // Gán tag m?c tiêu (n?u c?n)
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.targetTag = "Dragon";
        }
    }
}
