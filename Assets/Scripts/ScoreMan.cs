using UnityEngine;
using TMPro;

public class ScoreMan : MonoBehaviour //Score Manager//
{
   //Score Settings//
    public int playerScore = 0; //Player's current score//
    public int opponentScore = 0; //Opponent's current score//
    public int maxScore = 3; //First 3 goals wins//
    
    //UI Text Settings//
    public TextMeshProUGUI playerText; //UI text display player's score// 
    public TextMeshProUGUI opponentText; //UI text display opponent's score// 

    private bool gameEnded = false; //Tracks the game being ended//

    void Start()
    {
        if (playerText == null)
            playerText = GameObject.Find("PlayerScoreText")?.GetComponent<TextMeshProUGUI>();  // Find and assign player's score text if not set//
        if (opponentText == null)
            opponentText = GameObject.Find("OpponentScoreText")?.GetComponent<TextMeshProUGUI>();  //Find and assign opponent's score text if not set//
        UpdateUI(); // Update the UI to show the current scores//
    }

    public void PlayerScores() //Player Score Method//
    {
        if (gameEnded) return;
        playerScore++; // Increase player's score//
        UpdateUI(); //Update score display on UI//
        Debug.Log($"PLAYER GOAL! {playerScore}-{opponentScore}"); //Current score printed to console//

        CheckStopGame(); //Checks the game should end after goal//
    }

    public void OpponentScores() //Opponent Score Method//
    {
        if (gameEnded) return;
        opponentScore++; // Increase opponent's score//
        UpdateUI(); //Update score display on UI//
        Debug.Log($"OPPONENT GOAL! {playerScore}-{opponentScore}"); //Current score printed to console//

        CheckStopGame(); //Checks the game should end after goal//
    }

    private void UpdateUI()
    {
        if (playerText) playerText.text = playerScore.ToString(); //Update player's score text if assigned//
        if (opponentText) opponentText.text = opponentScore.ToString(); // Update opponent's score text if assigned
    }

    private void CheckStopGame() //Stop Game Method//
    {
        // Stop  game only if player or opponent reaches first 3 goals//
        if (!gameEnded && (playerScore >= maxScore || opponentScore >= maxScore))
        {
            EndGame(); //Game Ends//
        }
    }

    private void EndGame() //End Game Method//
    {
        gameEnded = true; //Mark game ended//
        Debug.Log($"Game Over! Final Score: {playerScore}-{opponentScore}"); //Final score being printed//

        // Stop all balls immediately//
        BallController[] allBalls = FindObjectsOfType<BallController>(); // Get balls active in scene//
    
        foreach (BallController ball in allBalls) // Loop through each ball found and stops them//
        {
            ball.StopBallInstantly(); //Calls BallController to freeze balls//
        }

        AudioSource[] allAudioSources = FindObjectsOfType<AudioSource>(); //Get audio sources currently active in scene//
        foreach (AudioSource audio in allAudioSources) //Stop each audio source//
        {
            audio.Stop(); //Audio stops//
        }

        Debug.Log("Game Over – Balls and audio stopped!"); // Print message indicating game ended and everything stopped//
    }

    public bool IsGameOver() => gameEnded; // Check if game has ended//
}
