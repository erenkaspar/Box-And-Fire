using System.Collections;
using UnityEngine;

public class Shooter : MonoBehaviour
{

    [SerializeField] GameObject projectilePrefab;
    [SerializeField] float projectileSpeed = 10f;
    [SerializeField] float projectileLifetime = 5f;
    [SerializeField] float baseFiringRate = 0.3f;

    [HideInInspector] public bool isFiring;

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
        if (isFiring && firingCoroutine == null)
        {
            firingCoroutine = StartCoroutine(FireContinuously());
        }
        else if (!isFiring && firingCoroutine !=null)
        {
            StopCoroutine(firingCoroutine);
            firingCoroutine = null;
        }
    }
    
    IEnumerator FireContinuously()
    {
        while (true)
        {
            GameObject instance = Instantiate(projectilePrefab, transform.position, transform.rotation, projectileParent);

            Rigidbody2D rb = instance.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = transform.right * projectileSpeed;
            }

            Destroy(instance, projectileLifetime);

            yield return new WaitForSeconds(baseFiringRate);
        }
    }

}
