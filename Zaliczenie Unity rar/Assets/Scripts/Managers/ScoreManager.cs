using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;


    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject winPanel;

    private int scoreToWin = 30;
    private int scoreAmount;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if(scoreAmount >= scoreToWin)
        {
            winPanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }

    public void OnRestartGame()
    {
        SceneManager.LoadScene(2);
    }

    public void AddScore()
    {
        scoreAmount++;

        scoreText.text = scoreAmount.ToString();
    }

    public void DockScore()
    {
        scoreAmount--;
        scoreText.text = scoreAmount.ToString();
    }

}
