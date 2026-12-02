using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;

namespace flappyBird;

public class ScoreManager
{
    private int LoadHighScore() // Loads the high score from a file
    {
        int highest = 0;
        if (File.Exists("highscore.txt"))
        {
            string text = File.ReadAllText("highscore.txt");
            // highest = text 
            Int32.TryParse(text, out highest);
        }
        return highest;
    }

    public void SaveHighScore(int score) // adds high score to text file 
    {
        File.WriteAllText("highscore.txt",score.ToString());
        // highscore file should be created before calling this method
    }

}