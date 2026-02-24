using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] Rigidbody2D rbPlayer;
    [SerializeField] InputSystem InputSystem;

    void Start()
    {
        rbPlayer = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        int moveDir = 0;

        Vector2 screenPos;

        if (InputSystem.IsPressing(out screenPos))
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(new UnityEngine.Vector2(screenPos.x, screenPos.y));

            if (touchPos.x < rbPlayer.position.x)
            {
                moveDir = -1;
            }
            else
            {
                moveDir = 1;
            }
        }
        
        Vector2 viewportPos = Camera.main.WorldToViewportPoint(rbPlayer.position);

        if ((viewportPos.x <= 0f && moveDir < 0) || (viewportPos.x >= 1 && moveDir > 0))
        {
            moveDir = 0;
        }

        rbPlayer.linearVelocityX = moveDir * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            SceneManager.LoadScene(0);
        }
    }
}
