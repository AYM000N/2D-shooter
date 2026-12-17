using UnityEngine;

// Put this on anything that hurts the player: spikes, enemies, the spiked ball.
// Works with solid colliders (Collision) and with triggers (Trigger).
public class DamageOnTouch : MonoBehaviour
{
    [SerializeField] int damage = 1;

    Rigidbody2D body;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    // "Stay" also runs while the player keeps touching. PlayerHealth ignores
    // the extra calls during the safe time after a hit.
    void OnCollisionStay2D(Collision2D collision) => Hurt(collision.collider);
    void OnTriggerStay2D(Collider2D other) => Hurt(other);

    void OnCollisionEnter2D(Collision2D collision) => Hurt(collision.collider);
    void OnTriggerEnter2D(Collider2D other) => Hurt(other);

    void Hurt(Collider2D other)
    {
        // Unity still sends these messages to disabled scripts, so check it ourselves.
        if (!enabled) return;

        if (other.TryGetComponent(out PlayerHealth player))
            player.TakeDamage(damage, DirectionAwayFromMe(other));
    }

    Vector2 DirectionAwayFromMe(Collider2D other)
    {
        Vector2 center = other.bounds.center;
        Vector2 away = center - body.ClosestPoint(center);

        // The player is already standing inside the spikes: push back the way they came.
        if (away.sqrMagnitude < 0.0001f)
            away = -other.attachedRigidbody.linearVelocity;

        return away.sqrMagnitude < 0.0001f ? Vector2.down : away.normalized;
    }
}
