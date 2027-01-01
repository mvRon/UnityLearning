
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float acceleration = 30f;
    public float deceleration = 15f;

    private Rigidbody2D rb;
    private float direction;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        direction = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        float targetVelocityX = direction * speed;

        float rate = direction != 0 ? acceleration : deceleration;

        float newVelocityX = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetVelocityX,
            rate * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(
            newVelocityX,
            rb.linearVelocity.y
        );
    }
}
