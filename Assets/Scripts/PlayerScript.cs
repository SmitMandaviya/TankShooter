using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] GameManager gameManager;
    Rigidbody2D rb;

    Camera mainCamera;

    float moveHorizontal;
    float moveVertical;
    float moveSpeed=5f;
    float SpeedLimiter=0.7f;

    bool isShooting = false;

    Vector2 mousepos;
    Vector2 offset;
    Vector2 moveVelo;

    [SerializeField] GameObject BulletSpawner;
    [SerializeField] GameObject Bullet;
    float BulletSpeed=15f;



    void Start()
    {
        rb =GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    
    void Update()
    {
        moveHorizontal = Input.GetAxisRaw("Horizontal");
        moveVertical = Input.GetAxisRaw("Vertical");

        moveVelo = new Vector2 (moveHorizontal, moveVertical) * moveSpeed;

        if (Input.GetMouseButtonDown(0))
        {
            isShooting=true;
        }
    }

    void FixedUpdate()
    {
        MovePlayer();
        RotatePlayer();

        if (isShooting)
        {
            StartCoroutine(Fire());
        }
    }

    void MovePlayer()
    {
        if (moveHorizontal != 0 || moveVertical != 0)
        {
            if (moveHorizontal!=0 && moveVertical!=0)
            {
                moveVelo *= SpeedLimiter;
            }

            rb.velocity = moveVelo;
        }
        else
        {
            moveVelo = new Vector2(0f, 0f);
            rb.velocity = moveVelo;
        }
    }

    void RotatePlayer()
    {
        mousepos = Input.mousePosition;
        Vector3 ScreenPoint = mainCamera.WorldToScreenPoint(transform.localPosition);
        offset = new Vector2(mousepos.x - ScreenPoint.x, mousepos.y - ScreenPoint.y).normalized;

        float angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0f,0f,angle - 90f);
    }

    IEnumerator Fire()
    {
        isShooting = false;

        GameObject bullet = Instantiate(Bullet,BulletSpawner.transform.position,Quaternion.identity);
        bullet.GetComponent<Rigidbody2D>().velocity = offset * BulletSpeed;
        yield return new WaitForSeconds(3);
        Destroy(bullet);

    }
}
