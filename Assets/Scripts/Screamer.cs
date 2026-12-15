using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Screamer : MonoBehaviour
{
    public GameObject screamerIMG;

    void Start()
    {
        screamerIMG.SetActive(false);    
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            screamerIMG.SetActive(true);
            Destroy(screamerIMG, 2f);
            Destroy(gameObject, 2f);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
