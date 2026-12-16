using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Source.Common;

public class GameObjectSet<T> where T : GameObject
{
    private readonly Dictionary<string, T> Entries = new();

    public void AddObject(T entry)
    {
        Entries.Add(entry.Name, entry);
    }

    public T GetObject(string name) => Entries[name];

    public void RemoveObject(string name)
    {
        Entries.Remove(name);
    }
}