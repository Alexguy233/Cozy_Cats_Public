using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueEntry
{
    [TextArea]
    public string text;
    public float textSpeed;
    public AudioClip audioClip;

}
