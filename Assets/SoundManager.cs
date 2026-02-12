using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{

    void Start()
    {
        ChangeMusic(menuMusic);
        SetMusicVolume(0.5f); 
        SetSFXVolume(0.5f);
    }

    public static SoundManager instance;
    public AudioMixer mainMixer;

    [Header("Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music Clips")]
    public AudioClip menuMusic;
    public AudioClip levelMusic;

    [Header("SFX Clips")]
    public AudioClip shootSound;
    public AudioClip jumpSound;
    public AudioClip walkSound;
    public AudioClip playerDeathSound;
    public AudioClip buttonClickSound;
    public AudioClip enemyDeathSound;
    public AudioClip bonusSound;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Чтобы музыка не обрывалась при смене сцен
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Метод для проигрывания звуков эффектов
    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        // Если это звук шага, и он УЖЕ играет прямо сейчас — не запускаем его снова!
        if (clip == walkSound && sfxSource.isPlaying && sfxSource.clip == walkSound)
        {
            return;
        }

        // Если это не шаг или шаг уже доиграл — запускаем
        sfxSource.PlayOneShot(clip);
    }

    // Метод для смены музыки (меню/уровень)
    public void ChangeMusic(AudioClip newMusic)
    {
        if (musicSource.clip == newMusic) return;
        musicSource.clip = newMusic;
        musicSource.Play();
    }

    public void SetMusicVolume(float volume)
    {
        mainMixer.SetFloat("MusicVol", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20);
        PlayerPrefs.SetFloat("MusicVol", volume); // Сохраняем число
    }

    public void SetSFXVolume(float volume)
    {
        mainMixer.SetFloat("SFXVol", Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20);
        PlayerPrefs.SetFloat("SFXVol", volume); // Сохраняем число
    }
}