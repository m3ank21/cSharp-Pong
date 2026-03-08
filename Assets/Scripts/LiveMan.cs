using UnityEngine;
using TMPro; 

public class LivesMan : MonoBehaviour //Live Manager//
{
    public int playerLives = 3; //Live of player paddle//
    public int opponentLives = 3; //Live of opponent paddle//

    public TMP_Text playerLivesText;   // Player Live Text//
    public TMP_Text opponentLivesText; //Opponent Live Text//

    void Start()
    {
        UpdateLivesUI();  // Initialise UI showing current number of lives at start//
    }

    public void LoseLife(bool playerHit) //Life reduced//
    {
        if (playerHit) playerLives--;   // If player hit, reduce  lives //
        else opponentLives--; //Else reduce opponent's lives//


        UpdateLivesUI();  // Update UI to show new lives count//
        CheckGameOver(); //Check if game ended after losing life//
    }

    void UpdateLivesUI() //Update lives//
    {
        playerLivesText.text = "♥ x" + playerLives; //Update UI text show  player's remaining lives//

        opponentLivesText.text = "♥ x" + opponentLives; //Update  UI text show opponent's remaining lives//
    }

    void CheckGameOver() //Game Over Method//
    {
        if(playerLives <= 0) Debug.Log("Opponent Wins!"); // If the player no lives left = opponent wins//
        if(opponentLives <= 0) Debug.Log("Player Wins!"); // If opponent no lives left = player wins//
    }
}
