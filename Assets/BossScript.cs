using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public SpriteRenderer SR; 
    public Rigidbody2D RB;
    public Collider2D Coll; //main collider 
    public Collider2D Hit; //when boss hits player 
  

   //My personal stats
    public float Speed = 2;
    public float Gravity = 3;
    
    //Variables I use to track my state
    public bool OnGround = false;   
    public bool FacingLeft = false;
    
  


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
