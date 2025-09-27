using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;

public class Window : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject dialogue;
    public GameObject movieCanvas;
    public Background background;
    public VideoPlayer player;
    public VideoClip[] clips;
    // Start is called before the first frame update

    public void OnClickWindow()
    {
        //Disable when dialogue is playing
        if (!dialogue.activeInHierarchy)
        {
            movieCanvas.SetActive(true);
            player.clip = getCurrentClip();
            player.Play();
        }
    }

    private VideoClip getCurrentClip()
    {
        VideoClip currentClip = null;
        switch (background.currentTime)
        {
            case Background.Gametime.Day:
                currentClip = clips[0];
                break;
            case Background.Gametime.Dusk:
                currentClip = clips[1];
                break;
            case Background.Gametime.Evening:
                currentClip = clips[2];
                break;
        }

        return currentClip;
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!dialogue.activeInHierarchy)
        {
            CursorManager.instance.ChangeToMouse("left");
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CursorManager.instance.ChangeToMouse("default");
    }
}

