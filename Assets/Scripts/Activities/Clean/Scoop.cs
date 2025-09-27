using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scoop : MonoBehaviour
{

    public GameObject head;
    public GameObject handle;

    public AudioClip scoopClip;

    private bool isDragging = false;
    private Vector3 mousePos;
    private BoxCollider2D handleCollider;
    private BoxCollider2D headCollider;

    // Start is called before the first frame update
    void Start()
    {
        // Update the cursor to hand/petting style
        //CursorManager.instance.UpdateCursor();
        handleCollider = handle.GetComponent<BoxCollider2D>();
        headCollider = head.GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleMouseInput();
        if (isDragging)
        {
            MoveScoopPos();
        }
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (IsOnScoop(mousePos))
            {
                isDragging = true;
            }
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }
    
    private bool IsOnScoop(Vector2 mousePosition)
    {
        //Check if mouse is within the burhs
        return handleCollider.OverlapPoint(mousePosition);
    }

    private void MoveScoopPos()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.y = mousePos.y + 1f;
        mousePos.z = 0;
        gameObject.transform.position = mousePos;
    }


    //Attached the trash to scoop head
    public void PickUpTrash(GameObject trash)
    {
        SoundFXManager.instance.PlaySoundFXClip(scoopClip, transform, 1f);
        trash.transform.SetParent(transform);

        //Set the new child location
        trash.transform.localPosition = new Vector3(0, -0.2f, 0);
    }

}
