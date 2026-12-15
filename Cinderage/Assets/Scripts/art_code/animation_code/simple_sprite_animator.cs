using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.U2D.Animation;
using UnityEngine.UIElements;


public class SimpleSpriteAnimator : MonoBehaviour
{
    public SpriteRenderer renderer = null;
    public SpriteLibraryAsset sprite_lib = null;
    public float FPS = 12.0F;
    public string play_on_start = "";
    
    public bool auto_anim_update = true;
    public bool paused = false;
    public string anim {
        set
        {
            play_animation(value);
        }
        get { return anim_internal; }
        }
    private string anim_internal = "";
    private int highest_frame_num = 0;
    public float c_frame
    {
        set { 
            if (highest_frame_num == 0)
            {
                c_frame_internal = 0.0F;
            }
            else
            {
                c_frame_internal = MathfEx.Wrap(value, (float)(highest_frame_num)); }
            }

        get {  return c_frame_internal; }
    }
    private float c_frame_internal = 0.0F;
    private int last_frame_int = 0;

    public bool is_anim_allowed(string new_anim)
    {
        bool allowed = false;
        if (sprite_lib)
        {
            List<string> lib_categories = (List<string>)sprite_lib.GetCategoryNames().ToList();
            allowed = lib_categories.Contains(new_anim);
        }
        return allowed;
    }

    public void play_animation(string new_anim = "")
    {
        if (!sprite_lib || !renderer)
        {
            return;
        }
        if (new_anim == "") //stops animation
        {
            anim_internal = "";
            highest_frame_num = 0;
            last_frame_int = 0;
            return;
        }
        bool anim_al = is_anim_allowed(new_anim);
        if (anim_al)
        {
            anim_internal = new_anim;
            List<string> category_names = sprite_lib.GetCategoryLabelNames(anim).ToList();
            category_names.Reverse();
            
            c_frame = 0.0F;

            Sprite cur_sprite = null;
            cur_sprite = sprite_lib.GetSprite(anim, category_names[0]);
            renderer.sprite = cur_sprite;

            highest_frame_num = category_names.Count;

            last_frame_int = 0;

        }
    }

    public void stop_animation()
    {
        play_animation("");
    }
    public int get_frame_int()
    {
        return (int)Math.Floor(c_frame);
    }

    public void animation_time_update(float anim_deltatime)
    {
        if (anim == "" || !sprite_lib || !renderer)
        {
            return;
        }

        
        c_frame += Time.deltaTime * FPS;
        int c_frame_int = get_frame_int();
        if (last_frame_int == c_frame_int)
        {
            last_frame_int = c_frame_int;
            return;
        }

        Sprite cur_sprite = null;
        List<string> category_names = sprite_lib.GetCategoryLabelNames(anim).ToList();
        category_names.Reverse();
        if ( !(c_frame_int < category_names.Count))
        {
            c_frame = 0.0F;
            c_frame_int = 0;
        }
        cur_sprite = sprite_lib.GetSprite(anim,category_names[c_frame_int]);
        renderer.sprite = cur_sprite;

        highest_frame_num = category_names.Count;

        last_frame_int = c_frame_int;
        return;


    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        play_animation(play_on_start);
    }

    // Update is called once per frame
    void Update()
    {
        
        if (auto_anim_update && !paused)
        {
            animation_time_update(Time.deltaTime);
        }
        


    }
    
}
