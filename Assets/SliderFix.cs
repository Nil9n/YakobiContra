using UnityEngine;
using UnityEngine.UI;

public class SliderFix : MonoBehaviour
{
    public enum VolumeType { Music, SFX }
    public VolumeType type;
    private Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();

        // Когда значение ползунка меняется, вызываем метод у SoundManager.instance
        slider.onValueChanged.AddListener(delegate { OnSliderChanged(); });

        // Устанавливаем положение ползунка при старте, чтобы не был на нуле
        if (type == VolumeType.Music)
            slider.value = PlayerPrefs.GetFloat("MusicVol", 0.75f);
        else
            slider.value = PlayerPrefs.GetFloat("SFXVol", 0.75f);
    }

    void OnSliderChanged()
    {
        if (SoundManager.instance != null)
        {
            if (type == VolumeType.Music)
                SoundManager.instance.SetMusicVolume(slider.value);
            else
                SoundManager.instance.SetSFXVolume(slider.value);
        }
    }
}