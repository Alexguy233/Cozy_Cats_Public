using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class CleanActivity : MonoBehaviour
{
    //public Slider progressBar;
    public Button backButton;
    public GameObject scoop;
    public GameObject trashPrefab;
    public Transform spawnPoint;
        
    

    // Start is called before the first frame update
    void Start()
    {
        // Update the cursor to hand/petting style
        CursorManager.instance.UpdateCursor();
        SpawnTrash();
    }

    // Update is called once per frame
    void Update()
    {
       
    }


    void SpawnTrash()
    {
        Instantiate(trashPrefab, spawnPoint.transform.position, Quaternion.identity);
    }

    public void UpdateCursor()
    {
        CursorManager.instance.UpdateCursor();
    }

    public void BackToMain()
    {
        //Destry the scoops
        GameObject[] scoops = GameObject.FindGameObjectsWithTag("Trash");
       
        if(scoops.Length > 0)
        {
            foreach (GameObject s in scoops)
            {
                Destroy(s);
            }
        }

        GameManager.instance.BackToMain("Clean");
    }
}
