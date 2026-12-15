using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class TankPlayer : MonoBehaviour
{
    public float moveSpeed = 2f;

    Rigidbody2D rb;
    Animator animator;
    Vector2 direction;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        direction = Vector2.zero;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) direction = Vector2.up;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) direction = Vector2.down;
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) direction = Vector2.left;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) direction = Vector2.right;

        animator.SetBool("IsMoving", direction != Vector2.zero);
        if (Input.GetKeyDown(KeyCode.Space)) animator.SetTrigger("Jump");
        if (Input.GetKeyDown(KeyCode.J)) animator.SetTrigger("Attack");
    }

    void FixedUpdate()
    {
        rb.linearVelocity = direction * moveSpeed;
        if (direction == Vector2.zero) return;
        float angle = Vector2.SignedAngle(Vector2.up, direction);
        if (Mathf.Abs(Mathf.DeltaAngle(rb.rotation, angle)) > 1f) rb.SetRotation(angle);
    }
}
