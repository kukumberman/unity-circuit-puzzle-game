using CircuitPuzzleProject.Core;
using UnityEngine;

[CreateAssetMenu(fileName = "", menuName = "SO/" + nameof(CircuitLevelScriptableObject))]
public sealed class CircuitLevelScriptableObject : ScriptableObject
{
    [SerializeField]
    private CircuitStaticLevel _level;

    public CircuitStaticLevel Level => _level;

    private string _id = null;

    public string Id => GetIdInternal();

    private string GetIdInternal()
    {
        if (string.IsNullOrEmpty(_id))
        {
            _id = string.Format("{0} {1}", name, GetInstanceID());
        }

        return _id;
    }

    public void EditorOnlySetLevel(CircuitStaticLevel level)
    {
#if UNITY_EDITOR
        _level = level;
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
}
