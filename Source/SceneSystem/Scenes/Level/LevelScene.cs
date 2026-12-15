using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Source.EntitySystem;
using static Source.InputSystem.InputManager;

namespace Source.SceneSystem.Scenes.Level;

public class LevelScene : Scene
{
    public World World;

    public LevelScene(string name, GameContext gameContext) : base(name, gameContext)
    {
        
    }

    public override void Start()
    {
        base.Start();

        World = new World(_gameContext);
        World.AddEntity(_gameContext.RegistryManager.Entities.GetObject("base:test_entity").GetEntity(new Vector2(-1.0f, -1.0f)));
        World.AddEntity(_gameContext.RegistryManager.Entities.GetObject("base:test_entity").GetEntity(new Vector2(1.0f, -1.0f)));
        World.AddEntity(_gameContext.RegistryManager.Entities.GetObject("base:test_entity").GetEntity(new Vector2(1.0f, 1.0f)));
        World.AddEntity(_gameContext.RegistryManager.Entities.GetObject("base:test_entity").GetEntity(new Vector2(-1.0f, 1.0f)));
        World.AddEntity(_gameContext.RegistryManager.Entities.GetObject("base:test_entity").GetEntity(new Vector2(0.0f, 0.0f)));
    }

    public override void Update()
    {
        base.Update();

        Vector2 moveDirection = new Vector2(
            (_gameContext.InputManager.IsKeyPressed(Keys.A) ? -1.0f : 0.0f) +
            (_gameContext.InputManager.IsKeyPressed(Keys.D) ? 1.0f : 0.0f),
            (_gameContext.InputManager.IsKeyPressed(Keys.S) ? -1.0f : 0.0f) +
            (_gameContext.InputManager.IsKeyPressed(Keys.W) ? 1.0f : 0.0f)
        );

        if (moveDirection.LengthSquared() > 1.0f) moveDirection.Normalize();

        _gameContext.RenderManager.Camera.Position += moveDirection * 4.0f * _gameContext.DeltaTime;

        if (_gameContext.InputManager.IsMouseButtonPressed(MouseButtons.Left))
        {
            Vector2 position = Vector2.Floor(_gameContext.RenderManager.Camera.Unproject(_gameContext.InputManager.MousePosition));
            World.AddEntity(_gameContext.RegistryManager.Entities.GetObject("base:test_entity").GetEntity(position));
        }

        if (_gameContext.InputManager.IsMouseButtonPressed(MouseButtons.Right))
        {
            Vector2 position = Vector2.Floor(_gameContext.RenderManager.Camera.Unproject(_gameContext.InputManager.MousePosition));
            World.FindEntity(position, World.QueryType.Collision).ForEach(e => World.RemoveEntity(e));
        }

        _gameContext.RenderManager.Camera.Scale += _gameContext.InputManager.ScrollDelta * 1.0f / 75.0f * MathF.Sqrt(_gameContext.RenderManager.Camera.Scale);
    }

    public override void Draw()
    {
        base.Draw();

        foreach (Entity entity in World.Chunks.Values.SelectMany(c => c.Entities))
        {
            _gameContext.RenderManager.DrawEntity(entity);
        }
    }
}