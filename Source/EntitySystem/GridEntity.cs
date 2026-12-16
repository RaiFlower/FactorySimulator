using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Source.Common;
using Source.RenderSystem;

namespace Source.EntitySystem;

public class GridEntityPrototype : EntityPrototype
{
    public GridEntityPrototype(string name, GameContext gameContext, string sprite, RectangleF collisionBox, RectangleF selectionBox) : base(name, gameContext, sprite, collisionBox, selectionBox)
    {
        
    }

    public override Entity GetEntity(EntityCreationData data)
    {
        return new GridEntity(this, _gameContext, Vector2.Floor(data.Position) + Vector2.One / 2.0f, data.Facing);
    }
}

public class GridEntity : Entity
{
    public GridEntity(EntityPrototype prototype, GameContext gameContext, Vector2 position, Facing facing) : base(prototype, gameContext, position)
    {
        Facing = facing;
    }

    public Facing Facing;

    public override SpriteDrawCallData BuildDrawCallData()
    {
        return new SpriteDrawCallData(
            _gameContext,
            Sprite,
            Position,
            Facing.Id,
            0,
            Color.White
        );
    }

    public SpriteDrawCallData BuildGhostDrawCallData(bool isPlasable)
    {
        return new SpriteDrawCallData(
            _gameContext,
            Sprite,
            Position,
            Facing.Id,
            0,
            (isPlasable ? new Color(190, 255, 133) : new Color(255, 212, 133)) * 0.5f
        );
    }
}