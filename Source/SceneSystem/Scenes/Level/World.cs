using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Source.Common;
using Source.EntitySystem;

namespace Source.SceneSystem.Scenes.Level;

public class World
{
    private readonly GameContext _gameContext;

    public static int ChunkSize = 16;

    public World(GameContext gameContext)
    {
        _gameContext = gameContext;
    }

    public readonly Dictionary<Vector2, Chunk> Chunks = new();

    public static Vector2 ToTilePosition(Vector2 position) => Vector2.Floor(position);
    public static Vector2 ToChunkPosition(Vector2 position) => Vector2.Floor(position / ChunkSize);

    public void AddEntity(Entity entity)
    {
        Vector2 chunkPosition = ToChunkPosition(entity.Position);

        if (FindEntity(entity.CollisionBox, QueryType.Collision).Count != 0)
        {
            return;
        }

        if (!Chunks.ContainsKey(chunkPosition)) Chunks.Add(chunkPosition, new Chunk());

        Chunk chunk = Chunks[chunkPosition];

        chunk.Entities.Add(entity);

        entity.World = this;
        entity.Chunk = chunk;
    }

    public void RemoveEntity(Entity entity)
    {
        entity.Chunk.Entities.Remove(entity);
    }

    public enum QueryType
    {
        Collision,
        Selection
    }

    public List<Entity> FindEntity(Vector2 queryPoint, QueryType queryType)
    {
        Vector2 chunkMin = ToChunkPosition(queryPoint) - Vector2.One;
        Vector2 chunkMax = ToChunkPosition(queryPoint) + Vector2.One;

        List<Entity> result = new();

        for (float x = chunkMin.X; x <= chunkMax.X; x++)
        {
            for (float y = chunkMin.Y; y <= chunkMax.Y; y++)
            {
                if (Chunks.TryGetValue(new Vector2(x, y), out Chunk chunk))
                {
                    chunk.Entities.ForEach(e =>
                    {
                        RectangleF entityRectangle = queryType switch
                        {
                            QueryType.Collision => e.CollisionBox,
                            QueryType.Selection => e.SelectionBox,
                            _ => throw new InvalidEnumArgumentException()
                        };

                        if (entityRectangle.Intersects(queryPoint))
                        {
                            result.Add(e);
                        }
                    });
                }
            }
        }

        return result;
    }

    public List<Entity> FindEntity(RectangleF queryRectangle, QueryType queryType)
    {
        Vector2 chunkMin = ToChunkPosition(queryRectangle.Min) - Vector2.One;
        Vector2 chunkMax = ToChunkPosition(queryRectangle.Max) + Vector2.One;

        List<Entity> result = new();

        for (float x = chunkMin.X; x <= chunkMax.X; x++)
        {
            for (float y = chunkMin.Y; y <= chunkMax.Y; y++)
            {
                if (Chunks.TryGetValue(new Vector2(x, y), out Chunk chunk))
                {
                    chunk.Entities.ForEach(e =>
                    {
                        RectangleF entityRectangle = queryType switch
                        {
                            QueryType.Collision => e.CollisionBox,
                            QueryType.Selection => e.SelectionBox,
                            _ => throw new InvalidEnumArgumentException()
                        };

                        if (entityRectangle.Intersects(queryRectangle))
                        {
                            result.Add(e);
                        }
                    });
                }
            }
        }

        return result;
    }
}