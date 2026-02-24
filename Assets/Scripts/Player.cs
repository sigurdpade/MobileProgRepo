using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    [SerializeField] float moveSpeed;
    [SerializeField] Rigidbody2D rbPlayer;
    [SerializeField] InputSystem InputSystem;
    public DodgerAttributes attributes;

    void Start()
    {
        rbPlayer = GetComponent<Rigidbody2D>();
        attributes = new DodgerAttributes(curHealth: 3, maxHealth: 3, curScore: 0);
    }

    void Update()
    {
        int moveDir = 0;

        Vector2 screenPos;

        if (InputSystem.IsPressing(out screenPos))
        {
            Vector2 touchPos = Camera.main.ScreenToWorldPoint(new UnityEngine.Vector2(screenPos.x, screenPos.y));

            //Moves the player based on whether the touch/cursor position is on the left or right of the player. !Needs a min-value fix to avoid jiterring while standing still!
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Collision detected: \n name=" + collision.name + " tag=" + collision.tag);
        if (collision.gameObject.CompareTag("Enemy"))
        {
            attributes.SetCurrentHealth(attributes.GetCurrentHealth() - 1);

            //Unloads the game if player health goes to 0.
            if (attributes.GetCurrentHealth() <= 0)
            {
                SceneManager.LoadScene(0);
            }
        }
    }
}
