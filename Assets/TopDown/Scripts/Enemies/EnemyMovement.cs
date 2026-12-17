using UnityEngine;

// Patrol: walks back and forth between the start position and a second point.
// Chase: runs toward the player when the player is close.
public class EnemyMovement : MonoBehaviour
{
    public enum Mode { Patrol, Chase }

    [SerializeField] Mode mode = Mode.Chase;
    [SerializeField] float speed = 2.5f;

    [Header("Patrol: second point, measured from the start position")]
    [SerializeField] Vector2 patrolOffset = new Vector2(4f, 0f);

    [Header("Chase: how close the player must be")]
    [SerializeField] float chaseRange = 6f;

    Rigidbody2D body;
    Animator animator;
    Transform player;

    Vector2 startPoint;
    Vector2 endPoint;
    bool goingToEnd = true;
    float stunnedUntil;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        startPoint = body.position;
        endPoint = startPoint + patrolOffset;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void FixedUpdate()
    {
        if (Time.time < stunnedUntil) return;

        Vector2 direction = mode == Mode.Patrol ? PatrolDirection() : ChaseDirection();

        // Same idea as the player: a force, so pushes and knockback still work.
        body.AddForce(direction * speed * body.linearDamping * body.mass);

        animator.SetFloat("Speed", direction.magnitude);
        if (direction != Vector2.zero)
        {
            animator.SetFloat("MoveX", direction.x);
            animator.SetFloat("MoveY", direction.y);
        }
    }

    Vector2 PatrolDirection()
    {
        Vector2 target = goingToEnd ? endPoint : startPoint;
        if (Vector2.Distance(body.position, target) < 0.2f)
        {
            goingToEnd = !goingToEnd;
            target = goingToEnd ? endPoint : startPoint;
        }
        return (target - body.position).normalized;
    }

    Vector2 ChaseDirection()
    {
        Vector2 toPlayer = (Vector2)player.position - body.position;
        return toPlayer.magnitude <= chaseRange ? toPlayer.normalized : Vector2.zero;
    }

    // Stops walking for a moment, so the push from a bullet is visible.
    public void Stun(float seconds)
    {
        stunnedUntil = Time.time + seconds;
    }

    // Shows the patrol path or the chase range when the enemy is selected.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        if (mode == Mode.Chase)
        {
            Gizmos.DrawWireSphere(transform.position, chaseRange);
            return;
        }
        Vector2 from = Application.isPlaying ? startPoint : (Vector2)transform.position;
        Gizmos.DrawLine(from, from + patrolOffset);
        Gizmos.DrawWireSphere(from + patrolOffset, 0.2f);
    }
}
