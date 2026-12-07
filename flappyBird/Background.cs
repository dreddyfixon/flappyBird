using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace flappyBird;

internal class Background
{
    private Texture2D _sky;
    private Texture2D _hills;
    private Texture2D _clouds;
    private Texture2D _bushes;
    private float _skyX;
    private float hillsX;
    private const float SkyFactor = 0.1f ;
    private const float HillsFactor = 0.5f;
    private const float CloudsFactor = 0.25f;
    private const float BushFactor = 0.6f;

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

    public void Update(float dt )
    {
        _skyX -=  Settings.ScrollSpeed * SkyFactor *  dt;
    }

    public void LoadContent(ContentManager content)
    {
        _sky = content.Load<Texture2D>("sky");
        _hills = content.Load<Texture2D>("hills");
        _bushes = content.Load<Texture2D>("bushes");
        _clouds =  content.Load<Texture2D>("clouds");
        
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        // i'll need to draw the bushes, sky, clouds and hills, hence i need a variable for their position.
        //spriteBatch.Draw();
    }
    
}