using UnityEngine;
public class Rat_Movement:MonoBehaviour {
 public float Vertical{get;private set;}
 public float Speed{get;private set;}
 public bool Grounded{get;private set;}
 float angular;
 // Keep animation rate tied to displacement after collisions.
 Vector3 velocity;
 public void Step(CharacterController cc,Rat_Data d,Vector3 wish,float limit,float dt){
  Vector3 target=wish*limit;
  float rate=target.sqrMagnitude<velocity.sqrMagnitude||Vector3.Dot(target,velocity)<0?d.deceleration:d.acceleration;
  velocity=Vector3.MoveTowards(velocity,target,rate*dt);
  if(velocity.sqrMagnitude>.0025f){
   float yaw=Mathf.Atan2(velocity.x,velocity.z)*Mathf.Rad2Deg;
   transform.rotation=Quaternion.Euler(0,Mathf.SmoothDampAngle(transform.eulerAngles.y,yaw,ref angular,d.turnTime,720,dt),0);
  }
  var p=transform.position;var c=transform.TransformPoint(cc.center);
  float rad=cc.radius*.85f;
  bool floor=Physics.SphereCast(c,rad,Vector3.down,out var hit,cc.height*.5f-rad+d.snap,d.environment,QueryTriggerInteraction.Ignore);
  var planar=velocity;
  if(floor&&hit.normal.y>=Mathf.Cos(d.slope*Mathf.Deg2Rad)&&Vertical<=0){
   planar=Vector3.ProjectOnPlane(velocity,hit.normal).normalized*velocity.magnitude;
   Vertical=-2;
  }else Vertical=Mathf.Max(-d.terminal,Vertical+d.gravity*dt);
  var flags=cc.Move((planar+Vector3.up*Vertical)*dt);
  Grounded=(flags&CollisionFlags.Below)!=0;
  if(Grounded)Vertical=-2;
  var delta=transform.position-p;delta.y=0;
  Speed=delta.magnitude/Mathf.Max(.00001f,dt);
  if((flags&CollisionFlags.Sides)!=0&&Speed<.02f)velocity=Vector3.zero;
 }
}
