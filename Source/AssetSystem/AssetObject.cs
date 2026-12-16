using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Source.Common;

namespace Source.AssetSystem;

public class AssetObject : GameObject
{
    protected string _path;

    public AssetObject(string name, string path, GameContext gameContext) : base(name, gameContext)
    {
        _path = path;

        _gameContext.AssetManager.OnAssetsLoad += Load;
    }

    public virtual void Load() { }
}