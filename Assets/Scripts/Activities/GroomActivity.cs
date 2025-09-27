using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GroomActivity : MonoBehaviour
{
    public GameObject brush;
    public Slider progressBar;
    public Button backButton;
    public Transform prefabTransform;

    public AudioClip brushSound;

    private GameObject cat;
    private Cat catScript;
    [SerializeField]
    private int strokeCount = 0;
    [SerializeField]
    private int maxStroke = 10;
    private bool isDragging = false;
    private Vector2 mousePos;
    [SerializeField]
    private Vector3 catPosition;

    //Variablees to track brush distance
    private Vector2 lastBrushPosition;
    [SerializeField]
    private float distanceMovedThreshold = 0.5f;
    private float distanceMoved = 0;

    //Stroke cooldown 
    [SerializeField]
    private float strokeCooldown = 1.0f;
    private float cooldownTimer = 0f;
    private bool onCooldown = false;

    private string currentBrush;


    // Start is called before the first frame update
    void Start()
    {
        //Update Cursor to Hand
        CursorManager.instance.UpdateCursor(); 
        //Initialize the progress bar
        if(progressBar != null)
        {
            progressBar.maxValue = maxStroke;
            progressBar.value = 0;
        }
        SpawnCat();
        lastBrushPosition = brush.transform.position;
        currentBrush = "Brush0";
    }

    // Update is called once per frame
    void Update()
    {
        HandleMouseInput();
        HandleCooldown();
        
        if (isDragging)
        {
            MoveBrushPos();
            HandleGrooming();
        }
    }

    private void SpawnCat()
    {
        cat = Instantiate(GameManager.instance.GetCurrentCat(),prefabTransform);
        if(cat != null)
        {
            catScript = cat.GetComponent<Cat>();
        }
        else
        {
            Debug.Log("cat not selected");
        }
    }

    private void HandleMouseInput()
    {
        if(Input.GetMouseButtonDown(0))
        {
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (IsOnBrush(mousePos))
            {
                isDragging = true;
            }
        }
        else if(Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            distanceMoved = 0f;
        }
    }

    //Check if the mouse is clicking on brush
    private bool IsOnBrush(Vector2 mousePosition)
    {
        //Check if mouse is within the burhs
        Collider2D brushCollider = brush.GetComponent<Collider2D>();
        return brushCollider.OverlapPoint(mousePosition);
    }

    private void MoveBrushPos()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        brush.transform.position = new Vector2(mousePos.x, mousePos.y);
    }
    
    private void TrackBrushMovement()
    {
        distanceMoved += Vector2.Distance(brush.transform.position, lastBrushPosition);
        lastBrushPosition = brush.transform.position;
    }

    private void HandleCooldown()
    {
        if (onCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            if(cooldownTimer <= 0f)
            {
                onCooldown = false;
            }
        }
    }

    private void StartCooldown()
    {
        onCooldown = true;
        cooldownTimer = strokeCooldown;
    }

    //Method to handle grooming
    private void HandleGrooming()
    {
        //Check if on Cooldown
        if (onCooldown)
        {
            return;
        }
        
        //Check if the brush is on head or body
        if (IsBrushingHeadOrBody())
        {
            TrackBrushMovement();
            if(distanceMoved >= distanceMovedThreshold)
            {
                RegisterStroke();
                distanceMoved = 0f;

                //Start the coolDown
                StartCooldown();

                //Implement brushing effect ...
            }
        }
        else if(IsTouchingTail())
        {
            catScript.emote.PlayNeutralAnimation();
            StartCoroutine(StopEmote(2));
            distanceMoved = 0f;
            StartCooldown();
        }
    }

    private bool IsBrushingHeadOrBody()
    {
        Vector2 brushPosition = brush.transform.position;

        return catScript.headCollider.OverlapPoint(brushPosition) || catScript.bodyCollider.OverlapPoint(brushPosition);
    }

    private bool IsTouchingTail()
    {
        Vector2 brushPosition = brush.transform.position;
        return catScript.tailCollider.OverlapPoint(brushPosition);
    }

    void RegisterStroke()
    {
        SoundFXManager.instance.PlaySoundFXClip(brushSound, transform, 2f);
        if (strokeCount < maxStroke)
        {
            strokeCount++;
            if (catScript.favoriteBrushes.Contains<string>(brush.GetComponent<BrushGameObject>().GetCurrentBrush()))
            {
                strokeCount++;
                catScript.emote.PlayFavoriteAnimation();
            }
            else
            {
                catScript.emote.PlayLikeAnimation();
            }
            progressBar.value = strokeCount;
            StartCoroutine(StopEmote(2));
        }

        if(strokeCount >= maxStroke)
        {
            SoundFXManager.instance.PlaySoundFXClip(catScript.purrSoundClip, transform, 3f);
            catScript.emote.PlayFavoriteAnimation();
            GameManager.instance.CompleteActivity(GameManager.Activity.Groom);
        }
    }

    public void UpdateCursor()
    {
        CursorManager.instance.UpdateCursor();
    }

    public void BackToMain()
    {
        GameManager.instance.BackToMain("Groom");
    }

    IEnumerator StopEmote(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        catScript.emote.StopAnimation();
    }

    public void UpdateCurrentBrush(string brushName)
    {
       currentBrush = brushName;
    }

}
