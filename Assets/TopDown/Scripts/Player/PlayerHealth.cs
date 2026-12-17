using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Player health: damage, knockback, a short safe time after each hit, healing and game over.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int maxHealth = 5;
    [SerializeField] float safeTimeAfterHit = 1f;
    [SerializeField] float knockbackPower = 6f;
    [SerializeField] float knockbackTime = 0.25f;
    [SerializeField] float restartDelay = 2.2f;

    Rigidbody2D body;
    Animator animator;
    SpriteRenderer sprite;
    PlayerMovement movement;

    int health;
    float safeUntil;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        health = maxHealth;
    }

    // pushDirection points away from whatever hit the player.
    public void TakeDamage(int amount, Vector2 pushDirection)
    {
        if (health <= 0 || Time.time < safeUntil) return;

        health = Mathf.Max(health - amount, 0);
        Debug.Log("Health: " + health + " / " + maxHealth);

        if (health == 0)
        {
            Die();
            return;
        }

        safeUntil = Time.time + safeTimeAfterHit;

        // Clear the old speed first, so every knockback feels the same.
        body.linearVelocity = Vector2.zero;
        body.AddForce(pushDirection * knockbackPower * body.mass, ForceMode2D.Impulse);
        movement.Stun(knockbackTime);

        animator.SetTrigger("Hurt");
        StartCoroutine(Blink());
    }

    // Returns false when health is already full, so the pickup stays for later.
    public bool Heal(int amount)
    {
        if (health <= 0 || health >= maxHealth) return false;

        health = Mathf.Min(health + amount, maxHealth);
        Debug.Log("Healed! Health: " + health + " / " + maxHealth);
        return true;
    }

    void Die()
    {
        Debug.Log("Game Over! Restarting the level...");

        StopAllCoroutines();
        sprite.color = Color.white;

        movement.enabled = false;
        GetComponent<PlayerShooting>().enabled = false;
        body.simulated = false;   // nothing can push or hurt the player any more

        animator.SetTrigger("Die");
        Invoke(nameof(Restart), restartDelay);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Blinks while the player can't be hurt.
    IEnumerator Blink()
    {
        while (Time.time < safeUntil)
        {
            sprite.color = new Color(1f, 1f, 1f, 0.35f);
            yield return new WaitForSeconds(0.1f);
            sprite.color = Color.white;
            yield return new WaitForSeconds(0.1f);
        }
    }
}
