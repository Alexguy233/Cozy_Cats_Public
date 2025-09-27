using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PetActivity : MonoBehaviour
{
    public Slider progressBar;
    public Button backButton;
    public Transform prefabTransform;

    private GameObject cat;
    private Cat catScript;
    [SerializeField]
    private int strokeCount = 0;
    [SerializeField]
    private int maxStroke = 10;
    private bool isDragging = false;
    private Vector2 mousePos;

    // Variables to track movement distance of the mouse (as the "petting tool")
    private Vector2 lastMousePosition;
    [SerializeField]
    private float distanceMovedThreshold = 0.5f;
    private float distanceMoved = 0;

    // Stroke cooldown to prevent multiple rapid strokes
    [SerializeField]
    private float strokeCooldown = 1.0f;
    private float cooldownTimer = 0f;
    private bool onCooldown = false;

    // Start is called before the first frame update
    void Start()
    {
        // Update the cursor to hand/petting style
        CursorManager.instance.UpdateCursor();

        // Initialize the progress bar
        if (progressBar != null)
        {
            progressBar.maxValue = maxStroke;
            progressBar.value = 0;
        }
        SpawnCat();
        lastMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    }

    // Update is called once per frame
    void Update()
    {
        HandleMouseInput();
        HandleCooldown();

        if (isDragging)
        {
            HandlePetting();
        }
    }

    private void SpawnCat()
    {
        cat = Instantiate(GameManager.instance.GetCurrentCat(), prefabTransform);
        if (cat != null)
        {
            catScript = cat.GetComponent<Cat>();
        }
        else
        {
            Debug.Log("cat not selected");
        }
        catScript.SlowBlink();
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            distanceMoved = 0f;
        }
    }

    private void TrackMouseMovement()
    {
        Vector2 currentMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        distanceMoved += Vector2.Distance(currentMousePosition, lastMousePosition);
        lastMousePosition = currentMousePosition;
    }

    private void HandleCooldown()
    {
        if (onCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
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

    // Method to handle petting the cat
    private void HandlePetting()
    {
        if (onCooldown)
        {
            return; // Exit if on cooldown
        }

        TrackMouseMovement();

        if (distanceMoved >= distanceMovedThreshold)
        {
            // Check if the mouse is petting the cat's head or body
            if (IsPettingHeadOrBody())
            {
                RegisterStroke();
                distanceMoved = 0f;
                StartCooldown();
            }
            else if (IsTouchingTail())
            {
                catScript.emote.PlayNeutralAnimation();
                StartCoroutine(StopEmote(2));
                distanceMoved = 0f;
                StartCooldown(); // Optionally start a cooldown when touching the tail
            }
        }
    }

    private bool IsPettingHeadOrBody()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return catScript.headCollider.OverlapPoint(mousePosition) || catScript.bodyCollider.OverlapPoint(mousePosition);
    }

    private bool IsTouchingTail()
    {
        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        return catScript.tailCollider.OverlapPoint(mousePosition);
    }

    void RegisterStroke()
    {
        if (strokeCount < maxStroke)
        {
            strokeCount++;
            progressBar.value = strokeCount;
            catScript.emote.PlayLikeAnimation();
            StartCoroutine(StopEmote(2));
        }

        if (strokeCount >= maxStroke)
        {
            SoundFXManager.instance.PlaySoundFXClip(catScript.purrSoundClip, transform, 3f);
            // Implement the celebration or completion of the petting activity
            catScript.emote.PlayFavoriteAnimation();
            GameManager.instance.CompleteActivity(GameManager.Activity.Pet);
        }
    }

    public void UpdateCursor()
    {
        CursorManager.instance.UpdateCursor();
    }

    public void BackToMain()
    {
        GameManager.instance.BackToMain("Pet");
    }

    IEnumerator StopEmote(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        catScript.emote.StopAnimation();
    }
}
