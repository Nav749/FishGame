using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;

    private static AudioManager instance;
    public static AudioManager Instance => instance;

    private float masterVol;
    [SerializeField] private AudioMixer mixer;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        mixer.GetFloat("MasterVol", out masterVol);
    }

    public void LoadLevelComplete()
    {
        if (LevelManager.Instance)
        {
            AudioClip music = LevelManager.Instance.LevelMusic;

            if (music)
            {
                musicSource.clip = music;
                musicSource.loop = true;
                musicSource.spatialBlend = 0f;
                musicSource.Play();
            }
            FadeIn();
        }
    }

    public void LoadLevelComplete(AudioClip clip)
    {
        AudioClip music = clip;

        if (music)
        {
            musicSource.clip = music;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.Play();
        }
        FadeIn();
    }

    public void FadeIn()
    {
        StartCoroutine(LerpVol(-80f, masterVol, 1f));
    }

    public IEnumerator FadeOut()
    {
        yield return StartCoroutine(LerpVol(masterVol, -80f, 1f));
    }

    private IEnumerator LerpVol(float startVol, float endVol, float duration)
    {
        float currentVol = startVol;
        float currentTime = 0f;

        while(currentTime < duration)
        {
            currentTime += Time.deltaTime;
            currentTime = Mathf.Clamp(currentTime, 0f, duration);

            currentVol = Mathf.Lerp(startVol, endVol, currentTime / duration);

            mixer.SetFloat("MasterVol", currentVol);
            
            yield return null;
        }
    }

    
}
