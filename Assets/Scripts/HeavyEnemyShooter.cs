using System.Collections;
using UnityEngine;

public class HeavyEnemyShooter : MonoBehaviour
{

    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed = 5f;
    [SerializeField] float projectileLifetime = 5f;
    [SerializeField] float baseFiringRate = 2f;
    [SerializeField] float firingRateVariance = 0.25f;
    [SerializeField] float minimumFiringRate = 1f;
    [SerializeField] float spreadAngle = 6f;
    [SerializeField] int pelletCount = 3;

    Coroutine firingCoroutine;
    Transform ProjectileParent;

    void Awake()
    {
        ProjectileParent = GameObject.Find("Projectiles").transform;
    }

    void Update()
    {
        Fire();
    }

    void Fire()
    {

        if(firingCoroutine == null)
        {
            firingCoroutine = StartCoroutine(FireContinuously());
        }

    }
    
    IEnumerator FireContinuously()
    {
        while (true)
        {

            for(int i = 0; i < pelletCount; i++)
            {
                float randomAngle = Random.Range(-spreadAngle, spreadAngle);
                Quaternion randomRotation = Quaternion.Euler(0f, 0f, transform.eulerAngles.z + randomAngle);

                GameObject instance = Instantiate(projectilePrefab, transform.position, randomRotation);
                Rigidbody2D rb = instance.GetComponent<Rigidbody2D>();
                instance.transform.SetParent(ProjectileParent, true);

                if (rb != null)
                {
                    rb.linearVelocity = instance.transform.right * projectileSpeed;
                }

                Destroy(instance, projectileLifetime);
                yield return new WaitForSeconds(0.05f);
            }

            float timeToNextProjectile = Random.Range(baseFiringRate - firingRateVariance, baseFiringRate + firingRateVariance);
            timeToNextProjectile = Mathf.Clamp(timeToNextProjectile, minimumFiringRate, float.MaxValue);

            yield return new WaitForSeconds(timeToNextProjectile);
        }
    }

}
