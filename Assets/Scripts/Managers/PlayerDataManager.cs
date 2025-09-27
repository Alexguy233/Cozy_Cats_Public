using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    #region Singleton
    public static PlayerDataManager instance;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion
    // Save the completion status of an activity
    public void SaveActivityCompletion(GameManager.Activity activity, bool isCompleted)
    {
        PlayerPrefs.SetInt(activity.ToString(), isCompleted ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Load the completion status of all activities
    public Dictionary<GameManager.Activity, bool> LoadActivityCompletion()
    {
        Dictionary<GameManager.Activity, bool> completedActivities = new Dictionary<GameManager.Activity, bool>();

        foreach (GameManager.Activity activity in System.Enum.GetValues(typeof(GameManager.Activity)))
        {
            // Initialize with PlayerPrefs data or default to false if not saved yet
            bool isCompleted = PlayerPrefs.GetInt(activity.ToString(), 0) == 1;
            completedActivities[activity] = isCompleted;
        }

        return completedActivities;
    }
}

