using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class MainMenu : MonoBehaviour
{
    public GameObject splash;
    public GameObject bg;
    public GameObject story1;
    public GameObject story2;
    public GameObject controls;
    public GameObject prompt;

    public void Start()
    {
        FindObjectOfType<AudioManager>().Play("BGMMenu");
    }
    public void PlayGame()
    {
        splash.SetActive(false);
        bg.SetActive(true);
        prompt.SetActive(true);
        FindObjectOfType<AudioManager>().Play("Click");
    }

    public void YesButton()
    {
        prompt.SetActive(false);
        story1.SetActive(true);
        FindObjectOfType<AudioManager>().Play("Click");
    }
    
    public  void NoButton()
    {
        FindObjectOfType<AudioManager>().Play("Click");
        ThirdNext();
    }
    
    public void FirstNext()
    {
        story1.SetActive(false);
        story2.SetActive(true);
        FindObjectOfType<AudioManager>().Play("Click");
    }
    
    public void SecondNext()
    {
        story2.SetActive(false);
        controls.SetActive(true);
        FindObjectOfType<AudioManager>().Play("Click");
    }
    
    public void ThirdNext()
    {
        FindObjectOfType<AudioManager>().Play("Click");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
