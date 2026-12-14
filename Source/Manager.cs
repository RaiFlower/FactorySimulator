using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Source;

public class Manager
{
    protected readonly GameContext _gameContext;

    public Manager(GameContext context)
    {
        _gameContext = context;
    }

    public virtual void Init() { }
    public virtual void Update() { }
}