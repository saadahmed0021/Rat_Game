using UnityEngine;
using UnityEngine.Events;

public interface IInteractable
{
    string Prompt { get; }
    string Blocked(Player_Interaction player);
    void Use(Player_Interaction player);
}

public class World_Target : MonoBehaviour, IInteractable
{
    [SerializeField] protected string label;
    [SerializeField] protected string prompt;
    [SerializeField] bool available = true;
    [SerializeField] string reason = "Unavailable";
    [SerializeField] int priority;
    [SerializeField, Min(0)] float reach;
    [SerializeField] Transform focus;
    [SerializeField] Renderer surface;
    [SerializeField] Color tint = new Color(1,.83f,.35f);
    [SerializeField, Range(0,1)] float strength = .45f;
    [SerializeField, Min(0)] float cooldown;
    [SerializeField] UnityEvent activated = new UnityEvent();
    float ready;
    MaterialPropertyBlock original, lit;
    public virtual string Label => string.IsNullOrEmpty(label) ? name : label;
    public virtual string Prompt => string.IsNullOrEmpty(prompt) ? "Use " + Label : prompt;
    public int Priority => priority;
    public float Reach(float fallback) => reach > 0 ? reach : fallback;
    public Vector3 Point(Collider c) => focus ? focus.position : c.bounds.center;
    public void SetAvailable(bool value) => available = value;
    public virtual string Blocked(Player_Interaction p)
    {
        if (!available) return string.IsNullOrEmpty(reason) ? "Unavailable" : reason;
        return Time.time < ready ? "Please wait" : null;
    }
    public void Use(Player_Interaction p)
    {
        if (!isActiveAndEnabled || !p || !p.CanAct || Blocked(p)!=null) return;
        ready = Time.time + cooldown;
        OnUse(p);
        activated.Invoke();
    }
    protected virtual void OnUse(Player_Interaction p) {}
    protected virtual void Awake()
    {
        if (!surface) surface = GetComponentInChildren<Renderer>();
    }
    protected void ResetInteraction()
    {
        Highlight(false);
        ready=0;
        available=true;
    }
    public void Highlight(bool on)
    {
        if (!surface || !surface.sharedMaterial) return;
        if (!on)
        {
            if (original != null) surface.SetPropertyBlock(original.isEmpty ? null : original);
            return;
        }
        var mat = surface.sharedMaterial;
        string key = mat.HasProperty("_BaseColor") ? "_BaseColor" : "_Color";
        if (!mat.HasProperty(key)) return;
        original ??= new MaterialPropertyBlock();
        lit ??= new MaterialPropertyBlock();
        surface.GetPropertyBlock(original);
        surface.GetPropertyBlock(lit);
        lit.SetColor(key,Color.Lerp(original.HasColor(key) ? original.GetColor(key) : mat.GetColor(key),tint,strength));
        surface.SetPropertyBlock(lit);
    }
}
