using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

public class DestructableDecor : MonoBehaviour
{
    public List<string> tags_to_collide;
    public ParticleSystem destruct_particles;
    public int particle_count = 12;
    public SpriteRenderer sprite_renderer;
    public Sprite normal_sprite;
    public Sprite destructed_sprite;

    public bool broken
    {
        get { return broken_internal; }
        set { 
            broken_internal = value;
            on_broken_set();
        }
    }
    private bool broken_internal = false;


    void on_broken_set()
    {
        if (sprite_renderer)
        {
            if (broken)
            {

                sprite_renderer.sprite = destructed_sprite;
            }
            else
            {
                sprite_renderer.sprite = normal_sprite;
            }

        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
        if (broken)
        {
            return;
        }
        bool collider_has_tag = false;
        int tag_count = tags_to_collide.Count;
        for (int iter=0;tag_count > iter;iter += 1)
        {
            //print(iter);
            bool has_tag = collider.CompareTag(tags_to_collide[iter]);
            if (has_tag)
            {
                //print("YUH UH!!");
                collider_has_tag = true;
                break;
            }
        }
        if (!collider_has_tag)
        {
            return;
        }

        broken = true;

        Vector2 col_norm = (collider.transform.position - transform.position).normalized;
        Rigidbody2D collider_rigidb = collider.GetComponent<Rigidbody2D>();
        if (!(collider_rigidb == null))
        {
            col_norm = collider_rigidb.linearVelocity.normalized;
            //print("has rigidb");
        }
        if (destruct_particles)
        {
            destruct_particles.transform.eulerAngles = (new Vector3(0.0F, 0.0F, Mathf.Atan2(col_norm.y, col_norm.x)*Mathf.Rad2Deg-90.0F));
            destruct_particles.Emit(particle_count);
        }
        
    }

    
}
