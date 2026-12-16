using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Source.AssetSystem;
using Source.EntitySystem;

namespace Source.RenderSystem;

public class RenderManager : Manager
{
    private readonly Texture2D _pixel;

    public readonly Camera Camera;

    public RenderManager(GameContext context) : base(context)
    {
        _pixel = new(context.Graphics.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);

        Camera = new(_gameContext);
    }

    public void DrawSprite(SpriteDrawCallData data)
    {
        _gameContext.SpriteBatch.Draw(
            data.Texture,
            data.DestinationRect,
            data.SourceRect,
            data.Color
            );
    }
}