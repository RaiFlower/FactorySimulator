using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Source.AssetSystem;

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

    public void DrawRect(Vector2 position, Sprite sprite)
    {
        Vector2 projectedPosition = Camera.Project(position);
        Vector2 projectedSize = Vector2.One * sprite.Scale * Camera.IntScale;

        _gameContext.SpriteBatch.Draw(
            sprite.Texture,
            new Rectangle(
                (int)projectedPosition.X,
                (int)projectedPosition.Y - (int)projectedSize.Y,
                (int)projectedSize.X,
                (int)projectedSize.Y
                ),
            Color.White
            );
    }
}