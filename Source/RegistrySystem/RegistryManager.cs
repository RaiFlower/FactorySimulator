using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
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

    public override void Init()
    {
        Scenes.AddObject(new LevelScene("base:level", _gameContext));

        Entities.AddObject(new EntityPrototype(
            "base:test_entity", 
            _gameContext, 
            _gameContext.AssetManager.Sprites.GetObject("base:storage_crate"), 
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