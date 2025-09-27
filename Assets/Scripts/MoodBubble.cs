
using UnityEngine;

public class MoodBubble : MonoBehaviour
{
    public Sprite[] sprites;
    public GameObject icon;
    public GameObject bubble;
    private int currentMood;

    private Sprite sprite;


    private void Start()
    {
        if(icon != null)
        {
            sprite = icon.GetComponent<SpriteRenderer>().sprite;
        }
    }


    //Change the current displayed mood, index matches with the CatMood enum
    public void ChangeCurrentMood(int currentMood)
    {
        sprite = icon.GetComponent<SpriteRenderer>().sprite = sprites[currentMood];
    }

    //Hide Bubble and icon
    public void HideCurrentMood()
    {
        icon.SetActive(false);
        bubble.SetActive(false);
    }

    //Display Bubble and icon
    public void DisplayCurrentMood()
    {
        icon.SetActive(true);
        bubble.SetActive(true);
    }

}
