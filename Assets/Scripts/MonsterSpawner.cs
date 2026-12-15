using UnityEngine;
using System.Collections;

public class MonsterSpawner : MonoBehaviour
{
    public GameObject monsterPrefab;
    public Transform[] spawnPoints;
    private GameObject currentMonster;
    void Start()
    {
        Spawn();
    }

    void Update()
    {
        if (currentMonster == null)
        {
            currentMonster = new GameObject("Spawning...");
            Spawn();
        }
    }

    void Spawn()
    {
        if (currentMonster != null && currentMonster.name == "Spawning...")
        {
            Destroy(currentMonster);
        }
        int index = Random.Range(0, spawnPoints.Length);
        currentMonster = Instantiate(monsterPrefab, spawnPoints[index].position, spawnPoints[index].rotation);
    }
}