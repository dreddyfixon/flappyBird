using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.IO;
using System.Text.Json;

namespace flappyBird;

internal class ScoreManager
{
    public int _score;
    GraphicsDeviceManager graphics;
    public int _highest;
    public SpriteFont _font;
    Vector2 ScoreTextPosition;
    Vector2 highestPos;
    Vector2 HighScoreTextPosition;

    public ScoreManager(Vector2 position, ContentManager contentManager, GraphicsDeviceManager graphics)
    {
        try
        {
            _highest = int.Parse(File.ReadAllText("highScore"));
        }
        catch
        {
            _highest = 0;
        }
        this.graphics = graphics;
        _score = 0;
        this._font = contentManager.Load<SpriteFont>("spriteFont");

        Vector2 textSize = _font.MeasureString($"Score: {_score.ToString()}");
        ScoreTextPosition = new Vector2(
            (graphics.PreferredBackBufferWidth / 2) - (textSize.X / 2),
            textSize.Y
            );
        textSize = _font.MeasureString($"High Score: {_highest.ToString()}");

        HighScoreTextPosition = new Vector2(
            (graphics.PreferredBackBufferWidth / 2) - (textSize.X / 2),
            textSize.Y + 20
            );
    }

    public int GetScore()
    {
        return _score;
    }
    
    public void AddScore(PipeManager pipeManager)
    {
        try
        {
            _highest = int.Parse(File.ReadAllText("highScore"));
        }
        catch
        {
            _highest = 0;
        }
        
        
        _score++;
        if (_score >= _highest)
        {
            _highest = _score;
        }
        Vector2 textSize = _font.MeasureString($"Score: {_score.ToString()}");
        ScoreTextPosition = new Vector2(
            (graphics.PreferredBackBufferWidth / 2) - (textSize.X / 2),
            textSize.Y
            );
        textSize = _font.MeasureString($"High Score: {_highest.ToString()}");

        HighScoreTextPosition = new Vector2(
            (graphics.PreferredBackBufferWidth / 2) - (textSize.X / 2),
            textSize.Y + 20
            );

        File.WriteAllText("highScore", _highest.ToString());

        if (_score > 0 && _score % 5 == 0)
        {
            pipeManager.speed *= 1.2f;
        }
    }
    
    public void ResetScore()
    { _score = 0; }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.DrawString(_font, $"Score: {_score}", ScoreTextPosition, Color.Black);
        spriteBatch.DrawString(_font, $"High Score: {_highest}", HighScoreTextPosition, Color.Black);

    }

}