using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Source.Common;
using Source.EntitySystem;
using static Source.InputSystem.InputManager;

namespace Source.SceneSystem.Scenes.Level;

public class LevelScene : Scene
{
    public World World;

    public Facing BuildFacing;

    public GridEntity BuildGhost;

    public Vector2 InWorldMousePosition;

    public LevelScene(string name, GameContext gameContext) : base(name, gameContext)
    {

    }

    public override void Start()
    {
        base.Start();

        World = new World(_gameContext);
        // World.AddEntity(_gameContext.RegistryManager.GridEntities.GetObject("base:test_entity").GetEntity(new Vector2(-1.0f, -1.0f)));
        // World.AddEntity(_gameContext.RegistryManager.GridEntities.GetObject("base:test_entity").GetEntity(new Vector2(1.0f, -1.0f)));
        // World.AddEntity(_gameContext.RegistryManager.GridEntities.GetObject("base:test_entity").GetEntity(new Vector2(1.0f, 1.0f)));
        // World.AddEntity(_gameContext.RegistryManager.GridEntities.GetObject("base:test_entity").GetEntity(new Vector2(-1.0f, 1.0f)));
        // World.AddEntity(_gameContext.RegistryManager.GridEntities.GetObject("base:test_entity").GetEntity(new Vector2(0.0f, 0.0f)));

        EntityCreationData entityCreationData = new() { Position = Vector2.Zero, Facing = BuildFacing };
        BuildGhost = (GridEntity)_gameContext.RegistryManager.GridEntities.GetObject("base:test_entity").GetEntity(entityCreationData);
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

        InWorldMousePosition = _gameContext.RenderManager.Camera.Unproject(_gameContext.InputManager.MousePosition);

        BuildGhost.Position = Vector2.Floor(InWorldMousePosition) + Vector2.One / 2.0f;

        if (_gameContext.InputManager.WasKeyJustPressed(Keys.R))
        {
            if (_gameContext.InputManager.IsKeyPressed(Keys.LeftShift))
            {
                BuildFacing.Rotate(1);
            }
            else
            {
                BuildFacing.Rotate(-1);
            }

            BuildGhost.Facing = BuildFacing;
        }

        if (_gameContext.InputManager.IsMouseButtonPressed(MouseButtons.Left))
        {
            EntityCreationData entityCreationData = new() { Position = InWorldMousePosition, Facing = BuildFacing };
            World.AddEntity(_gameContext.RegistryManager.GridEntities.GetObject("base:test_entity").GetEntity(entityCreationData));
        }

        if (_gameContext.InputManager.IsMouseButtonPressed(MouseButtons.Right))
        {
            World.FindEntity(InWorldMousePosition, World.QueryType.Collision).ForEach(e => World.RemoveEntity(e));
        }

        _gameContext.RenderManager.Camera.Scale += _gameContext.InputManager.ScrollDelta * 1.0f / 75.0f * MathF.Sqrt(_gameContext.RenderManager.Camera.Scale);
    }

    public override void Draw()
    {
        base.Draw();

        foreach (Entity entity in World.Chunks.Values.SelectMany(c => c.Entities))
        {
            _gameContext.RenderManager.DrawSprite(entity.BuildDrawCallData());
        }

        _gameContext.RenderManager.DrawSprite(BuildGhost.BuildGhostDrawCallData(World.FindEntity(InWorldMousePosition, World.QueryType.Collision).Count == 0));
    }
}