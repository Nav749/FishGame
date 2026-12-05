using UnityEngine;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    public void SetupAudio()
    {
        Debug.Log(AudioManager.Instance.MasterVol);
        Debug.Log(AudioManager.Instance.MusicVol);
        Debug.Log(AudioManager.Instance.SfxVol);

        masterSlider.value = AudioManager.Instance.MasterVol + 80f;
        musicSlider.value = AudioManager.Instance.MusicVol + 80f;
        sfxSlider.value = AudioManager.Instance.SfxVol + 80f;
    }

    public void SaveupAudio()
    {
        AudioManager.Instance.SetVolume(masterSlider.value - 80f, musicSlider.value - 80f, sfxSlider.value - 80f);

        Debug.Log(AudioManager.Instance.MasterVol);
        Debug.Log(AudioManager.Instance.MusicVol);
        Debug.Log(AudioManager.Instance.SfxVol);
    }
}
