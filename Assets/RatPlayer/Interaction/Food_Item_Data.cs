using UnityEngine;

public enum Food_Category { Dairy, Vegetable, Fruit, Meat, Fish, Bakery, Grain, Other }
public enum Food_Shape { Compact, Long, Flat, Round, Irregular }

[System.Serializable]
public struct Food_Quantity
{
    public Food_Item_Data item;
    [Min(1)] public int quantity;
}

[CreateAssetMenu(menuName="Rat/Food Item")]
public sealed class Food_Item_Data : Carry_Data
{
    [SerializeField,HideInInspector] string id;
    public string Id => id;
    public string itemName;
    [TextArea] public string description;
    public Food_Category category;
    public Food_Shape shape;
    [Tooltip("Use size as root scale for meshes authored in a unit cube.")]
    public bool scaleUnitMesh;
    public Sprite icon;
    public GameObject prefab;
    [Min(0)] public int baseValue;
    [Header("Reserved metadata only")]
    public bool hasDurability, hasFreshness;
    [Min(0)] public float durability, freshHours;

#if UNITY_EDITOR
    public void RefreshProfile()
    {
        string path=UnityEditor.AssetDatabase.GetAssetPath(this);
        if(string.IsNullOrEmpty(path)) return;
        var guid=UnityEditor.AssetDatabase.AssetPathToGUID(path);
        if(id==guid) return;
        id=guid;
        UnityEditor.EditorUtility.SetDirty(this);
    }
    void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall+=RefreshIfAlive;
    }
    void RefreshIfAlive()
    {
        if(this && !Application.isPlaying) RefreshProfile();
    }
#endif
}


