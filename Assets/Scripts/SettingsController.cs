using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class SettingsController : MonoBehaviour
{
    [Header("UI Elements")]
    public Slider gameAudioSlider;

    public Slider musicAudioSlider;
    
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void setGameAudio(float value)
    {
        PlayerPrefs.SetFloat("GameAudio", value);
    }

    public void setMusicAudio(float value)
    {
        PlayerPrefs.SetFloat("MusicAudio", value);
    }
}
