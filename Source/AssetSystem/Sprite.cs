using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Graphics;

namespace Source.AssetSystem;

public class Sprite : AssetObject
{
    public Texture2D Texture { get; private set; }
    public float Scale;

    public Sprite(string name, string path, float scale, GameContext gameContext) : base(name, path, gameContext)
    {
        Scale = scale;
    }

    public override void Load()
    {
        base.Load();

        Texture = _gameContext.ContentManager.Load<Texture2D>(_path);
    }
}