using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Source.AssetSystem;
using Source.Common;
using Source.RegistrySystem;
using Source.RenderSystem;
using Source.SceneSystem.Scenes.Level;

namespace Source.EntitySystem;

public class EntityPrototype : RegistryObject
{
    public readonly RectangleF CollisionBox;
    public readonly RectangleF SelectionBox;

    public readonly GameObjectReference<Sprite> Sprite;
    
    public EntityPrototype(string name, GameContext gameContext, string sprite,  RectangleF collisionBox, RectangleF selectionBox) : base(name, gameContext)
    {
        CollisionBox = collisionBox;
        SelectionBox = selectionBox;
        
        Sprite = new(sprite, _gameContext);
    }

    public virtual Entity GetEntity(EntityCreationData data) => new(this, _gameContext, data.Position);

    public override void ResolveReferences()
    {
        base.ResolveReferences();

        Sprite.Resolve();
    }
}

public class Entity
{
    public EntityPrototype Prototype;

    protected GameContext _gameContext;

    public Vector2 Position;

    public World World;
    public Chunk Chunk;

    public RectangleF CollisionBox;
    public RectangleF SelectionBox;

    public Sprite Sprite => Prototype.Sprite.Value;

    public Entity(EntityPrototype prototype, GameContext gameContext, Vector2 position)
    {
        Prototype = prototype;

        _gameContext = gameContext;

        Position = position;

        CollisionBox = prototype.CollisionBox.Translated(position);
        SelectionBox = prototype.SelectionBox.Translated(position);
    }

    public virtual SpriteDrawCallData BuildDrawCallData()
    {
        return new SpriteDrawCallData(
            _gameContext,
            Sprite,
            Position,
            0,
            0,
            Color.White
        );
    }
}