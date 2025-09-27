using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class draggeable : MonoBehaviour
{
    Vector2 difference = Vector2.zero;
    float scale = .3f;
    private void OnMouseDown()
    {
        difference = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - (Vector2)transform.position;
        if (transform.localScale.x != 0.3f)
        {
            scale = transform.localScale.x;
            transform.localScale = new Vector2(.3f, .3f);
        }
    }

    private void OnMouseDrag()
    {
        transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Input.mousePosition) - difference;
        this.GetComponent<Animator>().Play("liftingUp");
        Cursor.visible = false;

    }

    private void OnMouseUp()
    {
        this.GetComponent<Animator>().Play("Idle");
        Cursor.visible = true;
        transform.localScale = new Vector2(scale, scale);
    }
}
