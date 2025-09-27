using System.Collections;
using System.Linq;
using UnityEngine;

public class Cat : MonoBehaviour
{
    int _name;
    int _age;
    int _health;
    //Implement later 
    float _friendshipValue;
    GameManager gameManager;


    //Set Interactable parts
    public GameObject head;
    public GameObject body;
    public GameObject tail;
    public GameObject bubble;
    //Store box colllider
    public BoxCollider2D headCollider;
    public BoxCollider2D bodyCollider;
    public BoxCollider2D tailCollider;

    //SlowBlink animation collider 
    private Vector2 blinkAnimSize = new Vector2(11, 4.6f);
    private Vector2 blinkAnimOffset = new Vector2(0.35f, 0.63f);

    private Vector2 blinkTailSize = new Vector2(6.2f, 1.15f);
    private Vector2 blinkTailOffset = new Vector2(2.7f, -2.7f);


    private Vector2 mousePos;
    [SerializeField]
    private float speed = 2f;

    //SoundFX
    public AudioClip purrSoundClip;
    public AudioClip papSoundClip;

    //Animator
    public Animator animator;
    
    //Bubble
    public Bubble emote;

    //Mood Bubble to display activities
    public MoodBubble moodBubble;
    public CatMood currentMood;
    private bool inDisplay = false;
    
    private float displayProbability;
    private int nonDisplayedCount = 0;

    private float defaultProbability = 0.6f;

    //Favorites
    public string[] favoriteBrushes;
    public string[] favoriteFoods;



    public enum CatMood
    {
        Clean,
        Groom, 
        Feed,
        Pet,
        Play
    }
   
  

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameManager.instance;
        //Set the Ref
        headCollider = head.GetComponent<BoxCollider2D>();
        bodyCollider = body.GetComponent<BoxCollider2D>();
        tailCollider = tail.GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        emote = bubble.GetComponent<Bubble>();

        displayProbability = defaultProbability;
    }


    public void Chase(Vector2 pos)
    {
        transform.position = Vector2.MoveTowards(transform.position, pos, speed * Time.deltaTime);
        if (pos.x < transform.position.x)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    public void Idle()
    {
        if(animator != null)
        {
            animator.SetBool("isEmpty", true);
        }
    }

    public void SlowBlink()
    {
        if(animator != null)
        {
            animator.SetTrigger("TrSlowBlink");
        }
        //Adjust the collider
        bodyCollider.size = blinkAnimSize;
        bodyCollider.offset = blinkAnimOffset;
        tailCollider.size = blinkTailSize;
        tailCollider.offset = blinkTailOffset;
    }

    public void Eat(Transform position)
    {
        if (animator != null)
        gameObject.transform.position = position.transform.position;
        if (gameManager.currentCat == GameManager.CatName.Flicker)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        animator.SetTrigger("TrEat");
    }

    public void Drink(Transform position)
    {
        gameObject.transform.position = position.transform.position;
        if (gameManager.currentCat == GameManager.CatName.Flicker)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        animator.SetTrigger("TrEat");
    }

    public void PlayAnimation(Vector3 pos, bool hit)
    {
        gameObject.transform.position = pos;
        if (gameManager.currentCat == GameManager.CatName.Flicker)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        animator.SetTrigger("TrPlay");
        SoundFXManager.instance.PlaySoundFXClip(papSoundClip,transform,1f);   

        if (hit)
        {
            StartCoroutine(WaitForSeconds(3, "Idle", "None"));
            emote.PlayFavoriteAnimation();
        }
        else
        {
            StartCoroutine(WaitForSeconds(1, "Idle", "None"));
            emote.PlayNeutralAnimation();
        }
        StartCoroutine(StopEmote(7));

    }

    IEnumerator WaitForSeconds(float seconds, string state, string emoteState)
    {
        yield return new WaitForSeconds(seconds);
        animator.Play(state);
        switch (emoteState)
        {
            case "Favorite":
                emote.PlayFavoriteAnimation();
                break;
            case "Like":
                emote.PlayLikeAnimation();
                break;
            case "Neutral":
                emote.PlayNeutralAnimation();
                break;
            case "None":
                break;
        }
        
    }

    IEnumerator StopEmote(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        emote.StopAnimation();
    }

    public void DisplayCurrentMood()
    {
        if (inDisplay)
        {
            moodBubble.DisplayCurrentMood();
        }
    }

    public void HideCurrentMood()
    {
        if (inDisplay)
        {
            moodBubble.HideCurrentMood();
        }
    }

    public void ChangeCurrentMood()
    {
        int rand = Random.Range(1, 4);
        currentMood = (CatMood)rand;
        moodBubble.ChangeCurrentMood(rand);
    }

    /**
     * This function is called at the start of the game to display the current mood 
     * at start probability is 0.6
     * each time, if un display continues, it will increase the probability 
     */
    public void DisplayMoodWithProbability(float probability)
    {
        if(Random.value < displayProbability)
        {
            nonDisplayedCount = 0;
            displayProbability = defaultProbability;
            inDisplay = true;
            ChangeCurrentMood();
            DisplayCurrentMood();
        }
        else
        {
            
            inDisplay = false;
            nonDisplayedCount = 0;
            HideCurrentMood();
        }
    }

    public void UpdateMood()
    {
        if(!inDisplay)
        {
            nonDisplayedCount++;
            if (nonDisplayedCount > 1)
            {
                float newProb = defaultProbability + 0.1f * nonDisplayedCount;
                DisplayMoodWithProbability(newProb);
            }
        }

    }

    public void SetIsOn(bool boolean)
    {
        animator.SetBool("isOn", boolean);
    }

 


}
