using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Target : MonoBehaviour
{
    private float moveDirection = 1, moveDelay = 0.5f, dropDistance = 0.5f, timeStamp;
    [SerializeField] float moveSpeed = 3.0f;

    [SerializeField] List<GameObject> alienRowPrefabs;
    [SerializeField] int rows = 2;
    [SerializeField] int columns = 5;
    private float spacingX = 2f;
    private float spacingY = 1.5f;

    private float bulletSpeedA = 5f, fireRateA = 2.0f;
    private float bulletSpeedB = 8f, fireRateB = 0.8f;
    private float fireStampA, fireStampB;
    [SerializeField] int ammo = 10;
    [SerializeField] List<GameObject> bullets, aliens, bottomRow;

    [SerializeField] GameObject bullet;
    Vector2 weaponLocation;

    LayerMask alienMask;

    [SerializeField] GameManager gameManager;
    [SerializeField] GameState gameState;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        alienMask = LayerMask.GetMask("Alien");

        SpawnFormation();

        int count = 0;
        while (count != ammo)
        {
            bullets.Add(Instantiate(bullet, Vector3.zero, Quaternion.identity));
            bullets[count].SetActive(false);
            count++;
        }

        CreateBottomRow();
    }


    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * moveDirection * moveSpeed * Time.deltaTime);

        if (bottomRow.Count == 0) return;

        if (Time.time - fireStampA >= fireRateA)
        {
            fireStampA = Time.time;
            WhatAlienType(false, bulletSpeedA);
        }

        if (Time.time - fireStampB >= fireRateB)
        {
            fireStampB = Time.time;
            WhatAlienType(true, bulletSpeedB);
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "ShipBullet")
        {
            collision.otherCollider.gameObject.SetActive(false);
            CreateBottomRow();
            AliensDead();
            gameManager.IncrementScore();
        }
        if (collision.transform.tag == "Boundry" && Time.time > timeStamp + moveDelay)
        {
            timeStamp = Time.time;
            moveDirection = -moveDirection;
            transform.position += Vector3.down * dropDistance;
        }
    }

    void CreateBottomRow()
    {
        bottomRow.Clear();
        foreach (GameObject alien in aliens)
        {
            if (alien.activeSelf == true)
            {
                Collider2D col = alien.GetComponent<Collider2D>();

                Vector2 rayStart = new Vector2(col.bounds.center.x, col.bounds.min.y - 0.05f);

                RaycastHit2D hit = Physics2D.Raycast(rayStart, Vector2.down, 3.0f, alienMask);

                if (hit.collider == null)
                {
                    bottomRow.Add(alien);
                }
            }
        }
    }

    void SpawnFormation()
    {
        aliens.Clear();

        float totalWidth = (columns - 1) * spacingX;
        Vector2 startOffset = new Vector2(-totalWidth / 2f, 0f);

        int row = 0;
        while (row != rows)
        {
            GameObject prefabToSpawn = alienRowPrefabs[row];

            int col = 0;
            while (col != columns)
            {
                Vector3 spawnPos = new Vector3(
                    startOffset.x + (col * spacingX),
                    startOffset.y - (row * spacingY),
                    0f
                );

                GameObject newAlien = Instantiate(prefabToSpawn, transform);
                newAlien.transform.localPosition = spawnPos;

                aliens.Add(newAlien);
                col++;
            }
            row++;
        }
    }

    void WhatAlienType(bool isTypeB, float fireRate)
    {
        List<GameObject> matchingAliens = new List<GameObject>();
        foreach (GameObject alien in bottomRow)
        {
            if (alien.CompareTag("AlienB") == isTypeB)
            {
                matchingAliens.Add(alien);
            }
        }
        if (matchingAliens.Count == 0) return;

        bool found = false;
        int rand = Random.Range(0, matchingAliens.Count);

        weaponLocation = matchingAliens[rand].transform.position + Vector3.down * 0.5f;

        for (int i = 0; i != bullets.Count && !found; i++)
        {
            if (bullets[i].activeSelf == false)
            {
                found = true;
                bullets[i].transform.position = weaponLocation;
                bullets[i].transform.rotation = Quaternion.identity;

                bullets[i].SetActive(true);

                Rigidbody2D rb = bullets[i].GetComponent(typeof(Rigidbody2D)) as Rigidbody2D;
                rb.linearVelocity = -bullets[i].transform.up * fireRate;
            }
        }
    }

    void AliensDead()
    {
        int aliveCount = 0;

        foreach (GameObject alien in aliens)
        {
            if (alien != null && alien.activeSelf)
            {
                aliveCount++;
            }
        }

        if (aliveCount == 0)
        {
            gameState.gameFinished = true;
            gameState.playerWon = true;
            gameManager.LoadScene();
        }
    }
}
