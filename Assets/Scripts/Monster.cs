using UnityEngine;
using UnityEngine.AI;

public class Monster : MonoBehaviour
{
    public GameObject player;
    public NavMeshAgent navMesh;
    public Animator anim;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        navMesh = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        
        if (navMesh != null) navMesh.speed = 1.66f;
        if (anim != null) anim.speed = 1.66f;
    }

    void Update()
    {
        if (player != null && navMesh != null && navMesh.enabled)
        {
            navMesh.SetDestination(player.transform.position);
            if(anim != null)
            {
                anim.SetFloat("Velocity", navMesh.velocity.magnitude);
            }
        }
    }
    public void Killed()
    {
        if (navMesh != null) navMesh.isStopped = true;
        Destroy(gameObject); 
    }
}