using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Pause : MonoBehaviour
{
    [SerializeField] public GameObject pause;
    public void PauseMenu()
    {
        pause.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Resume()
    {
        pause.SetActive(false);
        Time.timeScale = 1f;
    }
    public void Home()
    {
       
        Time.timeScale = 1f;
        SceneManager.LoadScene("HomePage");

    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GamePlay");

    }
}
