using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PLayerSounds : MonoBehaviour
{
    [SerializeField] AudioSource swordSource, deathSource;
    [SerializeField] AudioClip[] swordClips;
    [SerializeField] AudioClip deathClip;

    public void PlaySword()
    {
        swordSource.clip = swordClips[Random.Range(0, swordClips.Length)];
        swordSource.Play();
    }

    public void PlayDeath()
    {
        deathSource.clip = deathClip;
        deathSource.pitch = Random.Range(0.9f, 1.1f);
        deathSource.Play();
    }

    public void GameReset()
    {
        deathSource.Stop();
        swordSource.Stop();
    }
}
