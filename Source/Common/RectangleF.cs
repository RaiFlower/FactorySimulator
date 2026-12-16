using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Source.Common;

public class RectangleF
{
    public readonly Vector2 Min;
    public readonly Vector2 Max;

    public RectangleF(Vector2 min, Vector2 max)
    {
        Min = min;
        Max = max;
    }

    public RectangleF Translated(Vector2 offset)
    {
        return new RectangleF(
            Min + offset,
            Max + offset
        );
    }

    public bool Intersects(Vector2 point)
    {
        return
            point.X > Min.X &&
            point.X < Max.X &&
            point.Y > Min.Y &&
            point.Y < Max.Y;
    }

    public bool Intersects(RectangleF other)
    {
        return
            Min.X < other.Max.X &&
            Max.X > other.Min.X &&
            Min.Y < other.Max.Y &&
            Max.Y > other.Min.Y;
    }

    public static RectangleF BuildSquare(float size)
    {
        return new RectangleF(
            new Vector2(-size / 2.0f, -size / 2.0f),
            new Vector2(size / 2.0f, size / 2.0f)
        );
    }
    
    public static RectangleF BuildRectangle(float width, float height)
    {
        return new RectangleF(
            new Vector2(-width / 2.0f, -height / 2.0f),
            new Vector2(width / 2.0f, height / 2.0f)
        );
    }
}