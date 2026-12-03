using UnityEngine;
using UnityEngine.SceneManagement;


public class FinishLine : MonoBehaviour
{
    public TimerManager timerHud;
    public GameObject skier;
    public GameObject gameOverPanel;
    private PlayerControls playerControls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == skier)
        {
            // Stop player movement on collision
            playerControls.inputEnabled = false;

            // Call StopTimer() function from timerScript
            timerHud.StopTimer();

            // Invoke a method with a delay
            gameOverPanel.SetActive(true);
            Invoke("LoadNextScene", 5f); // Change 5f to your desired delay
        }
    }

    void LoadNextScene()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextScene >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(0);
        }
        else
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}