using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace flappyBird
{
    internal class Pipe
    {
        Texture2D texture;
        Rectangle headSource = new Rectangle(0, 0, 32, 32);
        Rectangle bodySource = new Rectangle(32, 0, 32, 32);
        public Rectangle boundsTop;
        public Rectangle boundsBottom;
        public Vector2 position;
        public float speed;
        float gap; // Space between 
        int topHeight; // height of the top of the gap;
        SpriteEffects spriteEffect;
        float rotation;
        public bool hasPassed = false;
        GraphicsDeviceManager _graphics;
        
        public Pipe(Texture2D spriteMap, float speed, GraphicsDeviceManager _graphics, int topHeight, float gap)
        {
            texture = spriteMap;
            this.speed = speed;
            position.X = _graphics.PreferredBackBufferWidth + 64;
            position.Y = topHeight;
            this.topHeight = topHeight;
            this.gap = gap;
            this._graphics = _graphics;
        }

        public void Update(float deltaTime)
        {
            position.X -= speed * deltaTime;
            boundsTop = new Rectangle(
                (int)position.X - 64,
                0,
                64,
                topHeight-4);
            boundsBottom = new Rectangle((int)position.X - 64, 
                (int)topHeight + (int)gap + 4, 
                64, 
                _graphics.PreferredBackBufferHeight-((int)topHeight + (int)gap));
        }

        public void Draw(SpriteBatch batch)
        {
            // Draw top head
            batch.Draw(texture, new Vector2(position.X, position.Y), headSource, Color.White, (float)(180 * (Math.PI / 180)), Vector2.Zero, 2f, SpriteEffects.None, 0f);

            // Draw top body
            int bodysNeeded;
            bodysNeeded = (int)(topHeight / 32);
            for (int i = 0; i < bodysNeeded; i++)
            {
                batch.Draw(texture, new Vector2(position.X, position.Y - (i * 32) - 64 ), bodySource, Color.White, (float)(180 * (Math.PI / 180)), Vector2.Zero, 2f, SpriteEffects.None, 0f);

            }

            // Draw bottom head
            batch.Draw(texture, new Vector2(position.X - 64, position.Y + gap), headSource, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.FlipHorizontally, 0f);

            // Draw bottom body
            bodysNeeded = (int)((_graphics.PreferredBackBufferHeight - (position.Y + gap + 32)) / 32);
            for (int i = 0; i < bodysNeeded; i++)
            {
                batch.Draw(texture, new Vector2(position.X - 64, position.Y + gap + 64 + (i * 64)), bodySource, Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.FlipHorizontally, 0f);

            }
        }

        

    }
}
