using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class CircularMovement : MonoBehaviour
{
    public float speed = 5f;
    public GameObject centerObject;

    //public float radius = 2f;
    private float angle = 0f;
    public bool clockwise = true;
    public bool stop;
    private Vector3 centerPoint;
    //Handle the Ellipse movement
    
    public float xRadius = 5f;
    public float yRadius = 2f;


    void Start()
    {
        centerPoint = centerObject.transform.position;
        stop = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!stop)
        { 
            float x = Mathf.Cos(angle) * xRadius + centerPoint.x;
            float y = Mathf.Sin(angle) * yRadius + centerPoint.y;
            transform.position = new Vector3(x, y, 0);

            if (clockwise)
            {
                angle -= speed * Time.deltaTime;
            }
            else
            {
                angle += speed * Time.deltaTime;
            }

            //Calculate the direction
            Vector3 directionToCenter = centerPoint - transform.position;

            //Rotate the capusule
            float angleToCenter = Mathf.Atan2(directionToCenter.y, directionToCenter.x) * Mathf.Rad2Deg - 90;
            transform.rotation = Quaternion.Euler(0, 0, angleToCenter);
        }
    }

    public void SwitchRotation()
    {
        clockwise = !clockwise;
    }

    public void StopMovement()
    {
        stop = true;
    }

    public void StartMovement()
    {
        stop = false;
    }
}
