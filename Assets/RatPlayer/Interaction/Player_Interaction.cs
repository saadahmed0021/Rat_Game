using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[DefaultExecutionOrder(100)]
public sealed class Player_Interaction : MonoBehaviour
{
    [SerializeField] Camera view;
    [SerializeField] Interaction_UI ui;
    [SerializeField] LayerMask targets = ~0, obstacles = Physics.DefaultRaycastLayers;
    [SerializeField] float radius = .36f, distance = .265f, retention = .15f;
    readonly Collider[] nearby = new Collider[96];
    readonly Dictionary<Collider,World_Target> cache = new();
    Rat_Input input;
    Rat_Controller rat;
    InputAction use, drop, toggle, previous, next;
    public Backpack_Controller Pack {get; private set;}
    public World_Target Selected {get; private set;}
    public bool Modal {get;set;}
    public void Forget(World_Target item) { if(Selected==item) Select(null); }
    public bool CanAct => !Modal && isActiveAndEnabled && rat && rat.isActiveAndEnabled && input.isActiveAndEnabled &&
        Time.timeScale>0 && view && view.isActiveAndEnabled;
    void Awake()
    {
        rat = GetComponent<Rat_Controller>();
        input = GetComponent<Rat_Input>();
        Pack = GetComponent<Backpack_Controller>();
    }
    public void ClearNotice() => ui.ClearNotice();
    public void Notify(string message) => ui.Notify(message);
    void Select(World_Target next)
    {
        if (ReferenceEquals(Selected,next)) return;
        if (Selected) Selected.Highlight(false);
        Selected = next;
        if (next) next.Highlight(true);
    }
    void OnDisable()
    {
        Select(null);
        if (ui) ui.Hide();
    }
    bool Visible(Vector3 from,Vector3 point,World_Target t)
    {
        return !Physics.Linecast(from,point,out var hit,obstacles,QueryTriggerInteraction.Ignore)
            || hit.transform.IsChildOf(t.transform) || hit.collider.transform.IsChildOf(t.transform);
    }
    World_Target Find(out string reason)
    {
        reason = null;
        var origin = transform.position + Vector3.up * rat.data.targetHeight;
        int count = Physics.OverlapSphereNonAlloc(origin,radius,nearby,targets,QueryTriggerInteraction.Collide);
        float best = float.NegativeInfinity;
        World_Target result = null;
        if (cache.Count>256) cache.Clear();
        for(int i=0;i<count;i++)
        {
            Collider c = nearby[i];
            if (!c || !c.enabled || c.transform.IsChildOf(transform)) continue;
            if (!cache.TryGetValue(c,out var t) || (!ReferenceEquals(t,null) && (!t || !c.transform.IsChildOf(t.transform))))
                cache[c] = t = c.GetComponentInParent<World_Target>();
            if (!t || !t.isActiveAndEnabled) continue;
            var point = t.Point(c);
            var delta = point-origin;
            float d = delta.magnitude, limit = t.Reach(distance);
            if (d>limit || Vector3.Dot(transform.forward,delta)<-.005f) continue;
            var v = view.WorldToViewportPoint(point);
            if (v.z<=0 || v.x<0 || v.x>1 || v.y<0 || v.y>1 ||
                !Visible(origin,point,t) || !Visible(view.transform.position,point,t)) continue;
            string why = t.Blocked(this);
            float score = t.Priority - d/limit - 2*Vector2.Distance(new Vector2(v.x,v.y),Vector2.one*.5f)
                + (Selected==t ? retention : 0);
            if(why=="") continue;
            if(result && ((reason==null && why!=null) || ((reason==null)==(why==null) && score<=best))) continue;
            result=t;
            best=score;
            reason=why;
        }
        return result;
    }

    public bool StillFocused(World_Target target) => target && Find(out var why)==target && why==null;
    void LateUpdate()
    {
        if(Modal) { Select(null); ui.Hide();return; }
        if (!CanAct) { Select(null); ui.ClearNotice(); ui.Show(null,null,null,null); return; }
        use ??= input.Action("Interact");
        drop ??= input.Action("DropObject");
        toggle ??= input.Action("Backpack");
        previous ??= input.Action("PreviousSlot");
        next ??= input.Action("NextSlot");
        bool equipped=Pack && Pack.isActiveAndEnabled;
        if(equipped && toggle.WasPressedThisFrame()) Pack.Toggle();
        if(equipped && Pack.Open)
        {
            if(previous.WasPressedThisFrame()) Pack.Cycle(-1);
            else if(next.WasPressedThisFrame()) Pack.Cycle(1);
        }
        string reason=null;
        var candidate=equipped && Pack.Busy ? null : Find(out reason);
        Select(reason==null ? candidate : null);
        if(equipped && drop.WasPressedThisFrame()) Pack.Drop();
        else if(use.WasPressedThisFrame() && Selected) { ui.ClearNotice(); Selected.Use(this); }
        if(!Selected || !Selected.isActiveAndEnabled || Selected.Blocked(this)!=null) Select(null);
        var item=equipped ? Pack.Item : null;
        ui.Show(Selected ? use : null,Selected ? Selected.Prompt : reason,
            item && item.drop ? drop : null,item ? item.itemName : null);
    }
}
