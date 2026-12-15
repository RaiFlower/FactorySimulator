using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Source.AssetSystem;

public class AssetManager : Manager
{
    public GameObjectSet<Sprite> Sprites = new();

    public AssetManager(GameContext context) : base(context)
    {

    }

    public event Action OnAssetsLoad;

    public override void Init()
    {
        base.Init();

        Sprites.AddObject(new("base:missing_texture", "textures/missing_texture", 1.0f, _gameContext));
        Sprites.AddObject(new("base:storage_crate", "textures/entities/storage_crate", 1.0f, _gameContext));
    }

    public void LoadAsssets()
    {
        OnAssetsLoad?.Invoke();
    }
}