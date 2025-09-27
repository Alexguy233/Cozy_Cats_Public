using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CursorManager : MonoBehaviour
{
    #region Singleton
    public static CursorManager instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            //Delete duplicate everytime on load
            Destroy(this.gameObject);
        }
    }
    #endregion

    //Set Special Cursor for each activity
    public Texture2D defaultCursor;
    public Texture2D petCursor;
    public Texture2D groomCursor;
    public Texture2D penOnCursor;
    public Texture2D penOffCursor;
    public Texture2D rightMouse;
    public Texture2D leftMouse;
    

    private GameManager gameManager;
    private Camera mainCamera;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameManager.instance;
        mainCamera = Camera.main;
    }



    public void UpdateCursor()
    {
        switch (gameManager.currentActivity)
        {
            case GameManager.Activity.Pet:
                Cursor.SetCursor(petCursor, Vector2.zero, CursorMode.Auto);
                break;
            case GameManager.Activity.Groom:
                Cursor.SetCursor(groomCursor, Vector2.zero, CursorMode.Auto);
                break;
            case GameManager.Activity.Feed:
                break;
            case GameManager.Activity.Play:
                Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto); 
                break;
            case GameManager.Activity.Train:
                break;
            case GameManager.Activity.Clean:
                break;
            case GameManager.Activity.RugToy:
                Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
                break;
            case GameManager.Activity.LaserTag:
                Cursor.SetCursor(penOnCursor, Vector2.zero, CursorMode.Auto);
                break;
            default:
                Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
                break;
        }
    }


    //Method to update the Cursor to Mouse
    public void ChangeToMouse(string texture)
    {
        switch (texture)
        {
            case "left":
                Cursor.SetCursor(leftMouse, Vector2.zero, CursorMode.Auto);
                break;
            case "right":
                Cursor.SetCursor(rightMouse, Vector2.zero, CursorMode.Auto);
                break;
            default:
                Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
                break;
        }
    }

}
