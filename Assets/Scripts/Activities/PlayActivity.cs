using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using JetBrains.Annotations;

public class PlayActivity : MonoBehaviour
{
    //Toy1
    public GameObject cat;
    public GameObject catPaw;
    public GameObject target;
    public Transform prefabTransform;
    public Button backButton;
    public Button playButton;
    public TMP_Text playButtonText;
    public ActionSlot rug;
    public PlayMeter playMeter;
    

    public Cat catScript;
    private CircularMovement targetMovement;
    public bool isPlaying = false;

    public AudioClip spinSoundClip;
    public AudioSource spinningSound;

    




    // Start is called before the first frame update
    void Start()
    {
        // Update the cursor to hand/petting style
        CursorManager.instance.UpdateCursor();
        SpawnCat();
        targetMovement = target.GetComponent<CircularMovement>();
        rug.DisableAction();

    }


    private void SpawnCat()
    {
        cat = Instantiate(GameManager.instance.GetCurrentCat(), prefabTransform);
        catScript = cat.GetComponent<Cat>();
        if (cat != null)
        {
            catScript = cat.GetComponent<Cat>();
        }
        else
        {
            Debug.Log("cat not selected");
        }
    }


    public void StartRestartGame()
    {
        if(isPlaying)
        {
            StopGame();
        }
        else
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        //Move the cat back to initial position 
        cat.transform.position = prefabTransform.position;
        catScript.Idle();
        catScript.emote.StopAnimation();


        targetMovement.StartMovement();
        playMeter.StartMeter();
        spinningSound = SoundFXManager.instance.PlayWithoutDestroy(spinSoundClip, transform, 1f);
        isPlaying = true;
        playButton.interactable = false;
        playButtonText.text = " ";
        StartCoroutine(EnablePlayButton(2));
        
    }

    public void StopGame()
    {
        targetMovement.StopMovement();
        bool didHit = playMeter.hitTarget();
        
        catPaw.GetComponent<CatPaw>().Paw(target.gameObject.transform.position,didHit);

        if (didHit)
        {
            GameManager.instance.CompleteActivity(GameManager.Activity.Play);
        }

        if (spinningSound != null)
        {
            Destroy(spinningSound.gameObject);
        }
        isPlaying = false;
        playButton.interactable = true;
        playButtonText.text = "Restart";
       
    }

    IEnumerator EnablePlayButton(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        playButtonText.text = "Stop";
        playButton.interactable = true;
    }


    public void UpdateCursor()
    {
        CursorManager.instance.UpdateCursor();
    }

    public void BackToMain(string sceneName)
    {
        if (spinningSound != null)
        {
            Destroy(spinningSound.gameObject);
        }
        isPlaying = false;
        GameManager.instance.BackToMain(sceneName);
    }

    public void ResetScene()
    {
        if (spinningSound != null)
        {
            Destroy(spinningSound.gameObject);
        }
        isPlaying = false;
    }

}
