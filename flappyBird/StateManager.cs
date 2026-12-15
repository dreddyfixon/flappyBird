using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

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
        public float timeSinceLastPipe = 0;


        public StateManager(GameState state)
        {
            gameState = state;
        }

        public void RunGame(float deltaTime, Background background,
            Bird _bird, GameTime gameTime, PipeManager pipeManager, Sound sound, ScoreManager score)
        {
            float timeUntilNextPipe = 2;

            background.Update(deltaTime, _bird._isDead);

            // TODO: Add your update logic here
            KeyboardState keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
            {
                _bird.Flap();
                sound.PlaySound("flapping", _bird._isDead); // tested the flapping sound effect when space is pressed (David)

            }
            _previousKeyboardState = keyboardState;

            
            if (!_bird._isDead)
            {
                if (timeSinceLastPipe >= timeUntilNextPipe)
                {
                    pipeManager.SpawnPipe();
                    score.AddScore();
                    timeSinceLastPipe = 0;
                }
            }

           
            timeSinceLastPipe += deltaTime;
            pipeManager.Update(deltaTime, _bird);
            _bird.Update((float)gameTime.ElapsedGameTime.TotalSeconds);
        }

        public void RunStart(StateManager stateManager)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Space))
            {
                stateManager.gameState = GameState.Game;
            }
        }

        public void Restart(StateManager stateManager, Bird bird, PipeManager pipeManager)
        {
            bird.Reset();
            pipeManager.Reset();
        }

        public void DrawStart(SpriteBatch batch, Texture2D pixel, SpriteFont font, GraphicsDeviceManager graphics)
        {
            int width = (int)(graphics.PreferredBackBufferWidth * 0.5);
            int height = (int)(graphics.PreferredBackBufferHeight * 0.7);
            Rectangle square = new Rectangle((graphics.PreferredBackBufferWidth / 2) - (width / 2), (graphics.PreferredBackBufferHeight / 2) - (height / 2), width, height);
            batch.Draw(pixel, square, Color.LightGray);
            Vector2 textSize = font.MeasureString("Press SPACE to start");
            Vector2 textPosition = new Vector2(
                square.Center.X - textSize.X / 2,
                square.Center.Y - textSize.Y / 2
                );

            batch.DrawString(font, "Press SPACE to start", textPosition, Color.Black);
        }


        public void DrawGameOver(SpriteBatch batch, Texture2D pixel, SpriteFont font, GraphicsDeviceManager graphics)
        {
            int width = (int)(graphics.PreferredBackBufferWidth * 0.5);
            int height = (int)(graphics.PreferredBackBufferHeight * 0.7);
            Rectangle square = new Rectangle((graphics.PreferredBackBufferWidth / 2) - (width / 2), (graphics.PreferredBackBufferHeight / 2) - (height / 2), width, height);
            batch.Draw(pixel, square, Color.LightGray);
            Vector2 textSize = font.MeasureString("GAME OVER");
            Vector2 textPosition = new Vector2(
                square.Center.X - textSize.X / 2,
                square.Center.Y - textSize.Y / 2
                );

            batch.DrawString(font, "GAME OVER", textPosition, Color.Black);

            
            textSize = font.MeasureString("Press SPACE to restart");
            textPosition = new Vector2(
                square.Center.X - textSize.X / 2,
                square.Center.Y - textSize.Y / 2 + 30
                );

            batch.DrawString(font, "Press SPACE to restart", textPosition, Color.Black);
        }



        public void DrawGame(SpriteBatch _spriteBatch,
            Background background, PipeManager pipeManager, ScoreManager scoreManager, Bird _bird)
        {
            background.Draw(_spriteBatch);
            pipeManager.Draw(_spriteBatch);
            scoreManager.Draw(_spriteBatch);
            _bird.Draw(_spriteBatch);
        }


        public void DrawPause(SpriteBatch batch, Texture2D pixel, SpriteFont font, GraphicsDeviceManager graphics)
        {
            int width = (int)(graphics.PreferredBackBufferWidth * 0.5);
            int height = (int)(graphics.PreferredBackBufferHeight * 0.7);
            Rectangle square = new Rectangle((graphics.PreferredBackBufferWidth / 2) - (width / 2), (graphics.PreferredBackBufferHeight / 2) - (height / 2), width, height);
            batch.Draw(pixel, square, Color.LightGray);
            Vector2 textSize = font.MeasureString("Paused");
            Vector2 textPosition = new Vector2(
                square.Center.X - textSize.X / 2,
                square.Center.Y - textSize.Y / 2
                );

            batch.DrawString(font, "Paused", textPosition, Color.Black);
        }
    }

    
}
