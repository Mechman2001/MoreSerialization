using UnityEngine;
using System.Collections.Generic;

public static class GUIDRegistry
{
    private static Dictionary<string, Transform> _registry = new();

    public static Dictionary<string, Transform> GetRegistry {  get { return _registry; } }

    public static void Register(string key, Transform value)
    {
        if (!_registry.ContainsKey(key))
            _registry.Add(key, value);
        else
            _registry[key] = value;
    }

    public static Transform GetTransformFromKey(string key)
    {
        if(_registry.ContainsKey(key))
            return _registry[key]; 

        return null;
    }
}
