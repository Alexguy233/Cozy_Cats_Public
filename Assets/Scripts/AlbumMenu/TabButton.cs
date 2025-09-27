using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Image))]
public class TagButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    public TabGroup tabGroup;

    public Image background;

    //Event Methods
    public void OnPointerClick(PointerEventData eventData)
    {
        tabGroup.OnTabSelected(this); 
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        tabGroup.OnTabEnter(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tabGroup.OnTabExit(this);
    }



    // Start is called before the first frame update
    void Start()
    {
        background = GetComponent<Image>();
        //Add to TabGroup
        tabGroup.Subscribe(this);
    }

    public void Select()
    {
        //Implement FlipAnimation or Sound
    }

    public void Deselect()
    {

    }


}
