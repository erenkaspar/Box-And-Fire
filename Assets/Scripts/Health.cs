using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Health : MonoBehaviour
{

    [SerializeField] bool isPlayer = false;
    [SerializeField] int health = 100;
    [SerializeField] int score = 50;
    ScoreKeeper scoreKeeper;

    void Awake()
    {
        scoreKeeper = FindFirstObjectByType<ScoreKeeper>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out DamageDealer damageDealer))
        {
            TakeDamage(damageDealer.GetDamage());
            Destroy(collision.gameObject);
        }
    }

    void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (!isPlayer)
        {
            scoreKeeper.ModifytScore(score);
        }
        else if(isPlayer)
        {
            scoreKeeper.playerDeath();
        }
        Destroy(gameObject);
    }
    
    public int GetHealth()
    {
        return health;
    }

}
