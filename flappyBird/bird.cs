using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;



internal class Bird
{
    private Texture2D _sheet;
    private Vector2 _position;
    private float _velocityY;
    private const float Gravity = 980f;
    private const float FlapSpeed = -8f;

    private int _frame;
    private float _frameTimer;
    private float _rotation;

    public void Flap()
    {
        _velocityY = FlapSpeed;
    }

    public void Update(float deltaTime)
    {
        _velocityY += Gravity;
        _position.Y += _velocityY;

        _rotation = MathHelper.Clamp(_velocityY / 10f, -1f, 1f);

        _frameTimer += deltaTime;
        if (_frameTimer >= 0.1f)
        {
            _frame = (_frame + 1) % 3;
            _frameTimer = 0f;   
        }
    }

    public Rectangle Bounds
    {
        get
        {
            return new Rectangle((int)_position.X, (int)_position.Y, _sheet.Width / 3, _sheet.Height);
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sheet, _position, new Rectangle(_frame * (_sheet.Width / 3), 0, _sheet.Width / 3, _sheet.Height), Color.White, _rotation, new Vector2(_sheet.Width / 6, _sheet.Height / 2), 1f, SpriteEffects.None, 0f);
    }
}