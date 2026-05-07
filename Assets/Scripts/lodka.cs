using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class lodka : MonoBehaviour
{
    public float speed = 5f;
    public float distanceBeforeTurn = 10f;
    
    private float distanceTraveled = 0f;

    void Update()
    {
        float moveDistance = speed * Time.deltaTime;
        transform.position -= transform.forward * moveDistance;
        distanceTraveled += moveDistance;
        if (distanceTraveled >= distanceBeforeTurn)
        {
            transform.Rotate(Vector3.up * 90f);
            distanceTraveled = 0f;
        }
    }
}
