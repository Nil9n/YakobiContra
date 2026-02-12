using UnityEngine;
using UnityEngine.SceneManagement; 

public class MenuManager : MonoBehaviour
{
    public GameObject settingsPanel;
    public void OpenSettings()
    {
        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.buttonClickSound);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.buttonClickSound);
        settingsPanel.SetActive(false);
    }
    public void PlayGame()
    {

        if (SoundManager.instance != null) SoundManager.instance.PlaySFX(SoundManager.instance.buttonClickSound);

        if (SoundManager.instance != null)
        {
            SoundManager.instance.ChangeMusic(SoundManager.instance.levelMusic);
        }

        SceneManager.LoadScene(1);
    }

    public void ExitGame()
    {
        Application.Quit();

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif

        Debug.Log("Выход из игры");


    }
}