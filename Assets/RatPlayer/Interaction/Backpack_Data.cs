using UnityEngine;

[CreateAssetMenu(menuName="Rat/Backpack")]
public sealed class Backpack_Data : ScriptableObject
{
    [SerializeField] string id;
    [SerializeField] string backpackName="Courier Backpack";
    [SerializeField,Min(1)] int level=1, capacity=1;
    [SerializeField] Mesh model;
    [SerializeField] Sprite icon;
    [SerializeField,Min(0)] int upgradePrice;
    public string Id => id;
    public string DisplayName => backpackName;
    public int Level => level;
    public int Capacity => capacity;
    public Mesh Model => model;
    public Sprite Icon => icon;
    public int UpgradePrice => upgradePrice;
#if UNITY_EDITOR
    void OnValidate() => UnityEditor.EditorApplication.delayCall+=RefreshId;
    public void RefreshId()
    {
        if(!this || Application.isPlaying) return;
        string guid=UnityEditor.AssetDatabase.AssetPathToGUID(UnityEditor.AssetDatabase.GetAssetPath(this));
        if(string.IsNullOrEmpty(guid) || guid==id) return;
        id=guid;
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
