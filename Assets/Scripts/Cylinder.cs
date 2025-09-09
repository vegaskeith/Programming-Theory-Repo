using UnityEngine;

public class Cylinder : Shape
{
   public float cylinderScale = 100.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GetInput();
    }
    private void GetInput()
    {
        // This method can be expanded for additional input handling if needed
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Debug.Log("up key pressed - cylinder selected");
            cylinderScale *= 1.5f;
            PerformAction(this);

        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Debug.Log("up key pressed - cylinder selected");
            cylinderScale *= 0.5f;
            PerformAction(this);

        }
    }

    public override void PerformAction(Shape thisShape)
    {
        
        transform.localScale = new Vector3(shapeSize* cylinderScale, shapeSize * cylinderScale, shapeSize * cylinderScale);
        Debug.Log("Cylinder action performed.");
    }
}
