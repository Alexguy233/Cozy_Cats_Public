using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodBowl : MonoBehaviour
{
    public FeedActivity activity;
    private Animator anim;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
   
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Food") && activity.isEmpty)
        {
            activity.PlayFillAnimation();
        }
    }

    public void PlayFillAnimation(string state)
    {
        StartCoroutine(StartAnimationAfterSeconds(1.9f,state));
    }

    public void PlayEmptyAnimation(string state)
    {
        //StartCoroutine(StartAnimationAfterSeconds(1, state);
        anim.Play(state);
        activity.EnableAnimation();
    }

    IEnumerator StartAnimationAfterSeconds(float seconds, string state)
    {
        yield return new WaitForSeconds(seconds);
        anim.Play(state);
    }

}
