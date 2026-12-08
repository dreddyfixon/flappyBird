using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace flappyBird
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Bird _bird;
        private KeyboardState _previousKeyboardState;
        private Texture2D _birdTexture;
        Texture2D pipeSpriteMap;
        PipeManager pipeManager;
        float timeUntilNextPipe = 6;
        float timeSinceLastPipe = 0;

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
            _birdTexture = Content.Load<Texture2D>("bird");
            _bird = new Bird(_birdTexture, new Vector2(120, GraphicsDevice.Viewport.Height / 2f));

            pipeSpriteMap = Content.Load<Texture2D>("pipeSheet");
            pipeManager = new PipeManager(_graphics, pipeSpriteMap);
            pipeManager.SpawnPipe();
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            KeyboardState keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
            {
                _bird.Flap();
            }
            _previousKeyboardState = keyboardState;

            _bird.Update((float)gameTime.ElapsedGameTime.TotalSeconds);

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

            _spriteBatch.Begin();
            _bird.Draw(_spriteBatch);
            _spriteBatch.End();

            // TODO: Add your drawing code here
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            pipeManager.Draw(_spriteBatch);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
    
}
