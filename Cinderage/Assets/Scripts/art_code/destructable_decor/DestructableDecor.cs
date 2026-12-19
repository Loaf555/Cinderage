using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEditor;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

public class DestructableDecor : MonoBehaviour
{
    public List<string> tags_to_collide;
    public GameObject destruct_particles_prefab;
    //public ParticleSystem destruct_particles;
    //public int particle_count = 12;
    public SpriteRenderer sprite_renderer;
    public Sprite normal_sprite;
    public Sprite destructed_sprite;

    public bool no_destruct_after_broken = true;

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

    public void destruct(Vector2 direction)
    {
        if (broken && no_destruct_after_broken)
        {
            return;
        }
        broken = true;

        if (destruct_particles_prefab)
        {
            Vector3 particle_euler_angles = new Vector3(destruct_particles_prefab.transform.eulerAngles.x, destruct_particles_prefab.transform.eulerAngles.y, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90.0F);
            GameObject inst = Instantiate(original: destruct_particles_prefab, position: transform.position, rotation: Quaternion.Euler(particle_euler_angles));

        }
    }
    public void destruct_without_dir()
    {
        destruct(Vector2.up);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (broken)
        {
            return;
        }
        Collider2D collider = collision;
        bool collider_has_tag = false;
        int tag_count = tags_to_collide.Count;
        if (tag_count > 0)
        {
            for (int iter = 0; tag_count > iter; iter += 1)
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
        }

        Vector2 col_norm = (collider.transform.position - transform.position).normalized;
        Rigidbody2D collider_rigidb = collider.GetComponent<Rigidbody2D>();
        if (!(collider_rigidb == null))
        {
            col_norm = collider_rigidb.linearVelocity.normalized;
            //print("has rigidb");
        }

        destruct(col_norm);


    }
    


}
