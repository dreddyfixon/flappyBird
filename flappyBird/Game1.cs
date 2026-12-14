using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace flappyBird
{
    public class Game1 : Game
    {
        StateManager stateManager;
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Bird _bird;
        private KeyboardState _previousKeyboardState;
        private Texture2D _pixel;
        private Texture2D _birdTexture;
        Texture2D pipeSpriteMap;
        PipeManager pipeManager;
        Sound sound;
        SoundManager soundManager;
        float timeUntilNextPipe = 2;
        float timeSinceLastPipe = 0;
        private ScoreManager scoreManager;
        private Vector2 scorePosition;
        private Background background;
        private KeyboardState previousKeyPress;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferHeight = 600;
            _graphics.PreferredBackBufferWidth = 400;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            stateManager = new StateManager(GameState.Game);
            base.Initialize();
        }
        protected override void LoadContent()
        {
            
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            scorePosition = new Vector2(_graphics.PreferredBackBufferWidth / 2, 20);
            scoreManager = new ScoreManager(scorePosition, Content);
            background = new Background();
            background.LoadContent(Content);
            _birdTexture = Content.Load<Texture2D>("bird");
            pipeSpriteMap = Content.Load<Texture2D>("pipeSheet");
            pipeManager = new PipeManager(_graphics, pipeSpriteMap);
            _bird = new Bird(_birdTexture, new Vector2(_graphics.PreferredBackBufferWidth / 2, GraphicsDevice.Viewport.Height / 2f), pipeManager);

            pipeManager.SpawnPipe();

            soundManager = new SoundManager(); // initialised soud manager with content manager (David)
            soundManager.LoadContent(this.Content); 
            sound = new Sound(soundManager, this.Content);

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            background.Update(deltaTime, _bird._isDead);
            
            // TODO: Add your update logic here
            KeyboardState keyboardState = Keyboard.GetState();
            if (keyboardState.IsKeyDown(Keys.Space) && _previousKeyboardState.IsKeyUp(Keys.Space))
            {
                _bird.Flap();
                sound.PlaySound("flapping", _bird._isDead); // tested the flapping sound effect when space is pressed (David)
            }
            _previousKeyboardState = keyboardState;
            KeyboardState keyboardState = Keyboard.GetState();

            if (keyboardState.IsKeyDown(Keys.Escape) &&
                _previousKeyboardState.IsKeyUp(Keys.Escape))
            {
                if (stateManager.gameState == GameState.Game)
                {
                    stateManager.gameState = GameState.Paused;
                }
                else if (stateManager.gameState == GameState.Paused)
                {
                    stateManager.gameState = GameState.Game;
                }
            }

            // stop background from moving when bird is dead (David)
        
            timeSinceLastPipe += deltaTime;
            pipeManager.Update(deltaTime, _bird);

            _previousKeyboardState = keyboardState;

            if (stateManager.gameState == GameState.Game)
            {
                stateManager.RunGame(deltaTime, background, _bird, gameTime, pipeManager);
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            
            if (stateManager.gameState == GameState.Game)
            {
                stateManager.DrawGame(_spriteBatch, background, pipeManager, scoreManager, _bird);
            }

            if (stateManager.gameState == GameState.Paused)
            {
                stateManager.DrawGame(_spriteBatch, background, pipeManager, scoreManager, _bird);
                stateManager.DrawPause(_spriteBatch, _pixel, scoreManager._font, _graphics);
            }
            //pipeManager.RenderHitbox(_spriteBatch, _pixel);
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
    
}
