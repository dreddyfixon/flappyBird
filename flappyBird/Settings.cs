using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Content;

namespace flappyBird;

public enum GameState { Ready, Playing, GameOver }
public static class Settings
{
    public const int ScreenWidth = 920 ;
    public const int ScreenHeight = 1080;
    public const int GroundHeight = 100;
    public const float ScrollSpeed = 100 ;
}
