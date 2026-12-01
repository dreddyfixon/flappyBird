using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


internal class Bird
{
    Texture2D texture;
    Vector2 position;
    float speed;
    float gravity;

    public Bird(Texture2D texture, Vector2 position, float speed, float gravity)
    {
        this.texture = texture;
        this.position = position;
        this.speed = speed;
        this.gravity = gravity;
    }
}