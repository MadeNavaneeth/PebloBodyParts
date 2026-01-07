using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("SFX Clips")]
    public AudioClip correctClip;
    public AudioClip wrongClip;
    public AudioClip completeClip;

    [Header("Star SFX")]
    public AudioClip starPopClip;


    [Range(0f, 1f)]
    public float volume = 1f;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        volume = PlayerPrefs.GetFloat("Volume", 1f);
        ApplyVolume();
    }

    void ApplyVolume()
    {
        if (musicSource != null)
            musicSource.volume = volume * 0.6f;
        if (sfxSource != null)
            sfxSource.volume = volume;
    }



    public void PlayCorrect()
    {
        if (sfxSource != null) sfxSource.PlayOneShot(correctClip);
    }

    public void PlayWrong()
    {
        if (sfxSource != null) sfxSource.PlayOneShot(wrongClip);
    }

    public void PlayComplete()
    {
        if (sfxSource != null) sfxSource.PlayOneShot(completeClip);
    }



    public void SetVolume(bool isOn)
    {
        volume = isOn ? 1f : 0f;
        PlayerPrefs.SetFloat("Volume", volume);
        ApplyVolume();
    }

    public void PlayStarPop()
    {
        if (starPopClip != null && sfxSource != null)
            sfxSource.PlayOneShot(starPopClip);
    }


    public bool IsVolumeOn()
    {
        return volume > 0f;
    }
}
