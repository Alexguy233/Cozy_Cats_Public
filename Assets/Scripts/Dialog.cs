using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialog : MonoBehaviour
{
    public TMP_Text ui_text;
    

    public void UpdateText(string newText)
    {
        if(ui_text != null)
        {
            ui_text.text = newText;
        }
    }
}
