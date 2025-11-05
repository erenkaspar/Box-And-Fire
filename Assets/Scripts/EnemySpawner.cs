using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject enemySpawnAnim;
    [SerializeField] float spawnInterval = 5f;
    Vector2 spawnPos;
    [SerializeField] Transform groundsParent;
    List<Transform> groundList = new List<Transform>();
    [SerializeField] List<GameObject> enemies = new List<GameObject>();
    [SerializeField] ScoreKeeper scoreKeeper;
    int n = 1;
    int enemyDif = 0;

    float nextMilestone = 250f;




    void Start()
    {
        foreach (Transform ground in groundsParent)
        {
            groundList.Add(ground);
        }

        StartCoroutine(SpawnLoop());
    }

    void Update()
    {
        Difficulty();
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            StartEnemySpawnAnimation();
            yield return new WaitForSeconds(Mathf.Max(spawnInterval, 0.5f));
        }
    }

    void StartEnemySpawnAnimation()
    {
        StartCoroutine(EnemySpawnAnimation());
    }

    void CalculateSpawnPos()
    {
        Transform randomGround = groundList[Random.Range(0, groundList.Count)];

        BoxCollider2D groundCollider = randomGround.GetComponent<BoxCollider2D>();

        float minX = groundCollider.bounds.min.x;
        float maxX = groundCollider.bounds.max.x;
        float y = groundCollider.bounds.max.y;

        float RandomX = Random.Range(minX, maxX);
        spawnPos = new Vector2(RandomX, y + 1f);
    }

    IEnumerator EnemySpawnAnimation()
    {
        CalculateSpawnPos();
        GameObject anim = Instantiate(enemySpawnAnim, spawnPos, Quaternion.identity);
        yield return new WaitForSeconds(0.5f);
        Destroy(anim);
        SpawnEnemy();
    }

    void SpawnEnemy()
    {
        int spawnEnemy = Random.Range(0, enemyDif);

        Instantiate(enemies[spawnEnemy], spawnPos, Quaternion.identity);
    }

    void Difficulty()
    {
        float score = scoreKeeper.GetScore();

        if (score >= nextMilestone)
        {
            spawnInterval -= 0.1f;

            if (n < enemies.Count + 1)
            {
                n++;
                enemyDif++;
            }

            if (nextMilestone < 1000f)
            {
                nextMilestone *= 2f;
            }
            else
            {
                nextMilestone += 1000f;
            }
        }
    }

}
