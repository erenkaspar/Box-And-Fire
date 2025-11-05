using UnityEngine;

public class EnemyFoot : MonoBehaviour
{
    bool isGrounded;

    void Start()
    {
        isGrounded = false;
    }

    public bool GetIsGrounded()
    {
        return isGrounded;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
            isGrounded = true;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
            isGrounded = false;
    }
}
