using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    //My Components
    public SpriteRenderer SR;
    public Rigidbody2D RB;
    public Collider2D Coll; //My main collider
    public Collider2D Crash; //check if bird hit wall
    
    //My personal stats
    public float Speed = 2;
    public float Gravity = 3;
    
    //Variables I use to track my state
    public bool OnGround = false;
    public bool FacingLeft = false;
    
    void Start()
    {
        //When I come into existence, let the GM know
        GameManager.Me.AllEnemies.Add(this);
    }

    void Update()
    {
        //I'll use this variable to track the movement I want
        //By default, I move like I moved last frame
        Vector2 vel = RB.linearVelocity;

        //If I'm facing right, move right. . .
        if (!FacingLeft)
        { 
            vel.x = Speed;
        }
        else //Otherwise, move left
        { 
            vel.x = -Speed;
        }

        //Here I actually feed the Rigidbody the movement I want
        RB.linearVelocity = vel;        
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        //If I hit something, and the collider of mine that
          //hit it was my nose, turn around
        if (other.otherCollider == Crash)
        {
            Destroy(gameObject);
        }
    }


    public void OnDestroy()
    {
        //When I die, remove me from the list of enemies on the GM
        GameManager.Me.AllEnemies.Remove(this);
    }
}
