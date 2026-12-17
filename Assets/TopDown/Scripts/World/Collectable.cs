using UnityEngine;

// Crystals add to the score, essence restores health. Both disappear when collected.
public class Collectable : MonoBehaviour
{
    public enum Kind { Score, Health }

    [SerializeField] Kind kind = Kind.Score;
    [SerializeField] int amount = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (kind == Kind.Score)
        {
            if (!other.TryGetComponent(out PlayerScore score)) return;
            score.Add(amount);
        }
        else
        {
            if (!other.TryGetComponent(out PlayerHealth health)) return;
            if (!health.Heal(amount)) return;   // already full: leave it for later
        }

        Destroy(gameObject);
    }
}
