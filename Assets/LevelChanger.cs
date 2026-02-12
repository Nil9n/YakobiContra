using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelChanger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            int enemiesLeft = GameObject.FindGameObjectsWithTag("Enemy").Length;
            int bossesLeft = GameObject.FindGameObjectsWithTag("Boss").Length;

            if (enemiesLeft + bossesLeft == 0)
            {
                int nextLevelIndex = SceneManager.GetActiveScene().buildIndex + 1;

                if (nextLevelIndex < SceneManager.sceneCountInBuildSettings)
                {
                    SceneManager.LoadScene(nextLevelIndex);
                }
                else
                {
                    Debug.Log("Это был последний уровень! Добавь сцену победы в Build Settings.");
                }
            }
            else
            {
                Debug.Log("Убей всех врагов! Осталось: " + (enemiesLeft + bossesLeft));
            }
        }
    }
}