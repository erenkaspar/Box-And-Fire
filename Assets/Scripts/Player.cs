using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SocialPlatforms.Impl;

public class Player : MonoBehaviour
{

    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 5f;

    Shooter shooter;
    GunController gun;
    PlayerFoot playerFoot;
    Rigidbody2D rb;
    Vector2 rawInput;
    ScoreKeeper scoreKeeper;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerFoot = GetComponentInChildren<PlayerFoot>();
        gun = GetComponentInChildren<GunController>();
        shooter = GetComponentInChildren<Shooter>();
        scoreKeeper = FindFirstObjectByType<ScoreKeeper>();
    }

    void FixedUpdate()
    {
        Move();
    }

    void Update()
    {
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
            scoreKeeper.playerDeath();
        }
    }

    void Move()
    {
        rb.linearVelocity = new Vector2(rawInput.x * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        if (playerFoot.GetCanJump())
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);   
        }
    }

    void OnMove(InputValue value)
    {
        rawInput = value.Get<Vector2>();
    }

    void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            Jump();
        }
    }

    void OnLook(InputValue value)
    {
        if (gun == null) return;
        Vector2 lookInput = value.Get<Vector2>();
        gun.MouseUpdateRotation(lookInput);
    }

    void OnFire(InputValue value)
    {
        shooter.isFiring = value.isPressed;
    }
}
