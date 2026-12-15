using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Source.SceneSystem;

public class SceneManager : Manager
{
    public SceneManager(GameContext context) : base(context)
    {

    }

    public Scene ActiveScene { get; private set; }

    public void SetActiveScene(string name)
    {
        ActiveScene?.End();

        ActiveScene = _gameContext.RegistryManager.Scenes.GetObject(name);
        
        ActiveScene.Start();
    }
}