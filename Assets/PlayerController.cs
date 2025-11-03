using UnityEngine;

public class PlayerController : MonoBehaviour
{
    
    public float amplitude = 2f;

    
    public float frequency = 2f;

    
    private Vector3 startPosition;

    void Start()
    {
        
        startPosition = transform.position;
    }

    void Update()
    {
        
        float offsetX = Mathf.Sin(Time.time * frequency) * amplitude;

        
        transform.position = new Vector3(startPosition.x + offsetX, startPosition.y, startPosition.z);
    }
}
