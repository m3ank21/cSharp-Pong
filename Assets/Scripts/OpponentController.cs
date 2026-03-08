using UnityEngine;

public class OpponentController : MonoBehaviour //OpponentController//
{
    public Transform ball;            //Ball Transform//
    public float speed = 1f;          // Opponent's movement speed//
    public float yMargin = 0.5f;      // Opponent moves  if ball outside margin//
    public float topLimit = 4.5f;     // Upper boundary for opponent movement//
    public float bottomLimit = -4.5f; // Lower boundary for opponent movement//
    public float hitCooldown = 0.3f; //Min time between consecutive hits//
    public float missChance = 0.3f;   // 30% chance opponent miss ball//
    private float lastHitTime;       //Tracks last time opponent hit ball//

    void Update()
    {
        if (ball == null) return; //If no ball = return nothing//

        float diff = ball.position.y - transform.position.y; // Calculate vertical distance of ball//

        if (Mathf.Abs(diff) > yMargin) //Move opponent if ball is outside margin//
        {
            float dir = diff > 0 ? 1f : -1f; //Direction of ball//
            transform.Translate(Vector2.up * dir * speed * Time.deltaTime); // Move opponent towards ball//
        }

        float clampedY = Mathf.Clamp(transform.position.y, bottomLimit, topLimit); // Clamp Y position so opponent doesn't go to top or below gameplay//
        transform.position = new Vector3(transform.position.x, clampedY, 0); // Update opponent's position with clamped Y value  keeping X and Z unchanged//
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && Time.time - lastHitTime >= hitCooldown) //// Only hit  ball if the ball and cooldown time been passed//
        {
            lastHitTime = Time.time; //Update when ball last hit///

           // Random chance of opponent miss ball//
            if (Random.value < missChance) return;

            Rigidbody2D ballRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (ballRb != null)
            {
                float yBounce = Random.Range(-0.5f, 0.5f); //Added random vertical bounce to ball//
                ballRb.linearVelocity = new Vector2(-Mathf.Abs(ballRb.linearVelocity.x), yBounce).normalized * ballRb.linearVelocity.magnitude;  // Bounce ball towards other direction by keeping speed//
            }
        }
    }
}
