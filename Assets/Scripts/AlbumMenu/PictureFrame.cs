using UnityEngine;
using UnityEngine.EventSystems;

public class PictureFrame : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public Photo photo;
    public AlbumMenu album;


    private float wiggleSpeed = 8f;
    private float wiggleAmount = 0.8f;
    private bool onPhoto = false;

    private Vector3 originalRotation;

    // Start is called before the first frame update
    void Start()
    {
        album.Subscribe(this);
        originalRotation = transform.localEulerAngles;
    }

    void Update()
    {
        //if Cursor is on photo play wiggle
        if (photo.isActive & onPhoto)
        {
            float angle = Mathf.Sin(Time.time * wiggleSpeed) * wiggleAmount;
            transform.localEulerAngles = originalRotation + new Vector3(0, 0, angle);
        }
    }

    public void DisplayPhoto()
    {
        if (photo != null)
        {
            photo.gameObject.SetActive(true);
        }
    }

    public void HidePhoto()
    {
        if(photo != null)
        {
            photo.gameObject.SetActive(false);
        }
    }

    //Event Methods
    public void OnPointerEnter(PointerEventData eventData)
    {
        //Implement wiggle animation
        onPhoto = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        onPhoto=false;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //Photo is not null
        if(photo != null && photo.isActive)
        {
            album.DisplayZoomPhoto(this);
        }
    }    
}
