using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (gameObject.CompareTag("Bullet"))
        {
            if (other.CompareTag("Enemy"))
            {
                ShootoutSceneManager.Instance.OnPlayerBulletHit(other.transform);
                Destroy(gameObject);
            }
            else if (other.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
        }
        else if (gameObject.CompareTag("EnemyBullet"))
        {
            if (other.CompareTag("Player"))
            {
                ShootoutSceneManager.Instance.OnEnemyBulletHit();
                Destroy(gameObject);
            }
            else if (other.CompareTag("Wall"))
            {
                Destroy(gameObject);
            }
        }
    }

    void Start()
    {
        Destroy(gameObject, 5f);
    }
}
