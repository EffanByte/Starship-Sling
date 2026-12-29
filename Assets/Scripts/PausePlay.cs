using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using UnityEngine.SocialPlatforms.Impl;

public class PausePlay : MonoBehaviour
{
    public GameObject pausepanel;
    public GameObject gameover;
    public TextMeshProUGUI finalScoreText;

    public UnityEvent GamePaused;
    public UnityEvent GameResumed;
    public UnityEvent GameOverFreeze;

    public void PauseGame()
    {
        FindObjectOfType<AudioManager>().Play("Click");
        pausepanel.SetActive(true);
        Time.timeScale = 0;
        GamePaused.Invoke();
    }
    
    public void ContinueGame()
    {
        FindObjectOfType<AudioManager>().Play("Click");
        pausepanel.SetActive(false);
        Time.timeScale = 1;
        GameResumed.Invoke();
    }

    public void QuitGame()
    {
        FindObjectOfType<AudioManager>().Play("Click");
        Time.timeScale = 1;
        GameResumed.Invoke();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public void GameOver(int finalScore)
    {
        gameover.SetActive(true);
        FindObjectOfType<AudioManager>().Play("GameOver");
        Time.timeScale = 0;
        finalScoreText.text = finalScore.ToString();
        GamePaused.Invoke();
        GameOverFreeze.Invoke();
    }

    public void RestartGame()
    {
        FindObjectOfType<AudioManager>().Play("Click");
        gameover.SetActive(false);
        Time.timeScale = 1;
        GameResumed.Invoke();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
