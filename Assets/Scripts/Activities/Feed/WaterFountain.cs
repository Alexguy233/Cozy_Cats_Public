using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterFountain : MonoBehaviour
{
    public FeedActivity activity;
    public Transform drinkingPosition;
    private Animator anim;
    bool isEmpty = true;
    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isEmpty)
        {
            activity.catScript.Drink(drinkingPosition);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Water") && isEmpty)
        {
            anim.Play("Fill");
            isEmpty = false;
            StartCoroutine(DestroyAfterSeconds(3));
        }
    }

    IEnumerator DestroyAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (activity.food != null)
        {
            Destroy(activity.food);
        }
        
    }
}
