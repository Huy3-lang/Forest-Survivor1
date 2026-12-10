
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 8f;
    private Vector2 direction;
    private float lifeTime = 3f;

    public void Initialize(Vector2 targetDirection, Color projectileColor)
    {
        direction = targetDirection.normalized;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null)
            sr.color = projectileColor;

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(
            direction * speed * Time.deltaTime,
            Space.World
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Đạn đã trúng quái!");
            EnemyHealth enemyHealth =
                other.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(1);
            }

            Destroy(gameObject);
        }
    }
}
