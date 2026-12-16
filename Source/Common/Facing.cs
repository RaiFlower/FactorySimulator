using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace Source.Common;

public struct Facing
{
    public int Id
    {
        get;
        set
        {
            field = WrapId(value);
        }
    }

    public static int WrapId(int id) => (id % 4 + 4) % 4;

    public Vector2 Vector => Id switch
    {
        0 => Vector2.UnitX,
        1 => Vector2.UnitY,
        2 => -Vector2.UnitX,
        3 => -Vector2.UnitY,
        _ => throw new Exception()
    };

    public Facing(int id)
    {
        Id = id;
    }

    public void Rotate(int n)
    {
        Id += n;
    }

    public Facing Rotated(int n)
    {
        return new Facing(Id + n);
    }

    public void Flip()
    {
        Id += 2;
    }

    public Facing Flipped()
    {
        return new Facing(Id + 2);
    }
}