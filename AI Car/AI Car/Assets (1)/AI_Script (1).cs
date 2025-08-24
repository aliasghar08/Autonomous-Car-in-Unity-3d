//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public class AI_Script : MonoBehaviour
//{
//    public Transform[] path;
//    public Color raycolor = Color.white;

//    // Start is called before the first frame update
//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }

//    public void OnDrawGizmos()
//    {
//        Gizmos.color = raycolor;
//        Transform[] path_objects = transform.GetComponentsInChildren<Transform>();
//        path = new Transform[path_objects.Length];

//        foreach (Transform path_object in path_objects)
//        {
//            if (path_object != transform)
//            {
//                path[path.Length] = path_object;
//            }
//        }

//        for (int i = 0; i < path.Length; i++)
//        {
//            Vector3 pos = path[i].position;
//            if (i > 0)
//            {
//                Vector3 prev = path[i - 1].position;
//                Gizmos.DrawLine(pos, prev);
//            }
//        }
//    }
//}



using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_Script : MonoBehaviour
{
    public Transform[] path;
    public Color raycolor = Color.white;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnDrawGizmos()
    {
        Gizmos.color = raycolor;
        Transform[] path_objects = transform.GetComponentsInChildren<Transform>();

        // Use a list to handle dynamic addition
        List<Transform> pathList = new List<Transform>();

        foreach (Transform path_object in path_objects)
        {
            if (path_object != transform)
            {
                pathList.Add(path_object);
            }
        }

        // Convert the list back to an array if necessary
        path = pathList.ToArray();

        for (int i = 0; i < path.Length; i++)
        {
            Vector3 pos = path[i].position;
            if (i > 0)
            {
                Vector3 prev = path[i - 1].position;
                Gizmos.DrawLine(pos, prev);
                Gizmos.DrawWireSphere(pos, (float) 0.3);
            }
        }
    }
}
