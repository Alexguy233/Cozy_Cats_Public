using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ActionManager : MonoBehaviour
{
    public GameAction[] actions;
    public ActionSlot[] actionSlots;


    private void Awake()
    {
        for (int i = 0; i < actions.Length; i++)
        {
            actionSlots[i].AddItem(actions[i]);
        }
    }

    private void Start()
    {
        for (int i = 0; i < actionSlots.Length; i++)
        {
            if (!actionSlots[i]._active)
            {
                actionSlots[i].DisableAction();
            }
        }
    }
}
