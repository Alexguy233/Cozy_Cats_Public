using Unity.VisualScripting;
using UnityEngine;

public class PlayMeter : MonoBehaviour
{
    private float xBounds = 4.8f;
    private float minSpeed = 2.0f;
    private float maxSpeed = 4.5f;

    public GameObject meterBar;
    public GameObject targetZone;

    private float speed;
    private Vector2 currentDirection;
    private bool isStopped = true;
    private bool isInTargetZone = false;
    private float centerPos;
    private float leftBound;
    private float rightBound;
   

    void Start()
    {
        // Set the center position and calculate bounds
        centerPos = meterBar.transform.position.x;
        leftBound = centerPos - xBounds;
        rightBound = centerPos + xBounds;
    }

    void Update()
    {
        if (isStopped) return;

        // Change direction if bounds are hit
        if (meterBar.transform.position.x <= leftBound)
        {
            currentDirection = Vector2.right;
        }
        if (meterBar.transform.position.x >= rightBound)
        {
            currentDirection = Vector2.left;
        }
        
        // Move the meter bar along the x-axis
        meterBar.transform.Translate(currentDirection * speed * Time.deltaTime);
    }

    //Initialize thee random speed, position and direction
    public void SetRandoms(float leftBound, float rightBound)
    {
        speed = Random.Range(minSpeed, maxSpeed);
        float randomX = Random.Range(leftBound+0.5f, rightBound-0.5f);
        meterBar.gameObject.transform.position = new Vector3(randomX, meterBar.gameObject.transform.position.y, meterBar.gameObject.transform.position.z);
        currentDirection = Random.Range(0, 2) == 0 ? Vector2.left : Vector2.right;
    }

    // Method to stop the bar and check if it's in the target zone
    public bool hitTarget()
    {
        isStopped = true;


        if (isInTargetZone)
        {
            return true;
        }
        else
        {
            return false;
        }
    }


    public void StartMeter()
    {
        SetRandoms(leftBound, rightBound);
        isStopped = false;

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject == meterBar)
        {
            isInTargetZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == meterBar)
        {
            isInTargetZone = false;
        }
    }
}


