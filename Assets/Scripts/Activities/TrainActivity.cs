using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TrainActivity : MonoBehaviour
{
    public GameObject cat;
    public Transform prefabTransform;
    public Slider progressBar;
    public Button backButton;

    private Cat catScript;



    // Start is called before the first frame update
    void Start()
    {
        // Update the cursor to hand/petting style
        CursorManager.instance.UpdateCursor();
        SpawnCat();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void SpawnCat()
    {
        cat = Instantiate(GameManager.instance.GetCurrentCat(), prefabTransform.transform);
        if (cat != null)
        {
            catScript = cat.GetComponent<Cat>();
        }
        else
        {
            Debug.Log("cat not selected");
        }
    }


    public void UpdateCursor()
    {
        CursorManager.instance.UpdateCursor();
    }

    public void BackToMain()
    {
        GameManager.instance.BackToMain("Train");
    }
}
