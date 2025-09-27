using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadSceneAsync("Main");
    }

    public void OpenOption()
    {
        //Implement Option Screen 
        Debug.Log("No Option yet");
    }

    public void QuitGame()
    {
        Debug.Log("Quit called");
        Application.Quit();
    }
}
