using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    public AudioClip dayMusic;
    public AudioClip duskMusic;
    public AudioClip nightMusic;
    private AudioSource audioSource;

    #region Singleton
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        audioSource = GetComponent<AudioSource>();
    }
    #endregion
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchMusicToDay()
    {
        audioSource.clip = dayMusic;
        audioSource.Play();
    }

    public void SwitchMusicToDusk()
    {
        audioSource.clip = duskMusic;
        audioSource.Play();
    }

    public void SwitchMusicToNight()
    {
        audioSource.clip = nightMusic;
        audioSource.Play();
    }

    public void SwitchMusic(int index)
    {
        switch (index)
        {
            case 0:
                SwitchMusicToDay();
                break;
            case 1:
                SwitchMusicToDusk();
                break;
            case 2:
                SwitchMusicToNight();
                break;
            default:
                SwitchMusicToDay();
                break;
        }
    }
}
