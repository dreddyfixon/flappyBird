using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace flappyBird
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D pipeSpriteMap;
        PipeManager pipeManager;
        float timeUntilNextPipe = 6;
        float timeSinceLastPipe = 0;
        private ScoreManager scoreManager;
        private Vector2 scorePosition;
        private Background background;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            scorePosition = new Vector2(_graphics.PreferredBackBufferWidth / 2, 20);
            scoreManager = new ScoreManager(scorePosition, Content);
            background = new Background();
            background.LoadContent(Content);
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            background.Update(deltaTime);
            
            // TODO: Add your update logic here

            if (timeSinceLastPipe >= timeUntilNextPipe)
            {
                pipeManager.SpawnPipe();
                timeSinceLastPipe = 0;
            }




            timeSinceLastPipe += deltaTime;
            pipeManager.Update(deltaTime);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            background.Draw(_spriteBatch);
            scoreManager.Draw(_spriteBatch);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
    
}
