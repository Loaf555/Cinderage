using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.U2D.Animation;
using UnityEngine.UIElements;


public class SimpleSpriteAnimator : MonoBehaviour
{
    public SpriteRenderer renderer = null;
    [SerializeField]
    public SimpleSpriteAnimLibrary anim_lib = null;
    public float FPS = 12.0F;
    public float play_speed_scale = 1.0F;
    public string play_on_start = "";
    
    public bool auto_anim_update = true;
    public bool paused = false;
    public bool looping = true;

    public bool animation_finished = false;

    
    public UnityEvent<string> animation_finished_event; //signal parameters are (the name of the finished animation)
    public UnityEvent<string> animation_started_event; //signal parameters are (the name of the started animation)
    public UnityEvent<string> animation_looped_event; //signal parameters are (the name of the started animation)

    public string anim {
        set
        {
            play_animation(value);
        }
        get { return cur_anim_lib_animation; }
        }
    
    private string cur_anim_lib_animation = "";
    private string anim_internal = "";
    
    private int highest_frame_num = 0;
    public float c_frame
    {
        set {
            if (highest_frame_num == 0)
            {
                c_frame_internal = 0.0F;
                if (!looping && animation_finished == false)
                {
                    animation_finished = true;
                    animation_finished_event.Invoke(anim);
                }
            }
            else
            {
                if (looping )
                {
                    float c_frame_bef = c_frame_internal;
                    bool c_frame_looping = value > (float)(highest_frame_num) - 0.01F;
                    if (FPS < 0.0F)
                    {
                        c_frame_looping = value < 0.0F;
                    }
                    c_frame_internal = MathfEx.Wrap(value, (float)(highest_frame_num)-0.01F);
                    if (c_frame_looping && !(c_frame_bef == c_frame_internal))
                    {
                        animation_looped_event.Invoke(anim);
                        //(print("LOOP");
                    }

                }
                else
                {
                    c_frame_internal = Math.Clamp(value,0.0F, (float)(highest_frame_num) - 0.01F);
                    if (c_frame_internal == (float)(highest_frame_num) - 0.01F && animation_finished == false)
                    {
                        animation_finished = true;
                        animation_finished_event.Invoke(anim);
                    }
                }
            }
            }

        get {  return c_frame_internal; }
    }
    private float c_frame_internal = 0.0F;
    private int last_frame_int = 0;

    public bool is_raw_anim_allowed(string new_anim)
    {
        bool allowed = false;
        if (!(anim_lib == null) && !(anim_lib.sprite_lib == null))
        {
            List<string> lib_categories = (List<string>)anim_lib.sprite_lib.GetCategoryNames().ToList();
            allowed = lib_categories.Contains(new_anim);
        }
        return allowed;
    }

    


    public bool play_raw_animation(string new_anim = "") //returns false if it failed to play. returns true if could play.
    {
        if (anim_lib == null || anim_lib.sprite_lib == null || !renderer)
        {
            return false;
        }
        paused = false;
        animation_finished = false;
        if (new_anim == "") //stops animation
        {
            cur_anim_lib_animation = "";
            anim_internal = "";
            highest_frame_num = 0;
            last_frame_int = 0;
            return true;
        }
        bool anim_al = is_raw_anim_allowed(new_anim);
        if (anim_al)
        {
            cur_anim_lib_animation = "CUSTOM";
            anim_internal = new_anim;
            List<string> category_names =anim_lib.sprite_lib.GetCategoryLabelNames(new_anim).ToList();
            category_names.Reverse();
            
            c_frame = 0.0F;
            //print(category_names.ToString());
            Sprite cur_sprite = null;
            cur_sprite = anim_lib.sprite_lib.GetSprite(new_anim, category_names[0]);
            renderer.sprite = cur_sprite;

            highest_frame_num = category_names.Count;

            last_frame_int = 0;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool play_animation(string new_anim = "")
    {
        bool succeded = false;
        if (anim_lib != null && anim_lib.anim_list.ContainsKey(new_anim))
        {
            
            SimpleSpriteAnimconfig anim_con = anim_lib.anim_list[new_anim];
            succeded= play_raw_animation(anim_con.sprite_lib_category);
            if (succeded)
            {
                cur_anim_lib_animation = new_anim;
                looping = anim_con.loop;
                play_speed_scale = anim_con.playback_speed_scale;
                animation_started_event.Invoke(anim);
                //print("YAAAA");
            } 
            
        }
        return succeded;
    }
    public bool play_animation_with_settings(string new_anim = "",bool loop_animation = true, float animation_speed_scale = 1.0F) //returns false if it failed to play. returns true if could play.
    {
        bool anim_play = play_animation(new_anim);
        if (anim_play)
        {
            looping = loop_animation;
            play_speed_scale = animation_speed_scale;
            return anim_play;
        }
        return anim_play;
    }

    public bool play_raw_animation_with_settings(string new_anim = "", bool loop_animation = true, float animation_speed_scale = 1.0F) //returns false if it failed to play. returns true if could play.
    {
        bool anim_play = play_raw_animation(new_anim);
        if (anim_play)
        {
            looping = loop_animation;
            play_speed_scale = animation_speed_scale;
            return anim_play;
        }
        return anim_play;
    }


    public void stop_animation()
    {
        play_animation("");
    }
    public int get_frame_int()
    {
        return (int)Math.Floor(c_frame);
    }

    public void animation_time_update(float move_frames)
    {
        if (anim == "" || anim_lib == null || anim_lib.sprite_lib == null || !renderer)
        {
            return;
        }

        if (!looping || !animation_finished)
        {
            c_frame += move_frames;
        }
        
        int c_frame_int = get_frame_int();
        if (last_frame_int == c_frame_int)
        {
            last_frame_int = c_frame_int;
            return;
        }

        Sprite cur_sprite = null;
        List<string> category_names = anim_lib.sprite_lib.GetCategoryLabelNames(anim_internal).ToList();
        category_names.Reverse();
        if ( !(c_frame_int < category_names.Count))
        {
            if (looping)
            {
                c_frame = 0.0F;
                c_frame_int = 0;
                animation_looped_event.Invoke(anim);
            }
            else
            {
                animation_finished = true;
                c_frame = (float)category_names.Count;
                c_frame_int = category_names.Count;
                animation_finished_event.Invoke(anim);
            }

        }
        
        cur_sprite = anim_lib.sprite_lib.GetSprite(anim_internal,category_names[c_frame_int]);
        renderer.sprite = cur_sprite;

        highest_frame_num = category_names.Count;

        last_frame_int = c_frame_int;
        return;


    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bool is_paused_on_start = paused;
        play_animation(play_on_start);

        paused = is_paused_on_start;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (auto_anim_update && !paused)
        {
            animation_time_update(Time.deltaTime * FPS* play_speed_scale);

        }



    }
    
}
