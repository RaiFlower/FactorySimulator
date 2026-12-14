using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Source.RenderSystem;

public class Camera
{
    private readonly GameContext _gameContext;

    private readonly float _minZoom = 10.0f;
    private readonly float _maxZoom = 200.0f;

    public Camera(GameContext gameContext)
    {
        _gameContext = gameContext;

        Position = Vector2.One / 2.0f;
        Scale = 100.0f;
    }

    public Vector2 Position
    {
        get;
        set
        {
            field = value;
            UpdateMatrices();
        }
    }

    public float Scale
    {
        get;
        set
        {
            field = MathF.Max(_minZoom, MathF.Min(value, _maxZoom));
            UpdateMatrices();
        }
    }

    public int IntScale => (int)MathF.Round(Scale);

    private Matrix _projectMatrix = Matrix.Identity;
    private Matrix _unprojectMatrix = Matrix.Identity;

    private void UpdateMatrices()
    {
        _projectMatrix =
            Matrix.CreateTranslation(-Position.X, -Position.Y, 0.0f) *
            Matrix.CreateScale(IntScale, -IntScale, 1) *
            Matrix.CreateTranslation(
                _gameContext.ViewportSize.X / 2, 
                _gameContext.ViewportSize.Y / 2, 
                0
            );

        _unprojectMatrix = Matrix.Invert(_projectMatrix);
    }

    public Vector2 Project(Vector2 point)
    {
        return Vector2.Transform(point, _projectMatrix);
    }

    public Vector2 Unproject(Vector2 point)
    {
        return Vector2.Transform(point, _unprojectMatrix);
    }
}