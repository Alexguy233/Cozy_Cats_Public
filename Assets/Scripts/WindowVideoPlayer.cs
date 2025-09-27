using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;

public class WindowVideoPlayer : MonoBehaviour, IPointerClickHandler
{
    public VideoPlayer player;


    //Event Methods
    public void OnPointerClick(PointerEventData eventData)
    {
            player.Stop();
            gameObject.SetActive(false);
    }

}
