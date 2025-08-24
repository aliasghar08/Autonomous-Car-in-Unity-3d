using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelRestart : MonoBehaviour
{
    public Transform car;
    public int curr_Scene;
    public int next_scene;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Restart();
    }

    public void Restart()
    {
        if(car.position.y < -5)
        {
            SceneManager.LoadScene(curr_Scene);
        }
    }
}
