using UnityEngine;

public class EnemyGunController : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Transform player;
    [SerializeField] float rotationSpeed = 180f;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        GameObject playerobj = GameObject.FindGameObjectWithTag("Player");
        if (playerobj == null) return;
        player = playerobj.transform;
    }

    void Start()
    {
        if (player == null) return;

        Vector2 direction = player.position - transform.position; 
        
        float angel = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angel); 

        Flip();
    }

    void Update()
    {
        if (player == null) return;

        Vector2 direction = (player.position - transform.position).normalized;
        float targetAngel = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngel);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        Flip();
    }
    
    void Flip()
    {
        float z = transform.eulerAngles.z;
        spriteRenderer.flipY = (z > 90f && z < 270f);
    }

}
