using UnityEngine;
using UnityEngine.UI;
public class SliderX : MonoBehaviour
{


    public Slider MusicVolumeSlider;
    public Slider SFXVolumeSlider;

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource[] sfxSources;

    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";

    private void Start()
    {

        float musicVolume = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfxVolume = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        MusicVolumeSlider.value = musicVolume;
        SFXVolumeSlider.value = sfxVolume;

        musicSource.volume = musicVolume;

        foreach (AudioSource source in sfxSources)
        {
            source.volume = sfxVolume;
        }
    }
    public void ChangeMusicVolume()
    {
        float volume = MusicVolumeSlider.value;

        musicSource.volume = volume;

        PlayerPrefs.SetFloat(MUSIC_KEY, volume);
        PlayerPrefs.Save();
    }
    public void ChangeSFXVolume()
    {
        float volume = SFXVolumeSlider.value;

        foreach (AudioSource source in sfxSources)
        {
            source.volume = volume;
        }

        PlayerPrefs.SetFloat(SFX_KEY, volume);
        PlayerPrefs.Save();
    }
}
