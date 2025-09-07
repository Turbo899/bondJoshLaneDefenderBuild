using JetBrains.Annotations;
using TMPro;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private int lives;
    private int score;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private TMP_Text scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lives = 3;
        score = 0;
    }

    public void IncreaseScore()
    {
        score += 10;
    }

    public void DecreaseLives()
    {
        if (lives > 0)
        {
            lives -= 1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        livesText.text = "Lives: " + lives;
        scoreText.text = "Score: " + score;

        if (lives == 0)
        {
            Time.timeScale = 0;
        }
    }
}