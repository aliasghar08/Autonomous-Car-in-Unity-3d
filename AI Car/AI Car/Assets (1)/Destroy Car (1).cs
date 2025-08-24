using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DestroyCar : MonoBehaviour
{
    public Rigidbody policecar;
    public int currscene;
    public int nextscene;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Restart_Level();
    }


    public void Restart_Level()
    {
        if(policecar.position.y < -100) {
            SceneManager.LoadScene(currscene);
        }
    }
}
