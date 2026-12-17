using System.Collections;
using UnityEngine;

// Enemy health: a bullet pushes the enemy back, flashes it red, and destroys it at 0.
public class EnemyHealth : MonoBehaviour
{
    [SerializeField] int maxHealth = 3;
    [SerializeField] float knockbackPower = 6f;
    [SerializeField] float knockbackTime = 0.25f;

    Rigidbody2D body;
    Animator animator;
    SpriteRenderer sprite;
    EnemyMovement movement;
    int health;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        movement = GetComponent<EnemyMovement>();
        health = maxHealth;
    }

    // pushDirection is the way the bullet was flying.
    public void TakeHit(int damage, Vector2 pushDirection)
    {
        if (health <= 0) return;
        health -= damage;

        body.linearVelocity = Vector2.zero;
        body.AddForce(pushDirection * knockbackPower * body.mass, ForceMode2D.Impulse);
        movement.Stun(knockbackTime);

        StopAllCoroutines();
        StartCoroutine(Flash());

        if (health <= 0)
            Die();
        else if (HasTrigger("Hurt"))
            animator.SetTrigger("Hurt");
    }

    IEnumerator Flash()
    {
        sprite.color = Color.red;
        yield return new WaitForSeconds(0.12f);
        sprite.color = Color.white;
    }

    void Die()
    {
        movement.enabled = false;
        GetComponent<DamageOnTouch>().enabled = false;
        GetComponent<Collider2D>().enabled = false;

        // The Eldritch and the Jelly have a death animation, the goat just disappears.
        if (HasTrigger("Die"))
        {
            animator.SetTrigger("Die");
            Destroy(gameObject, 2f);
        }
        else
        {
            Destroy(gameObject, 0.15f);
        }
    }

    bool HasTrigger(string triggerName)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
            if (parameter.name == triggerName) return true;
        return false;
    }
}
