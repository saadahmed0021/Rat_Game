using UnityEngine;
public class Rat_Collider:MonoBehaviour {
 CharacterController capsule;
 Rat_Data d;
 public bool Blocked{get;private set;}
 public void Init(CharacterController cc,Rat_Data data){capsule=cc;d=data;
  cc.slopeLimit=d.slope;cc.stepOffset=Mathf.Min(d.step,d.running-.02f);
  cc.radius=d.radius;cc.height=d.standing;cc.center=Vector3.up*(d.standing*.5f);}
 public void Fit(float amount){
  float h=Mathf.Lerp(d.standing,d.running,amount);
  Vector3 center=new Vector3(0,h*.5f,d.runOffset*amount);
  var axis=Vector3.up*(h*.5f-d.radius);
  var pos=transform.TransformPoint(center);
  Blocked=Physics.CheckCapsule(pos-axis+Vector3.up*.045f,pos+axis,d.radius-.012f,d.environment,QueryTriggerInteraction.Ignore);
  if(Blocked)return;
  if(Mathf.Abs(capsule.height-h)>.0001f){capsule.height=h;capsule.center=center;}
 }
 public bool CanStand(){
  var p=transform.position;
  return !Physics.CheckCapsule(p+Vector3.up*(d.running-d.radius),p+Vector3.up*(d.standing-d.radius),d.radius-.005f,d.environment,QueryTriggerInteraction.Ignore);
 }
}
