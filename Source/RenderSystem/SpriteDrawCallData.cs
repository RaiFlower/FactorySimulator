using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Source.AssetSystem;

namespace Source.RenderSystem;

public class SpriteDrawCallData
{
    public readonly Texture2D Texture;
    public readonly Rectangle DestinationRect;
    public readonly Rectangle SourceRect;
    public readonly Color Color;

    public SpriteDrawCallData(GameContext gameContext, Sprite sprite, Vector2 position, int variant, int frame, Color tint)
    {
        Texture = sprite.Texture;

        Vector2 projectedPosition = gameContext.RenderManager.Camera.Project(position - sprite.InWorldFrameSize / 2.0f);
        Vector2 projectedSize = sprite.InWorldFrameSize * gameContext.RenderManager.Camera.IntScale;

        DestinationRect = new Rectangle(
            (int)projectedPosition.X,
            (int)projectedPosition.Y - (int)projectedSize.Y,
            (int)projectedSize.X,
            (int)projectedSize.Y
        );

        SourceRect = sprite.GetSourceRect(variant, frame);

        Color = tint;
    }
}