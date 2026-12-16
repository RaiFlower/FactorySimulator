using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Source.AssetSystem;

public class Sprite : AssetObject
{
    public Texture2D Texture { get; private set; }
    public int Scale;

    public int Variants;
    public int Frames;

    public int FrameWidth;
    public int FrameHeight;

    public Vector2 InWorldFrameSize;

    public Sprite(string name, string path, GameContext gameContext, int scale,  int variants, int frames) : base(name, path, gameContext)
    {
        Scale = scale;

        Variants = variants;
        Frames = frames;
    }

    public override void Load()
    {
        base.Load();

        Texture = _gameContext.ContentManager.Load<Texture2D>(_path);

        FrameWidth = Texture.Width / Variants;
        FrameHeight = Texture.Height / Frames;

        InWorldFrameSize = new Vector2(FrameWidth / Scale, FrameHeight / Scale);
    }

    public Rectangle GetSourceRect(int variant, int frame)
    {
        return new(
            variant * FrameWidth,
            frame * FrameHeight,
            FrameWidth,
            FrameHeight
        );
    }
}