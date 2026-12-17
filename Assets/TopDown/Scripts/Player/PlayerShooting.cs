using UnityEngine;

// Left mouse button shoots a bullet toward the mouse.
public class PlayerShooting : MonoBehaviour
{
    [SerializeField] Bullet bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float timeBetweenShots = 0.35f;

    PlayerMovement movement;
    Animator animator;
    Collider2D playerCollider;
    float nextShotTime;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
            Shoot();
    }

    void Shoot()
    {
        nextShotTime = Time.time + timeBetweenShots;

        Vector2 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouse - (Vector2)firePoint.position).normalized;
        if (direction == Vector2.zero) return;

        Bullet bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        // The bullet passes through the player, so it can never hurt or push them.
        Physics2D.IgnoreCollision(bullet.GetComponent<Collider2D>(), playerCollider);
        bullet.Launch(direction);

        movement.Face(direction, 0.3f);
        animator.SetTrigger("Shoot");
    }
}
