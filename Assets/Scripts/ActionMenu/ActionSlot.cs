using UnityEngine;
using UnityEngine.UI;

public class ActionSlot : MonoBehaviour
{
    public Image _icon;
    GameAction _action;
    public bool _active = false;
    
    

    //Add Action to Slot
    public void AddItem(GameAction newAction)
    {
        _action = newAction;
        _icon.sprite = _action.icon;
        _icon.enabled = true;
        _active = true;
    }

    //Remove Action form slot
    public void ClearSlot()
    {
        _action = null;
        _icon.sprite = null;
        _icon.enabled = false;
        _active = false;
    }


    //Activate on Button Click
    public void ActivateAction()
    {
        if(_action != null)
        {
            _action.Activate();
        }
    }

    //Disable Button
    public void DisableAction()
    {
        gameObject.GetComponentInChildren<Button>().enabled = false;
        //Disable Color #7F7B7B
        _icon.color = Color.gray;
    }
}
