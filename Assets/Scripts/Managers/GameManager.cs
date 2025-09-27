using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            if(PlayerDataManager.instance == null)
            {
                Debug.Log("Null");
                return;
            }
            LoadPlayerActivityData();
        }
        else
        {
            //Delete duplicate everytime on load
            Destroy(gameObject);
        }
    }
    #endregion

    public enum Activity
    {
        None,
        Pet,
        Feed,
        Groom,
        Clean,
        Train,
        Play,
        LaserTag,
        RugToy
    }

    public enum CatName {
        Paint,
        Flicker,
        Bunny,
        Jinx
    }


    public Activity currentActivity;
    public CatName currentCat;
    //MenuButtons
    public Button groomButton;

    //List of Items to hide in the scenes
    public Cat[] cats;
    public GameObject[] prefabs;
    public GameObject[] props;
    public GameObject background;
    public GameObject mainMenu;
    public GameObject optionMenu;
    public GameObject catSelectionMenu;
    public GameObject toySelectionMenu;
    
    //SubMenu
    public GameObject profileMenu;
    public GameObject homeMenu;
    public GameObject albumMenu;
    public Dialogue dialogue;
    

    //Data to Save 
    public bool displayDialogue = true;
    public Dictionary<Activity, bool> completedActivities = new Dictionary<Activity, bool>();

    //Click Sound
    public AudioClip click1;
    public AudioClip click2;
   


    // Start is called before the first frame update
    void Start()
    {
        completedActivities = PlayerDataManager.instance.LoadActivityCompletion();
        //Display Mood for each cats
        foreach (Cat cat in cats)
        {
            cat.DisplayMoodWithProbability(0.6f);
        }
        if (displayDialogue && dialogue!= null)
        {
            dialogue.DisplayDialogueBox();
            dialogue.StartDialogue(dialogue.tutorialEntries, true);
            dialogue.freya.SetActive(true);
        }
    }


    //Chnage the current activity
    public void SetActivity(string newActivity)
    {
        currentActivity = (Activity)Activity.Parse(typeof(Activity), newActivity);
    }

    public void SetCurrentCat(int catIndex)
    {
        if(currentActivity!= Activity.None)
        {
            PlayClickSound();
            currentCat = (CatName)catIndex;
            LoadSceneAdditive(currentActivity.ToString());
            catSelectionMenu.SetActive(false);
        }
    }

    private void HideMainSceneElements()
    {
        if (mainMenu != null)
        {
            mainMenu.SetActive(false);
        }
        if (background != null)
        {
            background.SetActive(false);
        }
        if(cats != null)
        {
            foreach(Cat cat in cats)
            {
                cat.gameObject.SetActive(false);
                cat.HideCurrentMood();
            }
        }
        if(dialogue != null)
        {
            dialogue.StopDialogue();
        }
        if(props != null)
        {
            foreach(GameObject p in props)
            {
                p.gameObject.SetActive(false);
            }
        }
        if(dialogue.freya != null)
        {
            dialogue.freya.SetActive(false);
        }
    }


    private void ShowMainSceneElements()
    {
        if (mainMenu != null)
        {
            mainMenu.SetActive(true);
        }
        if (background != null)
        {
            background.SetActive(true);
        }
        if (cats != null)
        {
            foreach (Cat cat in cats)
            {
                cat.gameObject.SetActive(true);
                cat.DisplayCurrentMood();
            }
        }
        if(props != null)
        {
            foreach(GameObject p in props)
            {
                p.gameObject.SetActive(true);
            }
        }
    }

    //Helper to switching scnees
    public void LoadSceneAdditive(string sceneName)
    {
        SetActivity(sceneName);
        if(currentActivity == Activity.Play)
        {
            HideMainSceneElements();
            CloseCatSelectionMenu();
            toySelectionMenu.SetActive(true);
        }
        else
        {
            HideMainSceneElements();
            SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        }

    }

    public void LoadPlayScene(string sceneName)
    {
        HideMainSceneElements();
        if(toySelectionMenu.activeInHierarchy)
        {
            toySelectionMenu.SetActive(false);
        }

        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
        SetActivity(sceneName);
    }

    public void UnloadPlayScene(string sceneName) { 

        //Stop sound was my attempt at fixing the sound bug, but it had the side affect of stopping the music after eating
        //StopSound(sceneName);
        SceneManager.UnloadSceneAsync(sceneName);
    }
    /**
    private void StopSound(string sceneName)
    {
        AudioSource[] audioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource audioSource in audioSources)
            audioSource.Stop();        

    }
    **/
    public void BackToMain(string sceneName)
    {
        PlayClickSound();
        //Handles Updating the Cats Mood
        for(int i = 0; i < cats.Length; i++)
        {
            if(i == (int)currentCat && CompareWithMood(cats[i]))
            {
                cats[i].DisplayMoodWithProbability(0.3f);
            }
            else
            {
                cats[i].UpdateMood();
            }
        }

        SetActivity("None"); 
        CursorManager.instance.UpdateCursor();
        ShowMainSceneElements();
        SceneManager.UnloadSceneAsync(sceneName);
        //Display Trivia
        if (displayDialogue)
        {
            dialogue.DisplayDialogueBox();
            dialogue.StartDialogue(dialogue.triviaEntries, false);
            dialogue.freya.SetActive(true);
        }
    }

    private bool CompareWithMood(Cat currentCat)
    {
        if(currentCat.currentMood.ToString() == currentActivity.ToString())
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public void OpenOptionMenu()
    {
        optionMenu.SetActive(true);
        HideMainSceneElements() ;
        background.SetActive(true);
    }

    public void CloseOptionMenu()
    {
        optionMenu.SetActive(false);
        ShowMainSceneElements();
        if(dialogue != null)
        {
            dialogue.StopDialogue();
        }
    }

    


    public void OpenCatSelectionMenu(string sceneName)
    {
        SetActivity(sceneName);
        catSelectionMenu.SetActive(true);
        HideMainSceneElements();
    }

    public void CloseCatSelectionMenu()
    {
        catSelectionMenu.SetActive(false);
        SetActivity("None");
        ShowMainSceneElements();
    }

    public void CloseToySelectionMenu() 
    {
        toySelectionMenu.SetActive(false);
        SetActivity("None");
        ShowMainSceneElements();
    }

    public void OpenProfileMenu()
    {
        profileMenu.SetActive(true);
        HideMainSceneElements();
    }

    public void CloseProfile()
    {
        profileMenu.SetActive(false);
        SetActivity("None");
        ShowMainSceneElements();
    }

    public void OpenHomeMenu()
    {
        homeMenu.SetActive(true);
        HideMainSceneElements();
        if (dialogue)
        {
            dialogue.DisplayDialogueBox();
            dialogue.StartDialogue(dialogue.farewellEntries, false);
        }
    }
    public void CloseHomeMenu()
    {
        homeMenu.SetActive(false);
        SetActivity("None");
        ShowMainSceneElements();
        
    }

    private IEnumerator DisplayFarewellAndGoToHome()
    {
        if (dialogue != null && displayDialogue)
        {
            // Start the farewell dialogue
            dialogue.DisplayDialogueBox();
            dialogue.StartDialogue(dialogue.farewellEntries, false);

            // Wait until the dialogue is finished
            yield return new WaitUntil(() => dialogue.IsDialogueFinished());
        }

        // Load the title screen or home menu after farewell dialogue
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    public void OpenSubmenu(int index)
    {
        switch (index)
        {
            case 0:
                homeMenu.SetActive(true);
                break;
            case 1:
                optionMenu.SetActive(true);
                break;
            case 2:
                albumMenu.SetActive(true);
                break;
        }
        HideMainSceneElements();
    }

    public void CloseSubmenu(int index)
    {
        switch (index)
        {
            case 0:
                homeMenu.SetActive(false);
                break;
            case 1:
                optionMenu.SetActive(false);
                break;
            case 2:
                albumMenu.SetActive(false);
                break;
        }
        SetActivity("None");
        ShowMainSceneElements();
    }

    public void QuitApplication()
    {
        Application.Quit();
    }

    //Method to return the prefabo object of current Cat, called from Activites
    public GameObject GetCurrentCat()
    {
        return prefabs[(int)currentCat];
    }

    //Save Data 

    //Set activity as complete
    public void CompleteActivity(Activity activity)
    {
        if (completedActivities.ContainsKey(activity))
        {
            completedActivities[activity] = true;
            PlayerDataManager.instance.SaveActivityCompletion(activity, true);
        }
    }

    public bool IsActivityCompleted(Activity activity)
    {
        return completedActivities.ContainsKey(activity) && completedActivities[activity];
    }

    private void LoadPlayerActivityData()
    {
        if(PlayerDataManager.instance != null)
        {
            completedActivities = PlayerDataManager.instance.LoadActivityCompletion();
        }
    }

    public void SetDisplayDialogue(bool value)
    {
        displayDialogue = value;
    } 

    public void PlayClickSound()
    {
        int rand = Random.Range(0, 2);
        if(rand == 0)
        {
            SoundFXManager.instance.PlaySoundFXClip(click1, transform, 1f);
        }
        else
        {
            SoundFXManager.instance.PlaySoundFXClip(click2, transform, 1f);
        }
    }


}
