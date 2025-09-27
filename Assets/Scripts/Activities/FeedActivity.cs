using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FeedActivity : MonoBehaviour
{
    public GameObject food;
    public GameObject cat;
    public FoodBowl foodBowl;
    public Transform prefabTransform;
    public Transform foodSpawnPos;
    public Button backButton;
    public GameObject[] foodPrefabs;
    public bool isEmpty = true;
    public AudioClip foodShake;


    private Vector2 mousePos;
    private Animator animator;
    private bool isPlaying = false;


    
    public Cat catScript;

    public enum FoodType {None, Chicken, Beef, Fish, Water }
    public FoodType currentFoodType;

    void Start()
    {
        currentFoodType = FoodType.None;
        SceneManager.SetActiveScene(SceneManager.GetSceneByName("Feed"));
        SpawnCat();
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && food != null && !isPlaying)
        {
            PlayFillAnimation();
            isPlaying = true;
        }

        if(Input.GetMouseButtonDown(1) && food != null && !isPlaying)
        {
            Destroy(food);
            CursorManager.instance.ChangeToMouse("default");
            catScript.emote.StopAnimation();
        }
    }



    private void SpawnCat()
    {
        cat = Instantiate(GameManager.instance.GetCurrentCat(), prefabTransform);
        if (cat != null)
        {
            catScript = cat.GetComponent<Cat>();
        }

    }

    // Coroutine to animate cursor based on selected food type
    public void SetFoodType(string foodType)
    {
        if (!isPlaying)
        {
            switch (foodType)
            {
                case "Chicken":
                    currentFoodType = FoodType.Chicken;
                    break;
                case "Beef":
                    currentFoodType = FoodType.Beef;
                    break;
                case "Fish":
                    currentFoodType = FoodType.Fish;
                    break;
                case "Water":
                    currentFoodType = FoodType.Water;
                    break;
            }
            SpawnFood();
            if (catScript.favoriteFoods.Contains<string>(currentFoodType.ToString()))
            {
                catScript.emote.PlayFavoriteAnimation();
            }
            else
            {
                catScript.emote.StopAnimation();
            }
        }
    }

    public void SpawnFood()
    {
        if (food == null)
        {
            food = Instantiate(foodPrefabs[(int)currentFoodType].gameObject, foodSpawnPos.transform.position,Quaternion.identity);
        }
        else
        {
            Destroy(food);
            food = Instantiate(foodPrefabs[(int)currentFoodType].gameObject, foodSpawnPos.transform.position, Quaternion.identity);
        }
        CursorManager.instance.ChangeToMouse("left");
        
    }

    public void PlayEmptyAnimation()
    {
        switch (currentFoodType)
        {
            case FoodType.Chicken:
                foodBowl.PlayEmptyAnimation("empty_chicken");
                break;
            case FoodType.Beef:
                foodBowl.PlayEmptyAnimation("empty_beef");
                break;
            case FoodType.Fish:
                foodBowl.PlayEmptyAnimation("empty_fish");
                break;
        }
        currentFoodType = FoodType.None;
    }

    public void PlayFillAnimation()
    {
        isEmpty = false;
        catScript.animator.SetBool("isEmpty", false);
        animator = food.GetComponent<Animator>();
        switch (currentFoodType)
        {
            case FoodType.Chicken:
                animator.SetTrigger("TrChicken");
                foodBowl.PlayFillAnimation("fill_chicken");
                break;
            case FoodType.Beef:
                animator.SetTrigger("TrBeef");
                foodBowl.PlayFillAnimation("fill_beef");
                break;
            case FoodType.Fish:
                animator.SetTrigger("TrFish");
                foodBowl.PlayFillAnimation("fill_fish");
                break;
        }
        SoundFXManager.instance.PlaySoundFXClip(foodShake, transform, 1f);
        StartCoroutine(StopAfterSeconds(3));
    }

    IEnumerator StopAfterSeconds(float seconds) 
    {
        yield return new WaitForSeconds(seconds);
        if(food != null)
        {
            Destroy(food);
            CursorManager.instance.ChangeToMouse("default");
        }
        //Once the bowl is full play Eat Animation
        isEmpty = true;
        catScript.Eat(prefabTransform);
        StartCoroutine(PlayEmptyAnimationAfterSeconds(5));
        GameManager.instance.CompleteActivity(GameManager.Activity.Feed);
    }

    IEnumerator PlayEmptyAnimationAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        PlayEmptyAnimation();
        catScript.Idle();
        catScript.emote.StopAnimation();
    }


    public void EnableAnimation()
    {
        StartCoroutine(WaitBeforeEnableAnimation(2f));
    }

    public void BackToMain()
    {
        StopAllCoroutines();
        SetFoodType("None");
        GameManager.instance.BackToMain("Feed");
    }

    IEnumerator WaitBeforeEnableAnimation(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        isPlaying = false;
        StopAllCoroutines();

    }
}