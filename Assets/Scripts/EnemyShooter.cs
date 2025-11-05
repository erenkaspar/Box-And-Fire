using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyShooter : MonoBehaviour
{

    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed = 5f;
    [SerializeField] float projectileLifetime = 10f;
    [SerializeField] float baseFiringRate = 1f;
    [SerializeField] float firingRateVariance = 0.2f;
    [SerializeField] float minimumFiringRate = 0.1f;

    Coroutine firingCoroutine;
    Transform projectileParent;

    void Awake()
    {
        projectileParent = GameObject.Find("Projectiles").transform;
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
            GameObject instance = Instantiate(projectilePrefab, transform.position, transform.rotation);
            Rigidbody2D rb = instance.GetComponent<Rigidbody2D>();
            instance.transform.SetParent(projectileParent, true);

            if (rb != null)
            {
                rb.linearVelocity = transform.right * projectileSpeed;
            }

            Destroy(instance, projectileLifetime);

            float timeToNextProjectile = Random.Range(baseFiringRate - firingRateVariance, baseFiringRate + firingRateVariance);
            timeToNextProjectile = Mathf.Clamp(timeToNextProjectile, minimumFiringRate, float.MaxValue);

            yield return new WaitForSeconds(timeToNextProjectile);
        }
    }

}
