using System.Collections.Generic;
using UnityEngine;

public class AlbumMenu : MonoBehaviour
{
    public List<GameObject> pages;
    public List<PictureFrame> frames;
    public GameObject rightArrow;
    public GameObject leftArrow;
    public GameObject zoomPanel;
    private int currentIndex = 0;

    private void Start()
    {
        //Initialize the pages
        pages[0].SetActive(true);
        leftArrow.SetActive(false);
        //Disable if there is only one page
        if(pages.Count == 1)
        {
            rightArrow.SetActive(false);
        }
    }

    public void Subscribe(PictureFrame frame)
    {
        if(frames == null)
        {
            frames = new List<PictureFrame>();
        }
        frames.Add(frame);
    }


    public void GoToNextPage()
    {
        if (currentIndex != pages.Count - 1)
        {
            pages[currentIndex].SetActive(false);
            currentIndex++;
            pages[currentIndex].SetActive(true);
            leftArrow.SetActive(true);
            if(currentIndex == pages.Count - 1)
            {
                rightArrow.SetActive(false);
            }
        }
    }

    public void GoToPreviousPage()
    {
        if (currentIndex != 0)
        {
            pages[currentIndex].SetActive(false);
            currentIndex--;
            pages[currentIndex].SetActive(true);
            rightArrow.SetActive(true);
            if (currentIndex == 0)
            {
                leftArrow.SetActive(false);
            }
        }
    }

    public void DisplayZoomPhoto(PictureFrame picture)
    {
        zoomPanel.SetActive(true);
        zoomPanel.GetComponent<ZoomPanel>().SetImage(picture);
    }

    public void HideZoomPhoto(PictureFrame picture)
    {
        zoomPanel.SetActive(false);
    }

    
}
