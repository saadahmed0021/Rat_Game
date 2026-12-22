using UnityEngine;

[RequireComponent(typeof(Animator)), DisallowMultipleComponent]
public sealed class Rat_Eye_Blink_Controller : MonoBehaviour
{
    public bool automatic = true;
    [Min(.1f)] public float minimumInterval = 2, maximumInterval = 6;
    [Range(.15f,.25f)] public float normalDuration = .2f;
    [Range(0,1)] public float doubleProbability = .1f, slowProbability = .05f;
    [HideInInspector] public float blinkL, blinkR;
    static readonly int Rate = Animator.StringToHash("BlinkRate");
    Animator animator;
    int layer;
    float remaining, wait;
    public bool Active => isActiveAndEnabled && remaining > 0;

    void Awake() { animator = GetComponent<Animator>(); }
    void OnEnable()
    {
        layer = animator.GetLayerIndex("Blinking");
        Schedule();
    }
    void Schedule()
    {
        remaining = blinkL = blinkR = 0;
        wait = Random.Range(minimumInterval, Mathf.Max(minimumInterval,maximumInterval));
    }
    void OnDisable() { Schedule(); }

    public bool Blink(string state = "Face_Blink")
    {
        if (Active || !isActiveAndEnabled || layer < 0 || !animator.isActiveAndEnabled ||
            animator.speed <= 0 || Time.timeScale <= 0) return false;
        int hash = Animator.StringToHash("Blinking." + state);
        if (!animator.HasState(layer,hash)) return false;
        float duration = state == "Face_Blink_Double" ? .48f : state == "Face_Blink_Slow" ? .35f : normalDuration;
        animator.SetFloat(Rate, duration == normalDuration ? .2f / duration : 1);
        animator.Play(hash,layer,0);
        remaining = duration + .025f;
        return true;
    }
    void Update()
    {
        if (!animator.isActiveAndEnabled || !animator.isInitialized || animator.speed <= 0) return;
        float dt = Time.deltaTime * animator.speed;
        if (dt <= 0) return;
        if (Active)
        {
            remaining -= dt;
            if (remaining <= 0) Schedule();
            return;
        }
        if (!automatic || (wait -= dt) > 0) return;
        float p = Random.value;
        Blink(p < doubleProbability ? "Face_Blink_Double" :
            p < doubleProbability + slowProbability ? "Face_Blink_Slow" : "Face_Blink");
    }
}
