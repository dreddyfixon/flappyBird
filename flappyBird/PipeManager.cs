using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace flappyBird
{
    internal class PipeManager
    {
        List<Pipe> pipes = new List<Pipe>();
        Random rand = new Random();
        Texture2D texture;
        GraphicsDeviceManager _graphics;
        public float speed = 150f;
        int topHeight;
        float gap;
        float timeSinceLastPipe = 50;

        bool pipeSpawning = false;

        public PipeManager(GraphicsDeviceManager graphics, Texture2D texture)
        {
            this._graphics = graphics;
            this.texture = texture;
        }


        public void Start()
        {
            pipeSpawning = true;
        }

        public void Stop()
        {
            pipeSpawning = false;
        }
        public void RenderHitbox(SpriteBatch _batch, Texture2D texture)
        {
            foreach (Pipe pipe in pipes)
            {
                _batch.Draw(texture, pipe.boundsTop, Color.Red);
                _batch.Draw(texture, pipe.boundsBottom, Color.Red);
            }
        }

        public void SpawnPipe()
        {
            gap = rand.Next(120, 180);
            topHeight = rand.Next(64, _graphics.PreferredBackBufferHeight - (int)gap);
            
            Pipe pipe = new Pipe(texture, speed, _graphics, topHeight, gap);
            pipes.Add(pipe);
        }

        public void Update(float deltaTime, Bird bird)
        {
            foreach (Pipe pipe in pipes)
            {
                pipe.Update(deltaTime);
                
            }
         
            //for (int i = 0; i <= pipes.Count; i++)
            //{
            //    if (pipes.e)
            //    {
            //        if (pipes[i].position.X <= 0)
            //        {
            //            pipes.RemoveAt(i);
            //        }
            //    }
                
            //}
        }

        public void Reset()
        {
            pipes = new List<Pipe>();

        }

        public void Draw(SpriteBatch batch)
        {
            foreach (Pipe pipe in pipes)
            {
                pipe.Draw(batch);
            }
        }

        public bool CheckCollision(Bird bird)
        {
            foreach (Pipe pipe in pipes)
            {
                if (pipe.boundsTop.Intersects(bird.Bounds))
                {
                    return true;
                }
                else if (pipe.boundsBottom.Intersects(bird.Bounds))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
