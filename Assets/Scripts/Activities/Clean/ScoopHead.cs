using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoopHead : MonoBehaviour
{
    private Scoop parent;
    // Start is called before the first frame update
    void Start()
    {
        parent = GetComponentInParent<Scoop>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Trash") && collision.GetComponent<Trash>().isScoopable)
        {
            parent.PickUpTrash(collision.gameObject);
        }
    }
}
