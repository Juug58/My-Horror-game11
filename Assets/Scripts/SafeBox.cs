using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public class SafeBox : MonoBehaviour
{
    public Text[] texts;
    public GameObject panel;
    public string code;
    public bool isOpen = false;
    bool isInteracting = false;
    GameObject player;
    public GameObject safeBoxCase;
    public float safeBoxOpenAngle = 90f;
    public float smooth = 2f;
    void Start()
    {
        panel.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");
    }
    public void ShowPanel()
    {
        panel.SetActive(true);
        isInteracting = true;
        player.GetComponent<FirstPersonController>().enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void DisablePanel()
    {
        panel.SetActive(false);
        isInteracting = false;
        player.GetComponent<FirstPersonController>().enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        if (isOpen)
        {
            DisablePanel();
            gameObject.layer = LayerMask.NameToLayer("Default");
            Quaternion targetRotationOpen =
                Quaternion.Euler(0, safeBoxOpenAngle, 0);
            safeBoxCase.transform.localRotation =
                Quaternion.Slerp(safeBoxCase.transform.localRotation,
                targetRotationOpen,
                smooth * Time.deltaTime);
        }
    }
    public void CheckCode()
    {
        string CurCombination = "";
        for (int i = 0; i < texts.Length; i++)
        {
            CurCombination += texts[i].text;
        }
        if(CurCombination == code)
        {
            isOpen = true;
        }
        else
        {

        }
    }
}
