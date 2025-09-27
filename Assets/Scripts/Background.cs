using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Background : MonoBehaviour
{
    public Sprite[] backgroundSprites;
    SpriteRenderer spriteRenderer;
    private int counter;
    public GameObject timeDisplay;
    public Sprite[] buttonImages;
    public TMP_Dropdown dropDown;
    public Gametime currentTime;

    public enum Gametime 
    { 
        Day,
        Dusk,
        Evening
    }

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateBackground();
        //Call UpdateBackground everyhour
        InvokeRepeating("UpdateBackground", 0, 3600f);
    }
           
    void UpdateBackground()
    {
        System.DateTime currentTime = System.DateTime.Now;
        int hour = currentTime.Hour; 

        if(hour >= 4 && hour < 19)
        {
            ChangeToDay();
        }else if(hour >= 19 && hour < 21)
        {
            ChangeToDusk();
        }
        else
        {
            ChangeToEvening();
        }
    }


    //Placeholder function to cycle through the background for alpha
    public void ChangeTime()
    {
        if (counter == 0)
        {
            ChangeToDusk();
        }
        else if (counter == 1)
        {
            ChangeToEvening();
        }
        else
        {
            ChangeToDay();
        }
    }

    public void ChangeToDay()
    {
        spriteRenderer.sprite = backgroundSprites[(int)Gametime.Day];
        UnityEngine.UI.Image buttonImage =timeDisplay.GetComponent<UnityEngine.UI.Image>();
        buttonImage.sprite = buttonImages[(int)Gametime.Day];
        MusicManager.instance.SwitchMusicToDay();
        dropDown.value = 0;
        counter = 0;
        currentTime = Gametime.Day;
    }

    public void ChangeToDusk()
    {
        spriteRenderer.sprite = backgroundSprites[(int)Gametime.Dusk];
        UnityEngine.UI.Image buttonImage = timeDisplay.GetComponent<UnityEngine.UI.Image>();
        buttonImage.sprite = buttonImages[(int)Gametime.Dusk];
        MusicManager.instance.SwitchMusicToDusk();
        dropDown.value = 1;
        counter = 1;
        currentTime = Gametime.Dusk;
    }

    public void ChangeToEvening()
    {
        spriteRenderer.sprite = backgroundSprites[(int)Gametime.Evening];
        UnityEngine.UI.Image buttonImage = timeDisplay.GetComponent<UnityEngine.UI.Image>();
        buttonImage.sprite = buttonImages[(int)Gametime.Evening];
        MusicManager.instance.SwitchMusicToNight();
        dropDown.value = 2;
        counter = 2;
        currentTime = Gametime.Evening;
    }
}
