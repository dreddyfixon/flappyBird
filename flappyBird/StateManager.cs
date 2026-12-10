using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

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
        KeyboardState _previousKeyboardState = Keyboard.GetState();
        float timeSinceLastPipe = 0;


        public StateManager(GameState state)
        {
            gameState = state;
        }

        public void RunGame(float deltaTime, Background background,
            Bird _bird, GameTime gameTime, PipeManager pipeManager)
        {
            float timeUntilNextPipe = 2;

            background.Update(deltaTime);

            // TODO: Add your update logic here
            KeyboardState keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
            {
                _bird.Flap();
            }
            _previousKeyboardState = keyboardState;

            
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
            _bird.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
        }

        public void DrawGame(SpriteBatch _spriteBatch,
            Background background, PipeManager pipeManager, ScoreManager scoreManager, Bird _bird)
        {
            background.Draw(_spriteBatch);
            pipeManager.Draw(_spriteBatch);
            scoreManager.Draw(_spriteBatch);
            _bird.Draw(_spriteBatch);
        }


        public void DrawPause(SpriteBatch _spriteBach, Texture2D pixel)
        {

        }
    }

    
}
