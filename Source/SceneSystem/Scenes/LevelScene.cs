using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using static Source.InputSystem.InputManager;

namespace Source.SceneSystem.Scenes;

public class LevelScene : Scene
{
    public LevelScene(string name, GameContext gameContext) : base(name, gameContext)
    {
        _squares.Add(new Vector2(-1.0f, -1.0f));
        _squares.Add(new Vector2(1.0f, -1.0f));
        _squares.Add(new Vector2(1.0f, 1.0f));
        _squares.Add(new Vector2(-1.0f, 1.0f));
        _squares.Add(new Vector2(0.0f, 0.0f));
    }

    private List<Vector2> _squares = new();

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
            Vector2 position = _gameContext.RenderManager.Camera.Unproject(_gameContext.InputManager.MousePosition);
            position.Floor();
            if (!_squares.Any(s => s == position))  _squares.Add(position);
        }

        if (_gameContext.InputManager.IsMouseButtonPressed(MouseButtons.Right))
        {
            Vector2 position = _gameContext.RenderManager.Camera.Unproject(_gameContext.InputManager.MousePosition);
            position.Floor();
            if (_squares.Any(s => s == position))  _squares.Remove(position);
        }

        _gameContext.RenderManager.Camera.Scale += _gameContext.InputManager.ScrollDelta * 1.0f / 75.0f * MathF.Sqrt(_gameContext.RenderManager.Camera.Scale);
    }

    public override void Draw()
    {
        base.Draw();

        _squares.ForEach(s => _gameContext.RenderManager.DrawRect(s, _gameContext.AssetManager.Sprites.GetObject("base:missing_texture")));
    }
}