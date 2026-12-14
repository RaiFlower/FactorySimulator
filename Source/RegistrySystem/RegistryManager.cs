using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Source.SceneSystem;
using Source.SceneSystem.Scenes;

namespace Source.RegistrySystem;

public class RegistryManager : Manager
{
    public RegistryManager(GameContext context) : base(context)
    {
        
    }

    public readonly GameObjectSet<Scene> Scenes = new();

    public override void Init()
    {
        Scenes.AddObject(new LevelScene("base:level", _gameContext));
    }

    public event Action OnReferencesResolve;

    public void ResolveReferences()
    {
        OnReferencesResolve?.Invoke();
    }
}