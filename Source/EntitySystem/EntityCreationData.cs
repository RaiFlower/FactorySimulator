using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Source.Common;

namespace Source.EntitySystem;

public struct EntityCreationData
{
    public Vector2 Position;
    public Facing Facing;
}