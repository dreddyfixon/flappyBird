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
    
    public void PlaySound(string soundName)
    {
        if (!(soundManager._soundEffects.ContainsKey(soundName)))
        {
            Console.WriteLine($"Sound not found: {soundName}");
        }
        SoundEffect sound = soundManager._soundEffects[soundName];
        sound.Play();

    }
}
    