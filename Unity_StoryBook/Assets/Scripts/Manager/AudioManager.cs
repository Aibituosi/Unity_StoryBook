using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    static AudioManager Instance;
    public AudioSource camera_AudioSource;
    public AudioSource player_AudioSource;
    
    // public Slider cameraAudioSlider;
    // public Slider playerAudioSlider;
    
    private void Awake()
    {
        if (Instance != null)
            Destroy(this);
        Instance = this;
    }

    private void Update()
    {
        SetBGMVolume();
        SetSoundEffectVolume();
    }

    //设置BGM
    public static void SetBgm(AudioClip audioClip,float volume,bool isLoop)
    {
        Instance.camera_AudioSource.clip = audioClip;
        Instance.camera_AudioSource.volume = volume;
        Instance.camera_AudioSource.loop = isLoop;
        Instance.camera_AudioSource.Play();
    }
    //设置音效
    public static void SetSoundEffect(AudioClip audioClip,bool isLoop = false,bool isMute = false)
    {
        
        Instance.player_AudioSource.mute = isMute;
        
        if (isLoop)
        {
            Instance.player_AudioSource.clip = audioClip;
            Instance.player_AudioSource.loop = isLoop;
            Instance.player_AudioSource.Play();
        }
        else
        {
            Instance.player_AudioSource.PlayOneShot(audioClip);
        }
        
    }


    public static void SetBGMVolume()
    {
        // Instance.camera_AudioSource.volume = Instance.cameraAudioSlider.value;
    }

    public static void SetMute(bool  isMute)
    {
        Instance.camera_AudioSource.mute = isMute;
    }
    
    public static void SetSoundEffectVolume()
    {
        // Instance.player_AudioSource.volume = Instance.playerAudioSlider.value;
    }
}
