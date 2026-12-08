using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;

namespace flappyBird;

internal class ScoreManager
{
    private int _score;
    private int _highest;
    private SpriteFont _font;
    private Vector2 _position = new Vector2(Settings.ScreenWidth, Settings.ScreenHeight);
    
    private int LoadHighScore() // Loads the high score from a file
    {
        int _highest = 0;
        if (File.Exists("highscore.txt"))
        {
            string text = File.ReadAllText("highscore.txt");
            // highest = text 
            Int32.TryParse(text, out _highest);
        }
        return _highest;
    }

    public void SaveHighScore(int score) // adds high score to text file 
    {
        File.WriteAllText("highscore.txt",score.ToString());
        // highscore file should be created before calling this method
    }

    public void AddScore()
    { _score++;}
    
    public void ResetScore()
    { _score = 0; }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.DrawString(_font, $"Score: {_score}", _position, Color.White);

    }

}