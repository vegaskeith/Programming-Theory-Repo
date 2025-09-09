using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class Cylinder : Shape
{
    //ENCAPSULATION cylinder scale with a maximum limit of 500
    public float cylinderScale
        { 
            get 
            { 
                return m_cylinderScale; 
            }
            set
            { 
                if(value > 500.0f)
                {
                   Debug.Log("Cylinder scale cannot exceed 500. Setting to max value of 500.");
                   m_cylinderScale = 500.0f;
                }
                else
                {
                   m_cylinderScale = value;

                }
            }
        }
    private float m_cylinderScale = 100.0f;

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
        
        transform.localScale = new Vector3(shapeSize* m_cylinderScale, shapeSize * m_cylinderScale, shapeSize * m_cylinderScale);
        Debug.Log("Cylinder action performed.");
    }
}
