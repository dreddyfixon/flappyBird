using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace flappyBird
{
    internal class Pipe
    {
        Texture2D bodyTexture;
        Texture2D headTexture;
        float speed;
        float gap; // Space between 
        int smallestGap; 
        float gapDecrease; // how fast gap decreases over time

        public Pipe(Texture2D bodyTexture, Texture2D headTexture, float speed)
        {
            this.bodyTexture = bodyTexture;
            this.headTexture = headTexture;
            this.speed = speed;
        }

        public void Update(float deltaTime)
        {

        }

    }
}
