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
        float speed = 150f;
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

        public void SpawnPipe()
        {
            gap = rand.Next(120, 180);
            topHeight = rand.Next(64, _graphics.PreferredBackBufferHeight - (int)gap);
            
            Pipe pipe = new Pipe(texture, speed, _graphics, topHeight, gap);
            pipes.Add(pipe);
        }

        public void Update(float deltaTime)
        {
            foreach (Pipe pipe in pipes)
            {
                pipe.Update(deltaTime);
            }
        }

        public void Draw(SpriteBatch batch)
        {
            foreach (Pipe pipe in pipes)
            {
                pipe.Draw(batch);
            }
        }
    }
}
