using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
    

namespace flappyBird;

public class ScoreManager
{
    private int LoadHighScore()
    {
        int highest = 0;
        if (File.Exists("highscore.txt"))
        {
            string text = File.ReadAllText;
            // highest = text 
        }
        return highest;
    }
}