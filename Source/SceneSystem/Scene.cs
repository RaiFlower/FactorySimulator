using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Source.Common;
using Source.RegistrySystem;

namespace Source.SceneSystem;

public class Scene : GameObject
{
    public Scene(string name, GameContext gameContext) : base(name, gameContext)
    {
        
    }

    public virtual void Start() { }
    public virtual void Update() { }
    public virtual void Draw() { }
    public virtual void End() { }
}