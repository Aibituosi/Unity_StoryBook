using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rabbit_Interactive : Interactive
{
    
    public SpriteFadeController rabbieFadeController;

    public PreviousBtn previousBtn;

    public AudioClip effectClip;

    public GameObject text;

    public List<SpriteMover> spriteMovers = new();

   
    private void OnEnable()
    {
        text.SetActive(false);
        EventHandler.AfterSceneLoadedEvent += AfterSceneLoad;
    }

    private void OnDisable()
    {
        EventHandler.AfterSceneLoadedEvent -= AfterSceneLoad;
    }
    
    private void AfterSceneLoad()
    {
        // rabbieFadeController.SetAlphaImmediate(1);
        // previousBtn.Activate();
    }

    protected override void OnClickedAction()
    {
        isDone = true;
        AudioManager.SetSoundEffect(effectClip);
        rabbieFadeController.FadeIn();
        StartCoroutine(ActivePreviewBtn());
        
    }

    IEnumerator ActivePreviewBtn()
    {
        yield return new WaitForSeconds(rabbieFadeController.fadeInDuration);
        text.SetActive(true);
        previousBtn.Activate();
        foreach (var spriteMover in spriteMovers)
        {
            spriteMover.StartMovement();
        }
    }
}
