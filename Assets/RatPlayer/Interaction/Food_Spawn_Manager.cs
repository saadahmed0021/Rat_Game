using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(-10)]
public sealed class Food_Spawn_Manager : MonoBehaviour
{
    public Object_Pool_Manager pool;
    public Food_Pool_Data config;
    public Player_Interaction player;
    public Carryable_Object[] testStock;
    public House_Room[] rooms;
    public Food_Spawn_Point[] points;
    [Min(1)] public int maxFoods=15;
    readonly Dictionary<string,Carryable_Object> active=new();
    readonly List<Carryable_Object> recycle=new();
    readonly List<Food_Spawn_Point> eligible=new();
    public IEnumerable<Carryable_Object> Active => active.Values;
    public int Occupied { get { int count=0;foreach(var p in points) if(p.Active)count++;return count; } }
    void Awake()
    {
        foreach(var r in config.recipes) if(r.item && r.Prefab) pool.RegisterPool(r.Prefab,r.settings);
        foreach(var stock in testStock) if(stock && stock.Food) pool.Adopt(stock.Food.prefab,stock.gameObject);
        foreach(var r in config.recipes) if(r.item && r.Prefab) pool.Prewarm(r.Prefab,r.settings.prewarm);
    }
    void Start() => InvokeRepeating(nameof(Visit),.5f,.4f);
    void Visit() { foreach(var room in rooms)room.Visit(player.transform.position); }
    public bool Place(Food_Instance instance,Vector3 position,Food_Spawn_Point point,out Carryable_Object obj)
    {
        obj=null;
        if(instance==null || !instance.Data || instance.State!=Food_State.InBackpack || active.ContainsKey(instance.Id) ||
            point && !point.Fits(instance.Data)) return false;
        var physical=pool.Get(instance.Data.prefab,position,point ? point.transform.rotation : Quaternion.identity);
        if(!physical) return false;
        if(!physical.TryGetComponent(out obj) || obj.Food!=instance.Data) { pool.Release(physical);obj=null;return false; }
        obj.Bind(this,instance,point,!point);
        active.Add(instance.Id,obj);
        physical.SetActive(true);
        return true;
    }
    public bool Release(Carryable_Object obj,Food_Instance instance,Food_State destination)
    {
        if(!obj || instance==null || obj.Instance!=instance || !active.Remove(instance.Id))return false;
        player.Forget(obj);
        instance.State=destination;
        return pool.Release(obj.gameObject);
    }
    bool HasWorld(Food_Item_Data item)
    {
        foreach(var obj in Active) if(obj.Food==item && obj.isActiveAndEnabled && obj.transform.position.y>-.1f &&
            (!obj.SpawnPoint || obj.SpawnPoint.Eligible(item))) return true;
        return false;
    }
    public bool CanOffer(Food_Item_Data item)
    {
        if(!item || !item.pickup || !item.prefab || !item.prefab.TryGetComponent(out Carryable_Object c) || c.Food!=item)return false;
        if(player.Pack.Inventory.Has(item.Id) || HasWorld(item)) return true;
        if(!pool.CanGet(item.prefab)) return false;
        foreach(var p in points) if(p.Fits(item)) return true;
        return false;
    }
    bool Spawn(Food_Item_Data data,Food_Spawn_Point point,string generation)
    {
        return pool.CanGet(data.prefab) && Place(new Food_Instance(data,generation),point.Spot(data),point,out _);
    }
    public bool Prepare(Food_Item_Data item,string generation)
    {
        if(player.Pack.Busy || !CanOffer(item)) return false;
        bool supplied=player.Pack.Inventory.Has(item.Id) || HasWorld(item);
        eligible.Clear();
        foreach(var p in points) if(p.Fits(item))eligible.Add(p);
        if(!supplied)
        {
            if(eligible.Count==0)return false;
            int start=Random.Range(0,eligible.Count);
            int placed=0;
            for(int i=0;i<eligible.Count && placed<3;i++)
            {
                var p=eligible[(start+i)%eligible.Count];
                if(Random.value<p.probability*.25f && Spawn(item,p,generation))placed++;
            }
            if(placed==0 && !Spawn(item,eligible[start],generation))return false;
        }
        recycle.Clear();
        foreach(var obj in Active)
        {
            if(!obj.SpawnPoint || obj.Food==item || obj.Instance.Generation==generation || obj.Instance.Generation==null ||
                (obj.transform.position-player.transform.position).sqrMagnitude<4f)continue;
            recycle.Add(obj);
        }
        foreach(var obj in recycle)Release(obj,obj.Instance,Food_State.Recycled);
        recycle.Clear();
        int n=0,offset=Random.Range(0,points.Length);
        for(int pass=0;pass<2 && n<maxFoods;pass++)
        {
            for(int i=0;i<points.Length && n<maxFoods;i++)
            {
                var point=points[(i+offset)%points.Length];
                if(point.Active || pass==0 && Random.value>=point.probability)continue;
                var list=config.recipes;
                int first=Random.Range(0,list.Length);
                for(int j=0;j<list.Length;j++)
                {
                    var food=list[(first+j)%list.Length].item;
                    if(!food || food==item || !point.Fits(food) || !Spawn(food,point,generation))continue;
                    n++;break;
                }
                if(pass==1 && n>0)break;
            }
            if(n>0)break;
        }
        return true;
    }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    [ContextMenu("Print occupancy")]
    void Stats()=>Debug.Log($"Occupied {Occupied}/{points.Length}, world {active.Count}");
#endif
}

