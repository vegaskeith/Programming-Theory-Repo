using UnityEngine;

public abstract class Shape : MonoBehaviour
{
    public enum ShapeType
    {
        Sphere,
        Cube,
        Cylinder
    }
    public ShapeType shapeType;
    public float shapeSize = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public abstract void PerformAction(Shape thisShape);
}
