using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    [SerializeField] GameObject[] SpawnPoints;
    [SerializeField] GameObject Enemy;
    float spawntimer = 2f;
    float spawnrateincrease = 5f;


    void Start()
    {
        StartCoroutine(SpawnNextEnemy());
        StartCoroutine(SpawnRateIncrease());
    }

    IEnumerator SpawnNextEnemy()
    {
        int nextspawnlocation = Random.Range(0, SpawnPoints.Length);

        Instantiate(Enemy, SpawnPoints[nextspawnlocation].transform.position, Quaternion.identity);
        yield return new WaitForSeconds(spawntimer);

        if (!gameManager.GameOver)
        {
            StartCoroutine(SpawnNextEnemy());
        }
    }

    IEnumerator SpawnRateIncrease()
    {
        yield return new WaitForSeconds(spawnrateincrease);

        if (spawntimer >= 0.5f)
        {
            spawntimer -= 0.2f;
        }
        StartCoroutine(SpawnRateIncrease());
    }
}
