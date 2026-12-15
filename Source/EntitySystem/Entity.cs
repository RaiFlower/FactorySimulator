using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Source.AssetSystem;
using Source.RegistrySystem;
using Source.SceneSystem.Scenes.Level;

namespace Source.EntitySystem;

public class EntityPrototype : RegistryObject
{
    public readonly RectangleF CollisionBox;
    public readonly RectangleF SelectionBox;

    public readonly Sprite Sprite;
    
    public EntityPrototype(string name, GameContext gameContext, Sprite sprite, RectangleF collisionBox, RectangleF selectionBox) : base(name, gameContext)
    {
        CollisionBox = collisionBox;
        SelectionBox = selectionBox;
        
        Sprite = sprite;
    }

    public virtual Entity GetEntity(Vector2 position) => new Entity(this, position);
}

public class Entity
{
    public EntityPrototype Prototype;

    public Vector2 Position;

    public World World;
    public Chunk Chunk;

    public RectangleF CollisionBox;
    public RectangleF SelectionBox;

    public Sprite Sprite => Prototype.Sprite;

    public Entity(EntityPrototype prototype, Vector2 position)
    {
        Prototype = prototype;

        Position = position;

        CollisionBox = prototype.CollisionBox.Translated(position);
        SelectionBox = prototype.SelectionBox.Translated(position);
    }
}