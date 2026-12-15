using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Source.EntitySystem;

namespace Source.SceneSystem.Scenes.Level;

public class Chunk
{
    public readonly List<Entity> Entities = new();
}