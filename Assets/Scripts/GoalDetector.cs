using UnityEngine;

public class GoalDetector : MonoBehaviour
{
    public ScoreMan scoreMan;           // Score Manager//
    public LivesMan livesMan;           // Lives Manager//
    public BallController ballController; //Ball reset//

    private bool hasScored = false;  //Tracks whether a point has been scored//

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Handle collisions with ball and ignore a score if already counted//
        if (!collision.CompareTag("Ball") || hasScored)
            return;
        hasScored = true;

        // Player Goal//
        if (gameObject.CompareTag("PlayerGoal"))
        { 
            scoreMan.PlayerScores();     // Add points to player's score//     
            livesMan?.LoseLife(false);    //Reduce life for opponent = player scores//
            Debug.Log("PLAYER SCORED! " + scoreMan.playerScore + "-" + scoreMan.opponentScore); // Print current score to console when player scores//

        }
        // Opponent Goal//
        else if (gameObject.CompareTag("OpponentGoal"))
        {
            scoreMan.OpponentScores();    //Add points to opponent's score//   
            livesMan?.LoseLife(true);       //Reduce life for player = player scores// 
            Debug.Log("OPPONENT SCORED! " + scoreMan.playerScore + "-" + scoreMan.opponentScore); // Print current score to console when opponent scores//
        }

        // Stop ball instantly if game is over
        if (ballController != null)
        {
            if (scoreMan.IsGameOver()) //Check if game ended//
            {
                Rigidbody2D rb = ballController.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero; //Stops movement//
                    rb.angularVelocity = 0f; //Stops rotation//
                    rb.isKinematic = true; //Not affecting physics//
                }
                ballController.enabled = false; // Prevent further movement//
                Debug.Log("Ball stopped instantly after 3 goals!"); //Print message indicating ball been stopped//
            }
            else
            {
                //Reset hasScored when the ball leaves the goal//
                ballController.ResetBall();
                 hasScored = false;
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
            hasScored = false;
         // Reset scoring flag when  ball leaves goal area//
         //Allows goal trigger to detect next score//
    }
}
