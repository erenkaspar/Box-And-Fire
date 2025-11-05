using UnityEngine;

public class EnemyMovement : MonoBehaviour
{

    [SerializeField] float maxRange = 2f;
    [SerializeField] float minRange = 4f;
    [SerializeField] float moveSpeed = 5f;

    Transform player;
    Rigidbody2D rb;
    [SerializeField] EnemyFoot leftFoot;
    [SerializeField] EnemyFoot rightFoot;
    [SerializeField] float fallDeathYLevel = -7f;

    void Awake()
    {
        GameObject playerobj = GameObject.FindGameObjectWithTag("Player");
        if (playerobj == null) return;
        player = playerobj.transform;

        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        maxRange *= maxRange;
        minRange *= minRange;
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 myPos = rb.position;
        Vector2 targetPos = player.position;
        Vector2 delta = targetPos - myPos;
        float distSqr = delta.sqrMagnitude;

        float x = targetPos.x - myPos.x;
        float direction = Mathf.Sign(x);

        float targetSpeed = 0f;

        if (distSqr > maxRange)
            targetSpeed = direction * moveSpeed;
        else if (distSqr < minRange && leftFoot.GetIsGrounded() && rightFoot.GetIsGrounded())
            targetSpeed = -direction * moveSpeed;

        float smoothSpeed = Mathf.Lerp(rb.linearVelocity.x, targetSpeed, 0.25f);

        rb.linearVelocity = new Vector2(smoothSpeed, rb.linearVelocity.y);

        fallingDeath();
    }

    void fallingDeath()
    {
        if (transform.position.y < fallDeathYLevel)
            Destroy(gameObject);
    }


}
