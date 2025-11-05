using UnityEngine;

public class GunController : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    Camera mainCamera;
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        mainCamera = Camera.main;
    }

    public void MouseUpdateRotation(Vector2 lookInput)
    {
        Vector2 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector2(lookInput.x, lookInput.y));
        Vector2 direction = mouseWorldPos - new Vector2(transform.position.x, transform.position.y);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.eulerAngles = new Vector3(0, 0, angle);
        Flip();
    }

    void Flip()
    {
        float z = transform.eulerAngles.z;
        spriteRenderer.flipY = (z > 90f && z < 270f);
    }
}
