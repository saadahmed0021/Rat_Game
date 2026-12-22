using UnityEngine;

public enum Door_State { Closed, Opening, Open, Closing, Locked }

public sealed class Door_Interactable : World_Target
{
    [SerializeField] Transform hinge;
    [SerializeField] BoxCollider leaf;
    [SerializeField] Vector3 axis=Vector3.up;
    [SerializeField] float angle=95;
    [SerializeField,Min(1)] float speed=105;
    [SerializeField] bool locked;
    [SerializeField] string open="Open Door", close="Close Door", denied="Door Locked";
    [SerializeField] LayerMask blockers=~0;
    readonly Collider[] hits=new Collider[24];
    Quaternion rest;
    float current;
    public Door_State State {get;private set;}
    public override string Prompt => State==Door_State.Open ? close : open;
    protected override void Awake()
    {
        base.Awake();
        if(!hinge) hinge=transform;
        if(!leaf) leaf=GetComponentInChildren<BoxCollider>();
        rest=hinge.localRotation;
        SetLocked(locked);
    }
    public void SetLocked(bool value)
    {
        if(current!=0 || State==Door_State.Opening) return;
        locked=value;
        State=value ? Door_State.Locked : Door_State.Closed;
    }
    public override string Blocked(Player_Interaction p)
    {
        if(locked) return denied;
        if(!leaf || !leaf.enabled || State==Door_State.Opening || State==Door_State.Closing) return "";
        return base.Blocked(p);
    }
    protected override void OnUse(Player_Interaction p) =>
        State=State==Door_State.Open ? Door_State.Closing : Door_State.Opening;
    void Update()
    {
        if(!leaf || (State!=Door_State.Opening && State!=Door_State.Closing)) return;
        float goal=State==Door_State.Opening ? angle : 0;
        float next=Mathf.MoveTowards(current,goal,Mathf.Min(3,speed*Time.deltaTime));
        hinge.localRotation=rest*Quaternion.AngleAxis(next,axis);
        var tr=leaf.transform;
        int n=Physics.OverlapBoxNonAlloc(tr.TransformPoint(leaf.center),Vector3.Scale(leaf.size,tr.lossyScale)*.49f,
            hits,tr.rotation,blockers,QueryTriggerInteraction.Ignore);
        for(int i=0;i<n;i++)
        {
            if(hits[i].transform.IsChildOf(hinge)) continue;
            hinge.localRotation=rest*Quaternion.AngleAxis(current,axis);
            State=current==0 ? Door_State.Closed : current==angle ? Door_State.Open : goal==0 ? Door_State.Opening : Door_State.Closing;
            return;
        }
        current=next;
        if(current==goal) State=goal==0 ? Door_State.Closed : Door_State.Open;
    }
}
