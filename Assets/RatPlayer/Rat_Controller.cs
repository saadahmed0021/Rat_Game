using UnityEngine;
[RequireComponent(typeof(CharacterController),typeof(Rat_Input),typeof(Rat_Movement))]
[RequireComponent(typeof(Rat_Collider),typeof(Rat_Animation))]
public class Rat_Controller:MonoBehaviour {
 public Rat_Data data;
 public Rat_Camera orbit;
 Rat_Input input; Rat_Animation pose; Rat_Movement motor; Rat_Collider shape;CharacterController cc;
 void Awake(){
  input=GetComponent<Rat_Input>();pose=GetComponent<Rat_Animation>();motor=GetComponent<Rat_Movement>();
  shape=GetComponent<Rat_Collider>();cc=GetComponent<CharacterController>();shape.Init(cc,data);
  pose.animator.applyRootMotion=false;
 }
 void Update(){
  float dt=Time.deltaTime;if(dt<=0)return;
  orbit.Orbit(input.Orbit(data,dt));
  var axes=input.Move;
  bool sprint=input.Sprint&&axes.sqrMagnitude>.0016f;
  float posture=pose.Posture();
  bool clear=shape.CanStand();
  shape.Fit(posture);
  var wish=Quaternion.Euler(0,orbit.Yaw,0)*new Vector3(axes.x,0,axes.y);
  float limit=Mathf.Lerp(data.walk,data.run,posture);
  motor.Step(cc,data,wish,limit,dt);
  pose.Sync(motor,data,sprint,clear,dt);
 }
 [Tooltip("Height of the animation ground plane above the surface in metres.")]
 public float soleOffset = -.001f;
 void LateUpdate(){
  // Align the visual root, leaving animated foot lift and the physics capsule independent.
  var model=pose.animator.transform;
  if(model==transform)return;
  var pivot=transform.position;
  float floor=pivot.y-cc.skinWidth;
  if(motor.Grounded && Physics.Raycast(pivot+Vector3.up*.12f,Vector3.down,out var hit,
      .12f+cc.skinWidth+.035f,data.environment,QueryTriggerInteraction.Ignore)
      && hit.normal.y>=Mathf.Cos(cc.slopeLimit*Mathf.Deg2Rad)){
   floor=hit.point.y;
  }
  var pos=model.position;
  pos.y=floor+soleOffset;
  model.position=pos;
 }
}


