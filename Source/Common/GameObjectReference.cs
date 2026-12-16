using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Source.AssetSystem;
using Source.EntitySystem;
using Source.SceneSystem;

namespace Source.Common;

public class GameObjectReference<T>
{
    public readonly string Name;

    private readonly GameContext _gameContext;

    public T Value;

    public GameObjectReference(string name, GameContext gameContext)
    {
        Name = name;

        _gameContext = gameContext;
    }

    public void Resolve()
    {
        Value = typeof(T) switch
        {
            Type t when t == typeof(Sprite) => (T)(object)_gameContext.AssetManager.Sprites.GetObject(Name),

            Type t when t == typeof(Scene) => (T)(object)_gameContext.RegistryManager.Scenes.GetObject(Name),
            Type t when t == typeof(EntityPrototype) => (T)(object)_gameContext.RegistryManager.Entities.GetObject(Name),
            Type t when t == typeof(GridEntityPrototype) => (T)(object)_gameContext.RegistryManager.GridEntities.GetObject(Name),

            _ => throw new NotSupportedException()
        };
    }
}