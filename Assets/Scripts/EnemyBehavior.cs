using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    GameManager gameManager;
    GameObject Player;

    float enemyhealth = 100f;
    float EnemyMoveSpeed = 2f;
    Quaternion TargetRotation;
    bool DisableEnemy = false;
    Vector2 Movedirection;

   


    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Player = GameObject.FindGameObjectWithTag("Player");
    }
    void Update()
    {
        if (!gameManager.GameOver && !DisableEnemy)
        {
           MoveEnemy();
           RotateEnemy();
        }
    }

    void MoveEnemy()
    {
        transform.position = Vector2.MoveTowards(transform.position, Player.transform.position, EnemyMoveSpeed * Time.deltaTime);
    }

    void RotateEnemy()
    {
        Movedirection = Player.transform.position - transform.position;
        Movedirection.Normalize();

        TargetRotation = Quaternion.LookRotation(Vector3.forward, Movedirection);

        if (transform.rotation != TargetRotation)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, TargetRotation, 200 * Time.deltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Bullet")
        {
            StartCoroutine(Damaged());

            enemyhealth -= 50f;

            if(enemyhealth <= 0)
            {
                Destroy(gameObject);
            }

            Destroy(collision.gameObject);
        }
        else if (collision.gameObject.tag == "Player")
        {
            gameManager.GameOver = true;
            collision.gameObject.SetActive(false);
        }
    }

    IEnumerator Damaged()
    {
        DisableEnemy = true;
        yield return new WaitForSeconds(0.5f);
        DisableEnemy = false;

    }
}
