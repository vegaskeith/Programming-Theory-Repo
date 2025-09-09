using UnityEngine;

public class Sphere : Shape
{
    private bool showSphere = true;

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
        if (Input.GetKeyDown(KeyCode.S))
        {
            Debug.Log("S key pressed - Sphere selected");
            showSphere = true;
            PerformAction(this);
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            Debug.Log("H key pressed - Sphere highlighted");
            showSphere = false;
            PerformAction(this);
            // Add highlight logic here
        }
    }
    public override void PerformAction(Shape thisShape)
    {
        gameObject.SetActive(showSphere);
        Debug.Log("Sphere action performed.");

    }
}
