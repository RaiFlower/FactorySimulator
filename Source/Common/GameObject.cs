using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Source.Common;

public class GameObject
{
    public readonly string Name;

    protected readonly GameContext _gameContext;

    public GameObject(string name, GameContext gameContext)
    {
        Name = name;

        _gameContext = gameContext;
    }
}
