using UnityEngine;
using System.Collections.Generic;

public interface IPoolable
{
    void OnTakenFromPool();
    void OnReturnedToPool();
}

[System.Serializable]
public class Pool_Settings
{
    [Min(1)] public int initial=2;
    [Min(0)] public int prewarm=1, maxActive=0;
    [Min(1)] public int retain=6;
    public bool expand=true;
}

public sealed class Object_Pool_Manager : MonoBehaviour
{
    sealed class Entry
    {
        public GameObject obj;
        public IPoolable[] hooks;
        public Pool pool;
    }
    sealed class Pool
    {
        public GameObject prefab;
        public Transform home;
        public Pool_Settings settings;
        public Stack<Entry> free;
        public int active,created,peak,expansions;
    }
    readonly Dictionary<GameObject,Pool> pools=new();
    readonly Dictionary<GameObject,Entry> live=new();
    readonly HashSet<GameObject> owned=new();
    public int Invalid {get;private set;}
    public int Duplicates {get;private set;}
    public int Registered => pools.Count;
    public int TotalCreated {get;private set;}
    public int Active => live.Count;
    public int Peak {get;private set;}
    public bool RegisterPool(GameObject prefab,Pool_Settings settings)
    {
        if(!prefab || settings==null || pools.ContainsKey(prefab)) return false;
        var home=new GameObject(prefab.name+" Pool").transform;
        home.SetParent(transform,false);
        home.gameObject.SetActive(false);
        pools.Add(prefab,new Pool{prefab=prefab,settings=settings,home=home,free=new Stack<Entry>(settings.initial)});
        return true;
    }
    Entry Wrap(Pool p,GameObject obj)
    {
        owned.Add(obj);
        obj.SetActive(false);
        obj.transform.SetParent(p.home,false);
        return new Entry{obj=obj,pool=p,hooks=obj.GetComponentsInChildren<IPoolable>(true)};
    }
    public void Adopt(GameObject prefab,GameObject seed)
    {
        if(!seed || !pools.TryGetValue(prefab,out var p) || owned.Contains(seed)) return;
        p.free.Push(Wrap(p,seed));
    }
    Entry Create(Pool p)
    {
        TotalCreated++;p.created++;
        return Wrap(p,Instantiate(p.prefab,p.home));
    }
    public void Prewarm(GameObject prefab,int count)
    {
        if(!pools.TryGetValue(prefab,out var p)) { Invalid++;return; }
        while(p.free.Count<Mathf.Min(count,p.settings.retain)) p.free.Push(Create(p));
    }
    public bool CanGet(GameObject prefab) => prefab && pools.TryGetValue(prefab,out var p) &&
        (p.settings.maxActive==0 || p.active<p.settings.maxActive) && (p.free.Count>0 || p.settings.expand);
    public GameObject Get(GameObject prefab,Vector3 position,Quaternion rotation)
    {
        if(!CanGet(prefab)) { Invalid++;return null; }
        var p=pools[prefab];
        if(p.free.Count==0) { p.expansions++;p.free.Push(Create(p)); }
        var entry=p.free.Pop();
        var obj=entry.obj;
        obj.transform.SetParent(transform,false);
        obj.transform.SetPositionAndRotation(position,rotation);
        obj.transform.localScale=prefab.transform.localScale;
        live.Add(obj,entry);
        p.active++;
        p.peak=Mathf.Max(p.peak,p.active);
        Peak=Mathf.Max(Peak,live.Count);
        foreach(var hook in entry.hooks) hook.OnTakenFromPool();
        return obj; // Caller binds gameplay identity before activation.
    }
    public bool Release(GameObject obj)
    {
        if(!obj || !live.Remove(obj,out var entry))
        {
            Duplicates++;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            Debug.LogWarning("Ignored duplicate or foreign pool release",this);
#endif
            return false;
        }
        var p=entry.pool;
        p.active--;
        foreach(var hook in entry.hooks) hook.OnReturnedToPool();
        owned.Add(obj);
        obj.SetActive(false);
        obj.transform.SetParent(p.home,false);
        if(p.free.Count<p.settings.retain) p.free.Push(entry);
        else { owned.Remove(obj); Destroy(obj); }
        return true;
    }
    public (int active,int inactive,int created,int expanded,int peak) GetPoolStatistics(GameObject prefab)
    {
        var p=pools[prefab];
        return (p.active,p.free.Count,p.created,p.expansions,p.peak);
    }
    public void ClearInactive()
    {
        foreach(var p in pools.Values) while(p.free.Count>0) { var obj=p.free.Pop().obj;owned.Remove(obj);Destroy(obj); }
    }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    [ContextMenu("Print pool statistics")]
    void Print()
    {
        Debug.Log($"Pools {Registered}  Created {TotalCreated}  Active {Active}  Peak {Peak}  Invalid {Invalid}  Duplicates {Duplicates}");
        foreach(var pair in pools) Debug.Log(pair.Key.name+" active, inactive, created, expansions, peak "+GetPoolStatistics(pair.Key));
    }
#endif
}

