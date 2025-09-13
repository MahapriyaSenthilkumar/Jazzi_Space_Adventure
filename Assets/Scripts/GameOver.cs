
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class GameOver : MonoBehaviour
{

    public GameObject GameOverPanel;
    public UnityEvent OnGameOver;
    public void TriggerGameOver()
    {
        OnGameOver.Invoke();
    }

    // Update is called once per frame
    void Update()
    {

        if (GameObject.FindGameObjectWithTag("Space_Ship") == null)
        {
            GameOverPanel.SetActive(true);
           

                // Trigger game over event
                FindObjectOfType<GameOver>().TriggerGameOver();
            

        }
        
    }
   
   


    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }


    public void Home()
    {
        SceneManager.LoadScene("HomePage");
    }
}
