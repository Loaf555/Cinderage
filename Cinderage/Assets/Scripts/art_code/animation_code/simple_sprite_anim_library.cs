using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.U2D.Animation;

[Serializable]
public struct SimpleSpriteAnimconfig
{
    [SerializeField]
    public string sprite_lib_category;
    [SerializeField]
    public bool loop;

    [SerializeField]
    public float playback_speed_scale;
    public SimpleSpriteAnimconfig(string _sprite_lib_category = "", bool _loop = true, float _playback_sped_scale = 1.0F)
    {

        sprite_lib_category = _sprite_lib_category;
        loop = _loop;
        playback_speed_scale = _playback_sped_scale;
    }
}
[CreateAssetMenu(fileName ="SimpleSpriteAnimLib",menuName ="Simple Sprite Animation Library")]
public class SimpleSpriteAnimLibrary : ScriptableObject
{
    public SpriteLibraryAsset sprite_lib = null;
    

    [SerializeField]
    public Dictionary<string,SimpleSpriteAnimconfig> anim_list = null;
    

}
