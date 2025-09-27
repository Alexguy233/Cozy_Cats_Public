using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ZoomPanel : MonoBehaviour
{
    public Image image;
    // Start is called before the first frame update
    void Start()
    {
        if(image == null)
        {
            image = GetComponent<Image>();
        }
    }
    // Update is called once per frame
    private void Update()
    {
        if (gameObject.activeInHierarchy && Input.GetMouseButtonDown(0))
        {
            gameObject.SetActive(false);
        }
    }

    public void SetImage(PictureFrame picture)
    {
        image.sprite = picture.photo.image.sprite;
    }
}
