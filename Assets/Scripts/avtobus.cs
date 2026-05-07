using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class avtobus : MonoBehaviour
{
    public float speed = 5f;
    public float distanceBeforeTurn = 18.5f;
    
    private float distanceTraveled = 0f;
    private bool hasTurned = false;

    void Update()
    {
        if (hasTurned) return;
        
        float moveDistance = speed * Time.deltaTime;
        transform.position += transform.forward * moveDistance;
        distanceTraveled += moveDistance;
        
        if (distanceTraveled >= distanceBeforeTurn)
        {
            transform.Rotate(Vector3.up * -90f);
            hasTurned = true;
        }
    }
}
