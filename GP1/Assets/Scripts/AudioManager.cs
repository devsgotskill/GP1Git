using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource SFXSource;
    public AudioSource AmbienceSource;

    // these are placeholders until we decide on what needs sound
    public AudioClip gunShotSFX;
    public AudioClip bulletImpactSFX;
    public AudioClip playerDeathSFX;
    public AudioClip enemyDeathSFX;
    public AudioClip enemyAttackSFX;

    public void Awake()
    {
        Instance = this;
    }
    public void PlayOneShot(AudioClip audio)
    {
        SFXSource.PlayOneShot(audio);
    }

    public void PlayAmbience(AudioClip audio)
    {
        AmbienceSource.clip = audio;
        AmbienceSource.Play();
    }
}
