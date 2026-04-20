using UnityEngine;
using UnityEngine.UI; // ќб€зательно дл€ работы с текстом

public class UIManager : MonoBehaviour
{
    public Text scoreText; // —юда перетащишь свой ScoreText
    private int score = 0;

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Coins: " + score;
    }
    public void ShowWinText()
    {
        scoreText.text = "Victory!";
    }
}