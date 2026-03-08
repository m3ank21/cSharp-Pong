using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 3f; //Speed of Ball//
    private Rigidbody2D rb;

    private enum Hitter { None, Player, Opponent } //Identifies whos hits ball
    private Hitter lastHitter = Hitter.None;

    public float launchDelay = 1.5f; //5 Second Delay before game starts//
    private bool isLaunched = false;

    // Walls gameplay area//
    public float leftWall = -8f; 
    public float rightWall = 8f;
    public float topWall = 4.5f;
    public float bottomWall = -4.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; //Enable continuous play//
        rb.freezeRotation = true;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Disbales rotation//

        ResetBall(); //Ball Resets//
    }

    public void ResetBall() //Rest Ball Method//
    {
        rb.linearVelocity = Vector2.zero; //Stops ball movements//
        transform.position = Vector2.zero; //Rest ball position//
        lastHitter = Hitter.None; //Clear after either paddle hits//
        isLaunched = false; //Ball not launched//
        Invoke(nameof(LaunchBall), launchDelay); //Launching ball after delay//
    }

    void LaunchBall() //Launch Ball Method//
    {
        float x = Random.value < 0.5f ? -1f : 1f; //Randomly left or right direction//
        float y = Random.Range(-0.05f, 0.05f); //Small vertical direction//
        rb.linearVelocity = new Vector2(x, y).normalized * speed; //Set Ball speeed and direction//
        isLaunched = true; //Marked ball launched//
    }

    void FixedUpdate() //Physics Update//
    {
        Vector3 pos = transform.position; //Current position of ball//

        if (pos.y >= topWall) //Check top wall collison//
        {
            pos.y = topWall; //Keep ball inside top wall//
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, -Mathf.Abs(rb.linearVelocity.y));
        }
        else if (pos.y <= bottomWall) //Check bottom wall collison//
        {
            pos.y = bottomWall; //Keeps ball inside bottom wall//
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Abs(rb.linearVelocity.y));
        }

        if (pos.x >= rightWall) //Check right wall collison//
        {
            pos.x = rightWall; //Keeps ball inside right wall//
            rb.linearVelocity = new Vector2(-Mathf.Abs(rb.linearVelocity.x), rb.linearVelocity.y);
        }
        else if (pos.x <= leftWall) //Keeps ball inside left wall//
        { 
            pos.x = leftWall; //Keeps ball inside left wall//
            rb.linearVelocity = new Vector2(Mathf.Abs(rb.linearVelocity.x), rb.linearVelocity.y);
        }

        transform.position = pos; //Updates ball positon
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.collider.CompareTag("Player")) //Check if ball tagged player//
        {
            lastHitter = Hitter.Player; //Update last to player//
            float yDiff = transform.position.y - col.transform.position.y; //Calculates vertical direction//
            rb.linearVelocity = new Vector2(Mathf.Abs(rb.linearVelocity.x), rb.linearVelocity.y + yDiff * 0.1f).normalized * speed; //Ball bounced to right, adjusting speed and postion//
        }
        else if (col.collider.CompareTag("Opponent")) //Check if ball tagged opponenet//
        {
            lastHitter = Hitter.Opponent; //Update last to opponent//
            float yDiff = transform.position.y - col.transform.position.y; //Calcualte vertical difference
            rb.linearVelocity = new Vector2(-Mathf.Abs(rb.linearVelocity.x), rb.linearVelocity.y + yDiff * 0.1f).normalized * speed; //Ball bounced to left, adjusting speed and postion//
        }
    }

    public void StopBallInstantly() //Gameplay Stops Ball gameplay//
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; //Stops linear movements//
            rb.angularVelocity = 0f; //Stops rotation//
            rb.isKinematic = true; // Freeze ball = no affects//
        }
        this.enabled = false;
    }
}
