using UnityEngine;

public abstract class BaseEnemy : MonoBehaviour
{
   protected float gravityScale = 1f;
   protected Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
    }

    void Update()
    {
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);

        if (viewportPos.y < 0)
        {
            Destroy(gameObject);
        }
    }
}
