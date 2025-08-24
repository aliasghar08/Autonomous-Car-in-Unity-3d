//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class tACHOMETER : MonoBehaviour
//{
//    // Start is called before the first frame update
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }
//}

using UnityEngine;

public class TachometerController : MonoBehaviour
{
    public float currentRPM = 0f;
    public float maxRPM = 8000f;

    // Update is called once per frame
    void Update()
    {
        // Rotate the needle based on the current RPM
        float rotationAngle = Mathf.Lerp(0f, 180f, currentRPM / maxRPM);
        transform.rotation = Quaternion.Euler(0f, 0f, rotationAngle);
    }
}

