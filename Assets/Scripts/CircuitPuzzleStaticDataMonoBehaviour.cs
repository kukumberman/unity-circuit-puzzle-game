using System.Collections.Generic;
using System.Linq;
using CircuitPuzzleProject.Core;
using UnityEngine;

public sealed class CircuitPuzzleStaticDataMonoBehaviour : MonoBehaviour
{
    [SerializeField]
    private CircuitItemScriptableObject[] _allItems;

    [SerializeField]
    private CircuitLevelScriptableObject[] _allLevels;

    public IReadOnlyList<CircuitLevelScriptableObject> Levels => _allLevels;

    public IReadOnlyList<CircuitItemScriptableObject> Items => _allItems;

    private Dictionary<string, Sprite> _mapIdToSprite = new();
    private Dictionary<string, CircuitItemScriptableObject> _mapIdToItem = new();

    private void Awake()
    {
        _mapIdToSprite = _allItems.ToDictionary(x => (x as ICircuitStaticItem).Id, x => x.Sprite);
        _mapIdToItem = _allItems.ToDictionary(x => (x as ICircuitStaticItem).Id, x => x);
    }

    public CircuitLevelScriptableObject GetLevelById(string id)
    {
        return _allLevels.FirstOrDefault(x => x.Id == id);
    }

    public Sprite GetItemSprite(string id)
    {
        if (_mapIdToSprite.TryGetValue(id, out var sprite))
        {
            return sprite;
        }

        return null;
    }

    public CircuitItemScriptableObject GetItem(string id)
    {
        if (_mapIdToItem.TryGetValue(id, out var item))
        {
            return item;
        }

        return null;
    }
}
