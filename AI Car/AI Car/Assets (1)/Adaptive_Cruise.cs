using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Adaptive_Cruise : MonoBehaviour
{

    public Boolean front_mid_hit;
    public Boolean front_right_hit;
    public Boolean front_left_hit;

    public double front_mid_distance;
    public double front_right_distance;
    public double front_left_distance;

    public Vector3 last_position_of_obstacle;

    public Vector3 Obstacle_Position;

    public Transform front_mid_hitting;

    

    public double obstacle_speed;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    

    //void CalculateSpeed_of_obstacle()
    //{
    //    Steering Steer = GetComponent<Steering>();

    //    //front_mid_hitting = Steer.front_hit.point;


    //    obstacle_speed = (Obstacle_Position - last_position_of_obstacle).magnitude / Time.deltaTime;
    //}
    //void Adaptive_Cruise_Control()
    //{

    //}
}
