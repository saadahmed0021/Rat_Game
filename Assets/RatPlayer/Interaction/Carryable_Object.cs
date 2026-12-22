using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class Carryable_Object : World_Target,IPoolable
{
    [SerializeField] Carry_Data data;
    public Carry_Data Data => data;
    public Food_Item_Data Food => data as Food_Item_Data;
    public override string Label => Food ? Food.itemName : base.Label;
    public Food_Instance Instance {get;private set;}
    public Food_Spawn_Point SpawnPoint {get;private set;}
    public Food_Spawn_Manager World {get;private set;}
    Rigidbody body;
    Collider shape;
    string cachedLabel,pickupPrompt;
    float readyAt;
    public override string Prompt
    {
        get
        {
            if(cachedLabel!=Label || pickupPrompt==null) { cachedLabel=Label;pickupPrompt="Pick Up "+cachedLabel; }
            return pickupPrompt;
        }
    }
    public override string Blocked(Player_Interaction p)
    {
        if(!Food || !Food.pickup || !Food.prefab || Instance==null || Instance.State!=Food_State.InWorld ||
            Time.time<readyAt || !p.Pack) return "";
        return base.Blocked(p);
    }
    protected override void OnUse(Player_Interaction p) => p.Pack.Collect(this);
    public void OnTakenFromPool()
    {
        if(!body) { body=GetComponent<Rigidbody>();shape=GetComponent<Collider>(); }
        enabled=true;
        ResetInteraction();
        if(Food.scaleUnitMesh) transform.localScale=Food.size;
        shape.enabled=true;
        shape.isTrigger=false;
        body.isKinematic=false;
        body.detectCollisions=true;
        body.useGravity=true;
        body.mass=Mathf.Max(.001f,Food.weight);
        body.constraints=RigidbodyConstraints.None;
        body.position=transform.position;
        body.rotation=transform.rotation;
        body.linearVelocity=body.angularVelocity=Vector3.zero;
        readyAt=0;
    }
    internal void Bind(Food_Spawn_Manager world,Food_Instance instance,Food_Spawn_Point point,bool dropped)
    {
        World=world;Instance=instance;SpawnPoint=point;
        if(point) point.Active=this;
        if(dropped) readyAt=Time.time+.42f;
        instance.State=Food_State.InWorld;
        instance.Position=transform.position;
        instance.PointId=point ? point.id : null;
    }
    void FixedUpdate()
    {
        if(Instance!=null && Instance.State==Food_State.InWorld && !body.IsSleeping()) Instance.Position=body.position;
    }
    public void OnReturnedToPool()
    {
        ResetInteraction();
        if(SpawnPoint && SpawnPoint.Active==this) SpawnPoint.Active=null;
        if(Instance!=null) { Instance.PointId=null;Instance.Position=null; }
        Instance=null;SpawnPoint=null;World=null;
        if(!body.isKinematic) body.linearVelocity=body.angularVelocity=Vector3.zero;
        shape.enabled=false;
        enabled=false;
    }
}

