using UnityEngine;

public class DoubleDoorController : MonoBehaviour
{
    public Transform leftDoor;      
    public Transform rightDoor;     
    public float openAngle = 90f;  
    public float speed = 3f;        
    private bool playerInside = false;
    private Quaternion leftClosedRot;
    private Quaternion rightClosedRot;
    private Quaternion leftOpenRot;
    private Quaternion rightOpenRot;

    void Start()
    {
        leftClosedRot = leftDoor.localRotation;
        rightClosedRot = rightDoor.localRotation;
        leftOpenRot = leftClosedRot * Quaternion.Euler(0, openAngle, 0);
        rightOpenRot = rightClosedRot * Quaternion.Euler(0, -openAngle, 0);
    }

    void Update()
    {
        Quaternion targetLeft = playerInside ? leftOpenRot : leftClosedRot;
        Quaternion targetRight = playerInside ? rightOpenRot : rightClosedRot;
        leftDoor.localRotation = Quaternion.Slerp(leftDoor.localRotation, targetLeft, Time.deltaTime * speed);
        rightDoor.localRotation = Quaternion.Slerp(rightDoor.localRotation, targetRight, Time.deltaTime * speed);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }
}