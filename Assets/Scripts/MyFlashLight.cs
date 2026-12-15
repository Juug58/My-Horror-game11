using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MyFlashLight : MonoBehaviour
{
    Light flashLight;
    public float maxBatteryLife = 100;
    float curBatteryLife;
    float lightDrain = 2;
    public Image batteryUI;
    void Start()
    {
        flashLight = GetComponent<Light>();
        curBatteryLife = maxBatteryLife;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            flashLight.enabled = !flashLight.enabled;
        }
        if (curBatteryLife > 0 && flashLight.enabled)
        {
            curBatteryLife -= lightDrain* Time.deltaTime;
            Debug.Log(curBatteryLife.ToString("0"));
        }

        batteryUI.transform.localScale = new Vector3(curBatteryLife / maxBatteryLife, batteryUI.transform.localScale.y, batteryUI.transform.localScale.z);

        if(curBatteryLife <= 0)
        {
            curBatteryLife = 0;
            flashLight.enabled = false;
        }
    }
    public void AddEnergy()
    {
        curBatteryLife += maxBatteryLife;
    }
}
