using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class LaserTagActivity : MonoBehaviour
{
    public Transform prefabTransform;
    public GameObject razorPoint;
    public ActionSlot laser;
    private Vector2 mousePos;
    private Vector2 razorPos;
    private GameObject cat;
    private Cat catScript;
    
    
    public bool isOn = false;

    [SerializeField]
    private float offset;
    
    

    // Start is called before the first frame update
    void Start()
    {
        //Update the cursor to hand/petting style
        CursorManager.instance.UpdateCursor();
        SpawnCat();
        laser.DisableAction();
    }

    // Update is called once per frame
    void Update()
    {
        if(Camera.main != null) {
            HandleMouseInput();
            UpdateRazorPos();
        }
        

        if (isOn && catScript != null)
        {
            catScript.Chase(razorPos);
        }
       
    }

    private void SpawnCat()
    {
        if(cat == null)
        {
            cat = Instantiate(GameManager.instance.GetCurrentCat(), prefabTransform);
            catScript = cat.GetComponent<Cat>();
        }
        if(GameManager.instance.currentCat == GameManager.CatName.Flicker)
        {
            cat.GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            razorPoint.SetActive(true);
            isOn = true;
            catScript.SetIsOn(true);
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }
        if (Input.GetMouseButtonUp(0))
        {
            razorPoint.SetActive(false);
            isOn = false;
            catScript.SetIsOn(false);

        }
    }

    private void UpdateRazorPos()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        razorPos = new Vector2(mousePos.x + -offset, mousePos.y + offset);
        razorPoint.transform.position = razorPos;
    }


    public void UpdateCursor()
    {
        CursorManager.instance.UpdateCursor();
    }

    public void BackToMain(string sceneName)
    {
        GameManager.instance.CompleteActivity(GameManager.Activity.Play);
        GameManager.instance.BackToMain(sceneName);
        
    }


}
