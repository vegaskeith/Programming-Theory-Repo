using UnityEngine;

public class CubeScript : Shape
{
    public float rotationSpeed = 0.0f; // degrees per second

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();

    }
    //ABSTRACTION - method to handle input from user
    private void GetInput()
    {
        // This method can be expanded for additional input handling if needed
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Debug.Log("left arrow key pressed - reduce cube rotation");
            rotationSpeed = rotationSpeed * 0.75f;
            PerformAction(this);

        }

        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Debug.Log("right arrow key pressed - increase cube rotation");
            if (rotationSpeed <= 0.0f)
            {
                rotationSpeed = 10.0f; // start rotation if it was stopped
            }
            else
            {
                rotationSpeed = rotationSpeed * 1.25f;
            }
            PerformAction(this);
        }
        else
        {
            // Continuous rotation handled in PerformAction
            PerformAction(this);
        }

    }

    public override void PerformAction(Shape thisShape)
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

    }
}
