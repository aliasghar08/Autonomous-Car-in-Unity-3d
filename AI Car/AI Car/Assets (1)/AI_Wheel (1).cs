using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_Wheel : MonoBehaviour
{
    public WheelCollider myWheelCollider;

    [SerializeField] WheelCollider frontleftWheelCollider;
    [SerializeField] WheelCollider frontRightWheelCollider;
    [SerializeField] WheelCollider rearLeftWheelCollider;
    [SerializeField] WheelCollider rearRightWheelCollider;

    [SerializeField] Transform frontLeftWheelTransform;
    [SerializeField] Transform frontRightWheelTransform;
    [SerializeField] Transform rearLeftWheelTransform;
    [SerializeField] Transform rearRightWheelTransform;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // UpdateWheels();
        UpdateWheels_transform();
    }

    public void UpdateWheels()
    {
        //rotate wheels
       

        transform.Rotate(myWheelCollider.rpm / 60 * 360 * Time.deltaTime, 0, 0);
        //transform.localEulerAngles.y = myWheelCollider.steerAngle - transform.localEulerAngles.z;

        //steer wheels
        //Vector3 wheelSteerAngle = transform.localEulerAngles;
        //wheelSteerAngle.y = myWheelCollider.steerAngle;
        //transform.localEulerAngles = wheelSteerAngle;

        Vector3 euler = transform.localEulerAngles;
        euler.y = myWheelCollider.steerAngle; // Assuming steerAngle is the correct angle for steering
        transform.localEulerAngles = euler;

    }

    public void UpdateSingleWheel(WheelCollider WheelCollider, Transform WheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        WheelCollider.GetWorldPose(out pos, out rot);
        WheelTransform.position = pos;
        WheelTransform.rotation = rot;
    }

    public void UpdateWheels_transform()
    {
        UpdateSingleWheel(frontleftWheelCollider, frontLeftWheelTransform);
        UpdateSingleWheel(frontRightWheelCollider, frontRightWheelTransform);
        UpdateSingleWheel(rearLeftWheelCollider, rearLeftWheelTransform);
        UpdateSingleWheel(rearRightWheelCollider, rearRightWheelTransform);
    }
}
