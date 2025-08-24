
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_Steering : MonoBehaviour
{
    public Transform[] path;
    public float maxSteer = 15;
    public float speed = 5f;
    public float arrivalRadius = 1f;

    private Rigidbody rb;
    private int currentWaypointIndex = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component not found!");
        }
    }

    void FixedUpdate()
    {
        if (path == null || path.Length == 0 || rb == null)
        {
            return;
        }

        if (currentWaypointIndex >= path.Length || path[currentWaypointIndex] == null)
        {
            Debug.LogWarning("Invalid waypoint index or null waypoint");
            return;
        }

        Steer();
    }

    void Steer()
    {
        Vector3 targetPosition = path[currentWaypointIndex].position;
        Vector3 desiredVelocity = (targetPosition - transform.position).normalized * speed;
        Vector3 steeringForce = desiredVelocity - rb.velocity;

        rb.AddForce(steeringForce);

        if (desiredVelocity != Vector3.zero)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(desiredVelocity), maxSteer * Time.deltaTime);
        }

        if (Vector3.Distance(transform.position, targetPosition) < arrivalRadius)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % path.Length;
        }
    }
}






















