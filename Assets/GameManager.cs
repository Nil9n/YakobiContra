using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameOverUI;

    public void EndGame()
    {
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
            Time.timeScale = 0f;        
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;

        // Переключаем на музыку меню
        if (SoundManager.instance != null)
        {
            SoundManager.instance.ChangeMusic(SoundManager.instance.menuMusic);
        }

        SceneManager.LoadScene(0);
    }
}