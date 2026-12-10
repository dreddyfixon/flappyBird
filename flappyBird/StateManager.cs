using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace flappyBird
{
    public enum GameState
    {
        Game,
        GameOver,
        Paused,
        Menu,

    }

    internal class StateManager
    {
        public GameState gameState;

        public StateManager(GameState state)
        {
            gameState = state;
        }

        public static void RunGame(float deltaTime, Background background, KeyboardState _previousKeyboardState,
            Bird _bird, GameTime gameTime, float timeSinceLastPipe, float timeUntilNextPipe, PipeManager pipeManager)
        {
            background.Update(deltaTime);

            // TODO: Add your update logic here
            KeyboardState keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
            {
                _bird.Flap();
            }
            _previousKeyboardState = keyboardState;

            _bird.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
            if (!_bird._isDead)
            {
                if (timeSinceLastPipe >= timeUntilNextPipe)
                {
                    pipeManager.SpawnPipe();
                    timeSinceLastPipe = 0;
                }
            }





            timeSinceLastPipe += deltaTime;
            pipeManager.Update(deltaTime, _bird);
        }
    }

    
}
