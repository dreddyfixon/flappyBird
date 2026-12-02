using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


internal class Bird
{
    private Texture2D _sheet;
    private Vector2 _position;
    private float _velocityY;
    private const float Gravity = 0.5f;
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
    }

}