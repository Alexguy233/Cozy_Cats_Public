using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Dialogue : MonoBehaviour
{
    public GameObject parent;
    public TextMeshProUGUI textComponent;
    public DialogueEntry[] tutorialEntries;
    public DialogueEntry[] greetingEntries;
    public DialogueEntry[] farewellEntries;
    public DialogueEntry[] triviaEntries;
    public float textSpeed;
    //NPC to display
    public GameObject freya;

    private int index;
    private DialogueEntry[] currentEntries;
    private bool dialogueFinished;
    // Start is called before the first frame update
 
    // Update is called once per frame
    void Update()
    {
        if(!gameObject.activeInHierarchy ||currentEntries == null || currentEntries.Length == 0)
        {
            return;
        }
        if (Input.GetMouseButtonDown(0))
        {
            if(textComponent.text == currentEntries[index].text)
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = currentEntries[index].text;
            }
        }
    }

    
    
    //Start the dialogue, if true play all entries, false pick random dialogue from entriess
    public void StartDialogue(DialogueEntry[] entries, bool playAll)
    {
        if (playAll)
        {
            currentEntries = entries;
        }
        else
        {
            currentEntries = new DialogueEntry[] { entries[Random.Range(0, entries.Length)]};
        }
        if (gameObject.activeInHierarchy)
        {
            index = 0;
            dialogueFinished = false;
            StartCoroutine(TypeLine());
        }
    }


    IEnumerator TypeLine()
    {
        if(currentEntries[index].audioClip != null)
        {
            SoundFXManager.instance.PlayDialogueSound(currentEntries[index].audioClip, transform, 0.8f);
        }

        //Type Text
        foreach(char c in currentEntries[index].text.ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(currentEntries[index].textSpeed);
        }
    }

    void NextLine()
    {
        if(index < currentEntries.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        dialogueFinished = true;
        parent.SetActive(false);
    }

    public void StopDialogue()
    {
        StopAllCoroutines();
        textComponent.text = string.Empty;
        SoundFXManager.instance.StopDialogueSound();
        parent.SetActive(false);
    }

    public void DisplayDialogueBox()
    {
        parent.SetActive(true);
    }

    public bool IsDialogueFinished()
    {
        return dialogueFinished;
    }
}
