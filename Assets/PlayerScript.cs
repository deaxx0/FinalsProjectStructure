using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class PlayerScript : MonoBehaviour
{
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public Collider2D Coll;

    //stats
    public float Speed = 5;
    public float JumpPower = 10;
    public float Gravity = 3;
    public int Health = 3;

    //Variables I use to track my state
    public bool OnGround = false;
    public bool FacingLeft = false;

    void Start()
    {
        //Set our rigidbody's gravity to match our stats 
        RB.gravityScale = Gravity;

        //call UpdateHealth
        UpdateHealth();
    }

    void Update()
    {
       
        
        //I'll use this variable to track the movement I want
        //By default, I move like I moved last frame
        Vector2 vel = RB.linearVelocity;

        if (Keyboard.current.dKey.isPressed)
        { 
            //If I hit right, move right
            vel.x = Speed;
            //If I hit right, mark that I'm not facing left
            FacingLeft = false;
        }
        else if (Keyboard.current.aKey.isPressed)
        { 
            //If I hit left, move right
            vel.x = -Speed;
            //If I hit left, mark that I'm facing left
            FacingLeft = true;
        }
        else
        {  //If I hit neither, come to a stop
            vel.x = 0;
        }

        //If I hit Z and can jump, jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && CanJump())
        { 
            vel.y = JumpPower;
        }

        //Here I actually feed the Rigidbody the movement I want
        RB.linearVelocity = vel;
        //Use my FacingLeft variable to make my sprite face the right way
        SR.flipX = FacingLeft;
    }
        //I use this function to track if I can jump or not
    //Right now it's very simple, but has a secret edge case bug
    //Can you find the bug?
    public bool CanJump()
    {
        return OnGround;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {  
        //If I collide with something solid, mark me as being on the ground
        OnGround = true;

        //If what I hit was an enemy. . .
        BirdScript es = other.gameObject.GetComponent<BirdScript>();
        if (es != null)
        {
            UpdateHealth(-2);
        }
        if (Health <=0)
        {
            Die();
        }
    }
    public void UpdateHealth(int amount = 0)
    {
        Health += amount;
    }
    public void OnCollisionExit2D(Collision2D other)
    {
        //If I stop touching something solid, mark me as not being on the ground
        OnGround = false;
    }

    public void Die()
    {
        SceneManager.LoadScene("Game Over");
    }
}   
