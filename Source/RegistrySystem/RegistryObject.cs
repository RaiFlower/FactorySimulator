using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Source.Common;

namespace Source.RegistrySystem;

public class RegistryObject : GameObject
{
    public RegistryObject(string name, GameContext gameContext) : base(name, gameContext)
    {
        _gameContext.RegistryManager.OnReferencesResolve += ResolveReferences;
    }

    public virtual void ResolveReferences() { }
}