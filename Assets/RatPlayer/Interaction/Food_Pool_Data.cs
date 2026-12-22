using UnityEngine;

[CreateAssetMenu(menuName="Rat/Food pools")]
public sealed class Food_Pool_Data : ScriptableObject
{
    [System.Serializable] public class Recipe
    {
        public Food_Item_Data item;
        public Pool_Settings settings=new();
        public string Id => item.Id;
        public GameObject Prefab => item.prefab;
    }
    public Recipe[] recipes;
}

public enum Food_State { InWorld, InBackpack, Delivered, Recycled }

public sealed class Food_Instance
{
    public readonly string Id=System.Guid.NewGuid().ToString("N");
    public readonly Food_Item_Data Data;
    public readonly string Generation;
    public string FoodId => Data.Id;
    public Food_State State {get;internal set;}
    public string PointId {get;internal set;}
    public Vector3? Position {get;internal set;}
    public Food_Instance(Food_Item_Data data,string generation=null)
    {
        Data=data;
        Generation=generation;
        State=Food_State.InBackpack;
    }
}
