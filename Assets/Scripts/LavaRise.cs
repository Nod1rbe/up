using UnityEngine;

public class LavaRise : MonoBehaviour
{
    public float riseSpeed = 1f;
    
    void Update()
    {
        transform.Translate(Vector2.up * riseSpeed * Time.deltaTime);
        
        
    }
}