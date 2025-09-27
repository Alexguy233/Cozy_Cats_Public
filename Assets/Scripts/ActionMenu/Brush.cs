using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewAction", menuName = "ActionCommand/Brush")]
public class Brush : GameAction
{
    public Sprite _brushIcon;
    public override void Activate()
    {
        GameObject brushObject = GameObject.Find("Brush");

        if (brushObject != null)
        {
            SpriteRenderer brushSprite = brushObject.GetComponent<SpriteRenderer>();

            if (brushSprite != null)
            {
                // Update the sprite with the icon defined in GameAction (inherited){
                brushSprite.sprite = _brushIcon;
                brushObject.GetComponent<BrushGameObject>().SetCurrentBrush(_name);
            }
            else
            {
                Debug.LogError("SpriteRenderer component not found on Brush object.");
            }
        }
        else
        {
            Debug.LogError("Brush object not found in the scene.");
        }
    }
}

