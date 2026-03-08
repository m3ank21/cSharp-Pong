using UnityEngine;

public class PlayerController : MonoBehaviour //Player Controller//
{
    public float speed = 6.5f;          //Speed of Player//    
    public float topLimit = 4.5f;       // Upper limt movement//
    public float bottomLimit = -4.5f;   // Lower limt movement//
    public float hitCooldown = 0.3f;  //Delay between hits//
    public float missChance = 0.02f;  // Percentage chance of miss//
    private float lastHitTime;

    void Update()
    {
        // Move paddle based on vertical input
        float move = Input.GetAxis("Vertical"); //Vertical input from player (W/S or Up/Down keys)
        float newY = transform.position.y + move * speed * Time.deltaTime; // Calculate Y position based on input, speed, frame time//
        newY = Mathf.Clamp(newY, bottomLimit, topLimit); //Keep paddle between top & bottom//
        transform.position = new Vector3(transform.position.x, newY, 0); //Update paddle position with new value//
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball") && Time.time - lastHitTime >= hitCooldown) //Allow hitting ball and cooldown time has passed//
        {
            lastHitTime = Time.time; // Record time of hit//

            if (Random.value < missChance) return; //Random chance missed ball//

            Rigidbody2D ballRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (ballRb != null)
            {
                // Bounce ball toward opponent slight vertical//
                float yBounce = Random.Range(-0.3f, 0.3f);
                ballRb.linearVelocity = new Vector2(Mathf.Abs(ballRb.linearVelocity.x) * 1.1f, yBounce).normalized * ballRb.linearVelocity.magnitude;
            }
        }
    }
}