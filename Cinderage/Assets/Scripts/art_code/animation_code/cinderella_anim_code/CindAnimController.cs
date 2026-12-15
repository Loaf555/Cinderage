using System.Text.RegularExpressions;
using Unity.Mathematics;
using UnityEngine;

public class CindAnimController : MonoBehaviour
{
    public enum CindAnimStates {iddle,walking};
    public SimpleSpriteAnimator sprite_animator;
    public Movement movement_controller;


    //public double velocity_iddle_threshold = 1.0;


    
    public CindAnimStates cur_anim_state
    {
        set
        {
            if (value == cur_anim_state) { 
                return; 
            }
            cur_anim_state_internal = value;
            on_anim_state_changed();
        }
        get
        {
            return cur_anim_state_internal;
        }
    }
    
    public CindAnimStates cur_anim_state_internal = CindAnimStates.iddle;

    private bool necesary_components_exist()
    {
        return (sprite_animator && movement_controller && sprite_animator.renderer && movement_controller.rigidbody);
    }

    public void update_animations()
    {
        if (!(movement_controller.sidste_retning == Vector2.zero))
        {
            cur_anim_state = CindAnimStates.walking;
            if (!(movement_controller.sidste_retning.x == 0.0F))
            {
                sprite_animator.renderer.flipX = movement_controller.sidste_retning.x < 0;
            }
        }
        else
        {
            cur_anim_state = CindAnimStates.iddle;
        }

        //if ( !(movement_controller.sidste_retning == Vector2.zero)){
            //sprite_animator.renderer.flipX = movement_controller.sidste_retning.x < 0;
        //}

    }

    public void on_anim_state_changed()
    {
        if (cur_anim_state == CindAnimStates.walking)
        {
            sprite_animator.play_animation("walk");
        }
        else if (cur_anim_state == CindAnimStates.iddle){
            sprite_animator.play_animation("iddle");
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        on_anim_state_changed();
    }

    // Update is called once per frame
    void Update()
    {
        if (necesary_components_exist())
        {
            update_animations();
        }
    }
    
}
