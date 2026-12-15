using flappyBird;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

internal class Bird
{
    private enum Animation
    {
        Idle,
        Up,
        Down,
        Dead
    }

    private readonly Texture2D _sheet;
    PipeManager pipeManager;
    private readonly Vector2 _frameSize;
    private Vector2 _position;
    private float _velocityY;
    private const float Gravity = 1800f;
    private const float FlapSpeed = -480f;
    private const float IdleVelocityThreshold = 30f;
    private const float FlapBounceDuration = 0.24f;
    private const float DeathSplatDuration = 0.18f;

    private Animation _animation = Animation.Idle;
    private float _flapBounceElapsed = FlapBounceDuration;
    private float _deathElapsed;
    public bool _isDead;
    Vector2 startPos;

    public Bird(Texture2D sheet, Vector2 position, PipeManager pipeMan)
    {
        startPos = position;
        _sheet = sheet;
        _frameSize = new Vector2(sheet.Width / 2, sheet.Height / 2);
        _position = position;
        this.pipeManager = pipeMan;
    }

    public void Flap()
    {
        if (!_isDead)
        {
            _velocityY = FlapSpeed;
            _flapBounceElapsed = 0f;
        }
    }

    public void Die()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;
        _deathElapsed = 0f;
        _animation = Animation.Dead;
    }

    public void Update(float deltaTime)
    {
        if (_isDead)
        {
            _deathElapsed += deltaTime;
        }
        else
        {
            if (_flapBounceElapsed < FlapBounceDuration)
            {
                _flapBounceElapsed += deltaTime;
            }
        }

        _position.Y += _velocityY * deltaTime;
        _velocityY += Gravity * deltaTime;

        if (_isDead)
        {
            _animation = Animation.Dead;
        }
        else if (_velocityY < -IdleVelocityThreshold)
        {
            _animation = Animation.Up;
        }
        else if (_velocityY > IdleVelocityThreshold)
        {
            _animation = Animation.Down;
        }
        else
        {
            _animation = Animation.Idle;
        }

        if (pipeManager.CheckCollision(this))
        {
            Die();
        }
        if (_isDead)
        {
            _velocityY = 0;
        }
    }

    public Rectangle Bounds
    {
        get
        {
            return new Rectangle(
                (int)(_position.X - _frameSize.X / 2),
                (int)(_position.Y - _frameSize.Y / 2),
                (int)_frameSize.X,
                (int)_frameSize.Y);
        }
    }

    public void Reset()
    {
        _position = startPos;
        _isDead = false;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Point cell = _animation switch
        {
            Animation.Up => new Point(1, 0),
            Animation.Down => new Point(0, 1),
            Animation.Dead => new Point(1, 1),
            _ => new Point(0, 0)
        };
        var source = new Rectangle(
            (int)(cell.X * _frameSize.X),
            (int)(cell.Y * _frameSize.Y),
            (int)_frameSize.X,
            (int)_frameSize.Y);

        var scale = Vector2.One;
        var position = _position;
        if (_isDead)
        {
            var progress = MathHelper.Clamp(_deathElapsed / DeathSplatDuration, 0f, 1f);
            var squash = MathHelper.SmoothStep(1f, 0.35f, progress);
            var spread = MathHelper.SmoothStep(1f, 1.4f, progress);
            scale = new Vector2(spread, squash);
            position.Y += _frameSize.Y * (1f - squash) / 2f;
        }
        else if (_flapBounceElapsed < FlapBounceDuration)
        {
            var progress = _flapBounceElapsed / FlapBounceDuration;
            var pulse = MathF.Sin(progress * MathF.PI * 2f);
            scale = new Vector2(1f + 0.12f * pulse, 1f - 0.18f * pulse);
        }

        spriteBatch.Draw(_sheet, position, source, Color.White, 0f,
            _frameSize / 2f, scale, SpriteEffects.None, 0f);
    }
}