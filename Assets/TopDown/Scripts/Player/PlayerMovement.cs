using UnityEngine;

// Moves the player in all directions, dashes, and tells the Animator which way to face.
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] KeyCode dashKey = KeyCode.Space;
    [SerializeField] float dashPower = 20f;
    [SerializeField] float dashCooldown = 0.8f;
    [SerializeField] float stunnedDamping = 2f;   // low, so bounces and knockback slide further

    Rigidbody2D body;
    Animator animator;

    float normalDamping;
    Vector2 input;
    Vector2 facing = Vector2.down;
    float nextDashTime;
    float stunnedUntil;       // no walking before this time (used by knockback)
    float facingLockedUntil;  // keep looking at the target for a moment after shooting

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        normalDamping = body.linearDamping;
    }

    void Update()
    {
        // normalized: walking diagonally is not faster than walking straight
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (input != Vector2.zero && Time.time >= facingLockedUntil)
            facing = input;

        bool stunned = Time.time < stunnedUntil;

        if (Input.GetKeyDown(dashKey) && Time.time >= nextDashTime && !stunned)
            Dash();

        animator.SetFloat("MoveX", facing.x);
        animator.SetFloat("MoveY", facing.y);
        animator.SetFloat("Speed", input.magnitude);
    }

    void FixedUpdate()
    {
        bool stunned = Time.time < stunnedUntil;
        body.linearDamping = stunned ? stunnedDamping : normalDamping;
        if (stunned) return;

        // We push with a force instead of setting the velocity, so the wind, the river,
        // the magnet and knockback can still push the player too.
        // The body's Linear Damping slows it down, and this force balances it at moveSpeed.
        body.AddForce(input * moveSpeed * body.linearDamping * body.mass);
    }

    void Dash()
    {
        nextDashTime = Time.time + dashCooldown;
        Vector2 direction = input != Vector2.zero ? input : facing;
        body.AddForce(direction * dashPower * body.mass, ForceMode2D.Impulse);
        animator.SetTrigger("Dash");
    }

    // Stops walking for a moment, so a push is visible and not cancelled right away.
    public void Stun(float seconds)
    {
        stunnedUntil = Time.time + seconds;
    }

    // Turns the player toward a direction and keeps it there for a moment.
    public void Face(Vector2 direction, float seconds)
    {
        facing = direction.normalized;
        facingLockedUntil = Time.time + seconds;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Bouncy surfaces (the bumpers): let the bounce happen before walking again.
        PhysicsMaterial2D material = collision.collider.sharedMaterial;
        if (material != null && material.bounciness > 0f)
            Stun(0.25f);
    }
}
