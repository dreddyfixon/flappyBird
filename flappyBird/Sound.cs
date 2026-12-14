using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using System;
namespace flappyBird;

public class Sound
{
    //retrieves file from soundManager
    SoundManager soundManager;
    
    public Sound(SoundManager SoundManager, ContentManager content)
    {
        this.soundManager = SoundManager;
        soundManager.LoadContent(content);
        
        
    }
    
    public void PlaySound(string soundName, bool isDead)
    {
        if (!(soundManager._soundEffects.ContainsKey(soundName)))
        {
            Console.WriteLine($"Sound not found: {soundName}");
        }
        SoundEffect sound = soundManager._soundEffects[soundName];
        
        // this is to stop the sound from playing when the bird is dead except sound effect for death (David)
        if (!(isDead) || soundName == "death")
        {
            sound.Play();
        }
        return;

    }
}
    