using UnityEngine;

// Keeps the score and prints it in the Console.
public class PlayerScore : MonoBehaviour
{
    int score;

    public void Add(int points)
    {
        score += points;
        Debug.Log("Score: " + score);
    }
}
