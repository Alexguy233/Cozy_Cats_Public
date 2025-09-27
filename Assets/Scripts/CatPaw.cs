using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CatPaw : MonoBehaviour
{
    public GameObject catHand;
    public GameObject target;
    public PlayActivity activity;
    private float animationOffsetX = -1.32f;
    private float animationOffsetY = 1.44f;

    private Vector3 touchLocation;


    public void Paw(Vector3 location, bool hit)
    {
        if (hit)
        {
            touchLocation = new Vector3(location.x += animationOffsetX, location.y += animationOffsetY, location.z);
        }
        else
        {
            touchLocation = location;
        }
        activity.catScript.PlayAnimation(touchLocation, hit);
    }
}


