using UnityEngine;
using UnityEngine.UI;

public class Interact : MonoBehaviour
{
    public Image interactIcon;
    public float interactDistance;
    public LayerMask interactLayer;

    public Image keyHUDTexture;
    public Image candleHUDTexture;
    
    public GameObject directionalLight;

    public float monsterTimer = 0f;     
    public float timeToDestroy = 3f;   

    public static bool hasKey = false;
    public static bool hasCandle = false;

    void Start()
    {
        if (interactIcon != null) interactIcon.enabled = false;
        if (keyHUDTexture != null) keyHUDTexture.gameObject.SetActive(false);
        if (candleHUDTexture != null) candleHUDTexture.gameObject.SetActive(false);
    }

    void Update()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, interactDistance, interactLayer))
        {
            if (interactIcon != null) interactIcon.enabled = true;
            if (hit.collider.CompareTag("Monster"))
            {
                monsterTimer += Time.deltaTime;

                if (monsterTimer >= timeToDestroy)
                {
                    Destroy(hit.collider.gameObject);
                    monsterTimer = 0;
                }
            }
            else
            {
                monsterTimer = 0;
            }
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (hit.collider.CompareTag("Key"))
                {
                    PickUpKey(hit.collider.gameObject);
                }
                else if (hit.collider.CompareTag("Battery"))
                {
                    var battery = hit.collider.GetComponent<Battery>();
                    if (battery != null) battery.UseBattery();
                }
                else if (hit.collider.CompareTag("Candle"))
                {
                    PickUpCandle(hit.collider.gameObject);
                }
                else if (hit.collider.CompareTag("SafeBox"))
                {
                    var safe = hit.collider.GetComponent<SafeBox>();
                    if (safe != null) safe.ShowPanel();
                }
                else if (hit.collider.CompareTag("Monster"))
                {
                    Monster monsterScript = hit.collider.GetComponentInParent<Monster>();
                    if(monsterScript != null)
                    {
                        monsterScript.Killed();
                    }
                }
            }
        }
        else
        {
            if (interactIcon != null) interactIcon.enabled = false;
            monsterTimer = 0;
        }
    }

    void PickUpKey(GameObject keyWorldObject)
    {
        if (keyHUDTexture != null) keyHUDTexture.gameObject.SetActive(true);
        hasKey = true;
        Destroy(keyWorldObject);
    }

    void PickUpCandle(GameObject candleWorldObject)
    {
        if (candleHUDTexture != null) candleHUDTexture.gameObject.SetActive(true);
        hasCandle = true;
        if (directionalLight != null) directionalLight.SetActive(true);
        Destroy(candleWorldObject);
    }
}