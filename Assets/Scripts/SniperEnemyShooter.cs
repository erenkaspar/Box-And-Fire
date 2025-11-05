using System.Collections;
using UnityEngine;

public class SniperEnemyShooter : MonoBehaviour
{

    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed = 5f;
    [SerializeField] float projectileLifetime = 10f;
    [SerializeField] float baseFiringRate = 1f;
    [SerializeField] float firingRateVariance = 0.2f;
    [SerializeField] float minimumFiringRate = 0.1f;
    [SerializeField] float focusTime = 0.25f;

    Coroutine firingCoroutine;
    Transform ProjectileParent;
    EnemyGunController enemyGunController;
    [SerializeField] Transform cross;

    void Awake()
    {
        ProjectileParent = GameObject.Find("Projectiles").transform;
        enemyGunController = GetComponent<EnemyGunController>();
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
            enemyGunController.enabled = true;
            cross.gameObject.SetActive(false);
            float timeToNextProjectile = Random.Range(baseFiringRate - firingRateVariance, baseFiringRate + firingRateVariance);
            timeToNextProjectile = Mathf.Clamp(timeToNextProjectile, minimumFiringRate, float.MaxValue);

            yield return new WaitForSeconds(timeToNextProjectile);
            enemyGunController.enabled = false;
            cross.gameObject.SetActive(true);
            yield return new WaitForSeconds(focusTime);

            GameObject instance = Instantiate(projectilePrefab, transform.position, transform.rotation);
            Rigidbody2D rb = instance.GetComponent<Rigidbody2D>();
            instance.transform.SetParent(ProjectileParent, true);

            if (rb != null)
            {
                rb.linearVelocity = transform.right * projectileSpeed;
            }

            Destroy(instance, projectileLifetime);
        }
    }

}
