using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movable : MonoBehaviour
{
    private Vector2 mousePos;
    private bool isDragging = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // UpdVeate is called once per frame
    void Update()
    {
        HandleMouseInput();
        if (isDragging)
        {
            MoveObject();
        }
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (IsOnObject(mousePos))
            {
                isDragging = true;
            }
        }else if(Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    private bool IsOnObject(Vector2 mousePos)
    {
        Collider2D collider = GetComponent<Collider2D>();
        return collider.OverlapPoint(mousePos);
    }

    private void MoveObject()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        gameObject.transform.position = mousePos;
    }
}
