using UnityEngine;

[DefaultExecutionOrder(80), RequireComponent(typeof(Animator), typeof(Rat_Eye_Blink_Controller)), DisallowMultipleComponent]
public sealed class Rat_Facial_Expression_Controller : MonoBehaviour
{
    [SerializeField, Min(.02f)] float transitionSeconds = .23f;
    public SkinnedMeshRenderer face, left, right, teeth;
    public Transform[] joints;
    [HideInInspector] public float gazeX, gazeZ, earL, earR, nose, jaw, smile, liftL, liftR, knit, wide, squint;
    static readonly int Ground = Animator.StringToHash("IsGrounded"), Moving = Animator.StringToHash("IsMoving");
    static readonly int Idle = State("Face_Idle_Natural"), Walk = State("Face_Walk_Natural"),
        Run = State("Face_Run_Focused"), Jump = State("Face_Jump");
    static int State(string name) => Animator.StringToHash("Facial Expression." + name);
    readonly Quaternion[] original = new Quaternion[6], applied = new Quaternion[6];
    Animator animator;
    Rat_Animation locomotion;
    Rat_Eye_Blink_Controller blink;
    int layer, current, requested;
    bool hasPose;
    float airTime;
    void Awake()
    {
        animator = GetComponent<Animator>(); interaction=GetComponentInParent<Player_Interaction>(); if(face) chest=System.Array.Find(face.bones,b=>b && b.name=="Chest");
        locomotion = GetComponentInParent<Rat_Animation>();
        blink = GetComponent<Rat_Eye_Blink_Controller>();
        layer = animator.GetLayerIndex("Facial Expression");
    }
    public void OverrideExpression(string state)
    {
        int id = string.IsNullOrEmpty(state) ? 0 : State(state);
        requested = id != 0 && animator.HasState(layer,id) ? id : 0;
    }
    void Restore()
    {
        if (!hasPose) return;
        for (int i=0;i<6;i++)
            if (joints[i] && joints[i].localRotation == applied[i]) joints[i].localRotation = original[i];
        hasPose = false;
    }
    void Update()
    {
        if (!animator.isActiveAndEnabled || !animator.isInitialized || animator.speed <= 0 || Time.deltaTime <= 0) return;
        Restore();
        airTime = animator.GetBool(Ground) ? 0 : airTime + Time.deltaTime;
        int target = requested != 0 ? requested : airTime > .055f ? Jump :
            !animator.GetBool(Moving) ? Idle : locomotion && locomotion.Posture() > .5f ? Run : Walk;
        if (target == current || layer < 0) return;
        animator.CrossFadeInFixedTime(target,target == Jump ? .09f : transitionSeconds,layer,0);
        current = target;
    }
    void Offset(int i, Quaternion delta)
    {
        original[i] = joints[i].localRotation;
        applied[i] = original[i] * delta;
        joints[i].localRotation = applied[i];
    }
    static void Lid(SkinnedMeshRenderer lid,float t,float raise,float focus,float open,float narrow)
    {
        t = Mathf.Clamp01(t);
        float rest = 100*(1-t);
        lid.SetBlendShapeWeight(0,100*t);
        lid.SetBlendShapeWeight(1,rest*open);
        lid.SetBlendShapeWeight(2,rest*narrow);
        lid.SetBlendShapeWeight(3,400*t*(1-t));
        lid.SetBlendShapeWeight(4,rest*focus);
        lid.SetBlendShapeWeight(6,rest*raise);
    }
    void LateUpdate()
    {
        if (!animator.isActiveAndEnabled || animator.speed <= 0 || Time.deltaTime <= 0 || !face) return;
        Restore();
        float l = blink.Active ? Mathf.Clamp01(blink.blinkL) : 0, r = blink.Active ? Mathf.Clamp01(blink.blinkR) : 0;
        AnimateDetails(l,r);
    }
    public enum Mood { Automatic, Relaxed, Happy, Excitement, Curiosity, Surprise, Fear, Determination, Sadness, Suspicion, Concentration }
    public Mood mood;
    static readonly float[][] poses = {
        null,
        new float[]{0.09f,0.05f,0.05f,0f,0f,0.08f,0f,0f,0f},
        new float[]{0.82f,0.22f,0.22f,0f,0f,0.26f,0f,0f,0.08f},
        new float[]{0.9f,0.52f,0.52f,0f,0.42f,0f,0f,0f,0.17f},
        new float[]{0.24f,0.72f,0.08f,0f,0.08f,0.06f,0f,0f,0.025f},
        new float[]{0f,0.66f,0.66f,0f,0.78f,0f,0.03f,0.06f,0.19f},
        new float[]{0f,0.17f,0.17f,0f,0.57f,0f,0.45f,0.72f,0.12f},
        new float[]{0.05f,0f,0f,0.68f,0f,0.36f,0.09f,0f,0f},
        new float[]{0f,0f,0f,0f,0f,0.21f,0.72f,0.82f,0.025f},
        new float[]{0.07f,0.38f,0f,0.33f,0f,0.5f,0.08f,0f,0f},
        new float[]{0f,0f,0f,0.38f,0f,0.3f,0.14f,0f,0f},
    };
    readonly float[] pose = new float[9];
    Player_Interaction interaction;
    World_Target lastSeen;
    float delight, sniffTime, nextSniff, earTime, nextEar;
    Transform chest;
    Vector3 restScale, lastScale;
    bool breathing;
    void ReleaseBreath(){
        if(breathing && chest && chest.localScale==lastScale) chest.localScale=restScale;
        breathing=false;
    }
    void AnimateDetails(float l,float r){
        var seen=interaction?interaction.Selected:null;
        if(seen!=lastSeen && seen is Carryable_Object food && food.Food) delight=1.35f;
        lastSeen=seen;
        delight-=Time.deltaTime;
        var target=poses[(int)(mood==Mood.Automatic && delight>0 ? Mood.Excitement : mood)];
        float t=Time.time;
        if(t>nextSniff){sniffTime=t;nextSniff=t+Random.Range(2.1f,5.8f);}
        if(t>nextEar){earTime=t;nextEar=t+Random.Range(3f,7f);}
        float sn=Mathf.Sin((t-sniffTime)*33)*Mathf.Exp(-5*(t-sniffTime));
        float flick=Mathf.Sin((t-earTime)*35)*Mathf.Exp(-9*(t-earTime));
        float ease=1-Mathf.Exp(-3*Time.deltaTime/Mathf.Max(.06f,transitionSeconds));
        for(int i=0;i<9;i++){
            float auto=i switch {0=>this.smile,1=>this.liftL,2=>this.liftR,3=>this.knit,4=>this.wide,5=>this.squint,8=>this.jaw,_=>0};
            pose[i]=Mathf.Lerp(pose[i],target==null?auto:target[i],ease);
        }
        float smile=pose[0],liftL=pose[1],liftR=pose[2],knit=pose[3],wide=pose[4],squint=pose[5],jaw=pose[8];
        face.SetBlendShapeWeight(7,100*pose[6]);
        face.SetBlendShapeWeight(2,100*pose[7]);
        face.SetBlendShapeWeight(5,100*pose[7]);
        left.SetBlendShapeWeight(5,100*pose[7]*(1-l));
        right.SetBlendShapeWeight(5,100*pose[7]*(1-r));
        if(chest){
            ReleaseBreath();
            restScale=chest.localScale;
            float breath=.004f*Mathf.Sin(t*2.9f);
            chest.localScale=lastScale=Vector3.Scale(restScale,new Vector3(1+breath,1,1+breath));
            breathing=true;
        }
        Lid(left,l,liftL,knit,wide,squint);
        Lid(right,r,liftR,knit,wide,squint);
        face.SetBlendShapeWeight(0,100*liftL*(1-.22f*l));
        face.SetBlendShapeWeight(3,100*liftR*(1-.22f*r));
        face.SetBlendShapeWeight(1,100*knit);
        face.SetBlendShapeWeight(4,100*knit);
        face.SetBlendShapeWeight(6,100*smile);
        teeth.SetBlendShapeWeight(0,Mathf.Clamp01(jaw*4.8f)*100);
        Quaternion gaze = Quaternion.FromToRotation(Vector3.up,new Vector3(gazeX,.476f,gazeZ));
        Offset(0,gaze); Offset(1,gaze);
        Offset(2,Quaternion.AngleAxis((earL+.12f*flick)*Mathf.Rad2Deg,Vector3.right));
        Offset(3,Quaternion.AngleAxis(earR*Mathf.Rad2Deg,Vector3.right));
        Offset(4,Quaternion.AngleAxis((nose+.055f*sn)*Mathf.Rad2Deg,Vector3.right));
        Offset(5,Quaternion.AngleAxis(jaw*Mathf.Rad2Deg,Vector3.right));
        hasPose = true;
    }
    void OnDisable()
    {
        ReleaseBreath(); Restore(); current = 0;
        if (!left || !right || !face) return;
        left.SetBlendShapeWeight(5,0);right.SetBlendShapeWeight(5,0); Lid(left,0,0,0,0,0); Lid(right,0,0,0,0,0);
        for (int i=0;i<8;i++) face.SetBlendShapeWeight(i,0);
        teeth.SetBlendShapeWeight(0,0);
    }
}

