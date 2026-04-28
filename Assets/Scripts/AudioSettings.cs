using UnityEngine;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public Slider sliderMaster;
    public Slider sliderMusic;

    private void Start()
    {
        sliderMaster.value = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        sliderMusic.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);

        sliderMaster.onValueChanged.AddListener(GameManager.Instance.SetMasterVolume);
        sliderMusic.onValueChanged.AddListener(GameManager.Instance.SetMusicVolume);
    }
}
