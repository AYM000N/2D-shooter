using UnityEngine;

// Flies straight, damages enemies, and disappears on the first hit or after a short time.
public class Bullet : MonoBehaviour
{
    [SerializeField] float speed = 12f;
    [SerializeField] int damage = 1;
    [SerializeField] float lifeTime = 2f;

    Vector2 direction;

    public void Launch(Vector2 newDirection)
    {
        direction = newDirection;
        GetComponent<Rigidbody2D>().linearVelocity = direction * speed;
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out EnemyHealth enemy))
            enemy.TakeHit(damage, direction);

        Destroy(gameObject);
    }
}
