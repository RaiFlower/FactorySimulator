using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Source.Common;
using Source.EntitySystem;
using Source.SceneSystem;
using Source.SceneSystem.Scenes.Level;

namespace Source.RegistrySystem;

public class RegistryManager : Manager
{
    public RegistryManager(GameContext context) : base(context)
    {
        
    }

    public readonly GameObjectSet<Scene> Scenes = new();
    public readonly GameObjectSet<EntityPrototype> Entities = new();
    public readonly GameObjectSet<GridEntityPrototype> GridEntities = new();

    public void LoadRegistries()
    {
        Scenes.AddObject(new LevelScene("base:level", _gameContext));

        GridEntities.AddObject(new GridEntityPrototype(
            "base:test_entity", 
            _gameContext, 
            "base:storage_crate", 
            RectangleF.BuildSquare(1.0f), 
            RectangleF.BuildSquare(1.0f)
            ));
    }

    public event Action OnReferencesResolve;

    public void ResolveReferences()
    {
        OnReferencesResolve?.Invoke();
    }
}