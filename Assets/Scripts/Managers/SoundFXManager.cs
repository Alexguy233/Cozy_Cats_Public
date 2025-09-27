using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager instance;

    [SerializeField] private AudioSource soundFXObject;
    private AudioSource dialogueAudioSource;

    #region Singleton
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }
    #endregion


    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        //Spawn Gameobject
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        //Assign the audioClip 
        audioSource.clip = audioClip;

        //Assign volume 
        audioSource.volume = volume;

        //Play Sound
        audioSource.Play();

        //Get length of Sound FX Clip 
        float clipLength = audioSource.clip.length;

        //Destroy the ckiop after it is done playing
        Destroy(audioSource.gameObject, clipLength);
    }

    public void PlaySoundFXClipAtZero(AudioClip audioClip,  float volume)
    {
        //Spawn Gameobject
        AudioSource audioSource = Instantiate(soundFXObject, Vector3.zero, Quaternion.identity);

        //Assign the audioClip 
        audioSource.clip = audioClip;

        //Assign volume 
        audioSource.volume = volume;

        //Play Sound
        audioSource.Play();

        //Get length of Sound FX Clip 
        float clipLength = audioSource.clip.length;

        //Destroy the ckiop after it is done playing
        Destroy(audioSource.gameObject, clipLength);
    }

    public AudioSource PlayWithoutDestroy(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        //Spawn Gameobject
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        //Assign the audioClip 
        audioSource.clip = audioClip;

        //Assign volume 
        audioSource.volume = volume;

        audioSource.loop = true;

        //Play Sound
        audioSource.Play();

        float clipLength = audioSource.clip.length;

        return audioSource;
    }

    public void PlayDialogueSound(AudioClip clip, Transform position, float volume = 1f)
    {
        if (clip == null) return;

        // Stop the existing dialogue audio if still playing
        if (dialogueAudioSource != null && dialogueAudioSource.isPlaying)
        {
            dialogueAudioSource.Stop();
            Destroy(dialogueAudioSource.gameObject);
        }

        // Instantiate a new AudioSource specifically for dialogue sounds
        dialogueAudioSource = Instantiate(soundFXObject, position.position, Quaternion.identity);
        dialogueAudioSource.clip = clip;
        dialogueAudioSource.volume = volume;
        dialogueAudioSource.Play();

        // Destroy the AudioSource after the clip has finished
        Destroy(dialogueAudioSource.gameObject, clip.length);
    }

    //Stop the dialogue sound, when activities selected
    public void StopDialogueSound()
    {
        if(dialogueAudioSource != null && dialogueAudioSource.isPlaying)
        {
            dialogueAudioSource.Stop();
            Destroy(dialogueAudioSource.gameObject);
            dialogueAudioSource= null;
        }
    }
}
