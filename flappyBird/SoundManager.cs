using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using System;

namespace flappyBird;

public class SoundManager
{
    public Dictionary<string , SoundEffect> _soundEffects = new Dictionary<string, SoundEffect>();

    public SoundManager()
    {
    }

    public void LoadContent(ContentManager content)
    {
        LoadSound(content, "flapping");
        LoadSound(content, "Thud_sound");
    }
    public void LoadSound(ContentManager content, string soundName)
    {
        _soundEffects [soundName] = content.Load<SoundEffect>(soundName);

    }
    
    
}