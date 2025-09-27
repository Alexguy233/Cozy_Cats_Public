using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrushGameObject : MonoBehaviour
{
    private string currentBrush = "Brush0"; 

    public void SetCurrentBrush(string name)
    {
        currentBrush = name;
    }

    public string GetCurrentBrush()
    {
        return currentBrush;
    }
}
