using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bubble : MonoBehaviour
{
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        if(animator == null)
        {
            animator = GetComponent<Animator>();
        }
        if(spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();    
        }
    }

    public void PlayLikeAnimation()
    {
        animator.SetTrigger("TrLike");
    }

    public void PlayNeutralAnimation()
    {
        animator.SetTrigger("TrNeutral");
    }

    public void PlayFavoriteAnimation()
    {
        animator.SetTrigger("TrFavorite");

    }

    public void StopAnimation()
    {
        animator.SetTrigger("TrEmpty");
    }
}
