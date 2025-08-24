using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Waypoints : MonoBehaviour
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

    private void OnDrawGizmos()
    {
        Gizmos.color = raycolor;

        Transform[] path_objects = transform.GetComponentsInChildren<Transform>();

        List<Transform> path_List = new List<Transform>();

        foreach (Transform path_object in path_objects)
        {
            if(path_object != transform)
            {
                path_List.Add(path_object);    
            }
        }

        // The above method is performed to collect the trandforms of waypoints 

        path = path_List.ToArray();

        for(int i = 0; i < path.Length; i++)
        {
            Vector3 pos = path[i].position;
            if (i > 0)
            {
                Vector3 prev = path[i - 1].position;
                Gizmos.DrawLine(pos, prev);
              //  Gizmos.DrawWireSphere(pos, (float) 0.3);
            }
        }
        
    }
}
