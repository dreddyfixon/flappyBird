using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace flappyBird;

internal class ScoreManager
{
    public int _score;
    public int _highest;
    private SpriteFont _font;
    public Vector2 _position;

    public ScoreManager(Vector2 position, ContentManager contentManager)
    {
        this._position = position;
        _score = 0;
        this._font = contentManager.Load<SpriteFont>("spriteFont");
    }

    public int GetScore()
    {
        return _score;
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