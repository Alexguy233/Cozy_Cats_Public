using UnityEngine;

//[CreateAssetMenu(fileName = "NewAction", menuName = "ActionCommand/Action")]
public class GameAction : ScriptableObject
{
    public string _name = "New Action";
    public Sprite icon = null;
    public bool isDefaultAction_ = false;

    //Create Inheritance of GameAction to implement different Actons
    public virtual void Activate()
    {
        //Use the Item
        Debug.Log("Using " +  _name); 
    }

}
