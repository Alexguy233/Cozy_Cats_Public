using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAction", menuName = "ActionCommand/Food")]
public class Food : GameAction
{
    public GameObject prefab;
    public FeedActivity activity;
    public override void Activate()
    {
        FeedActivity activity = GameObject.Find("FeedManager").GetComponent<FeedActivity>();
        activity.SetFoodType(_name);
    }
}
