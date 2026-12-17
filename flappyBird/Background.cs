using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;

namespace flappyBird;

internal class Background
{
    private Texture2D _sky;
    private Texture2D _sky1;
    private Texture2D _hills;
    private Texture2D _hills1;
    private Texture2D _clouds;
    private Texture2D _clouds1;
    private Texture2D _bushes;
    private Texture2D _bushes1;
    private float _skyX = 0;
    private float _sky1X = Settings.ScreenWidth;
    private float _hillsX, _hills1X = Settings.ScreenWidth;
    private float _bushesX, _bushes1X = Settings.ScreenWidth;
    private float _cloudsX, _clouds1X = Settings.ScreenWidth;
    private const float SkyFactor = 0.1f ;
    private const float HillsFactor = 0.5f;
    private const float CloudsFactor = 0.25f;
    private const float BushesFactor = 0.6f;

    public Background()
    {
    }
    public Background(Texture2D Hills, Texture2D Clouds, Texture2D Sky, Texture2D Bushes )
    {
        _hills = Hills;
        _sky = Sky;
        _clouds = Clouds;
        _bushes = Bushes;
    }

    public void Update(float dt, bool isDead)
    {
        if (!isDead)
        {
            _skyX -= Settings.ScrollSpeed * SkyFactor * dt; 
            _sky1X -= Settings.ScrollSpeed * SkyFactor * dt;
            _bushesX -= Settings.ScrollSpeed * BushesFactor * dt;
            _bushes1X -= Settings.ScrollSpeed * BushesFactor * dt;
            _cloudsX -= Settings.ScrollSpeed * CloudsFactor * dt;
            _clouds1X -= Settings.ScrollSpeed * CloudsFactor * dt;
            _hillsX -= Settings.ScrollSpeed * HillsFactor * dt;
            _hills1X -= Settings.ScrollSpeed * HillsFactor * dt;
        }
        else
        {
            _skyX -= 0;
            _bushesX -= 0;
            _cloudsX -= 0;
            _hillsX -= 0;
            _sky1X -= 0;
            _clouds1X -= 0;
            _hills1X -= 0;
            _bushes1X -= 0;
        }
    }

    public void Reposition(int screenWidth)
{
    if (_skyX <= -_sky.Width)
    {
        _skyX = _sky1X + _sky.Width;
    }
    if (_sky1X <= -_sky.Width)
    {
        _sky1X = _skyX + _sky.Width;
    }

    if (_hillsX <= -_hills.Width)
    {
        _hillsX = _hills1X + _hills.Width;
    }
    if (_hills1X <= -_hills.Width)
    {
        _hills1X = _hillsX + _hills.Width;
    }

    if (_cloudsX <= -_clouds.Width)
    {
        _cloudsX = _clouds1X + _clouds.Width;
    }
    if (_clouds1X <= -_clouds.Width)
    {
        _clouds1X = _cloudsX + _clouds.Width;
    }

    if (_bushesX <= -_bushes.Width)
    {
        _bushesX = _bushes1X + _bushes.Width;
    }
    if (_bushes1X <= -_bushes.Width)
    {
        _bushes1X = _bushesX + _bushes.Width;
    }
}

    public void LoadContent(ContentManager content)
    {
        content.RootDirectory = "Content";

        _sky = content.Load<Texture2D>("sky");
        _hills = content.Load<Texture2D>("hills");
        _bushes = content.Load<Texture2D>("bushes");
        _clouds =  content.Load<Texture2D>("clouds");
        _sky1 = content.Load<Texture2D>("sky");
        _hills1 = content.Load<Texture2D>("hills");
        _clouds1 = content.Load<Texture2D>("clouds");
        _bushes1 = content.Load<Texture2D>("bushes");

        _sky1X = _sky.Width;
        _hills1X = _hills.Width;
        _clouds1X = _clouds.Width;
        _bushes1X = _bushes.Width;

    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_sky, new Rectangle((int)_skyX, 0, _sky.Width, _sky.Height), Color.White);
        spriteBatch.Draw(_sky1, new Rectangle ((int)_sky1X,0, _sky.Width, _sky.Height ), Color.White);
        spriteBatch.Draw(_hills, new Rectangle((int)_hillsX, 0, _hills.Width, _hills.Height), Color.White);
        spriteBatch.Draw(_hills1, new Rectangle((int)_hills1X, 0, _hills.Width, _hills.Height), Color.White);
        spriteBatch.Draw(_bushes, new Rectangle((int)_bushesX,0, _bushes.Width, _bushes.Height), Color.White);
        spriteBatch.Draw(_bushes1, new Rectangle((int)_bushes1X, 0, _bushes.Width, _bushes.Height), Color.White);
        spriteBatch.Draw(_clouds, new Rectangle((int)_cloudsX, 0, _clouds.Width, _clouds.Height), Color.White);
        spriteBatch.Draw(_clouds1, new Rectangle((int)_clouds1X, 0, _clouds.Width, _clouds.Height), Color.White);

    }
    
}