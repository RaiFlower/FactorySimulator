using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;
using Source.Common;

namespace Source.AssetSystem;

public class AssetManager : Manager
{
    public GameObjectSet<Sprite> Sprites = new();

    public AssetManager(GameContext context) : base(context)
    {

    }

    public event Action OnAssetsLoad;

    public void RegisterAssets()
    {
        Sprites.AddObject(new("base:missing_texture", "textures/missing_texture", _gameContext, 100, 1, 1));
        Sprites.AddObject(new("base:storage_crate", "textures/entities/belt", _gameContext, 100, 4, 1));
    }

    public void LoadAsssets()
    {
        OnAssetsLoad?.Invoke();
    }
}