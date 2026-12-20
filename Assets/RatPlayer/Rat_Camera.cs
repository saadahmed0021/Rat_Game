using UnityEngine;
public class Rat_Camera:MonoBehaviour {
 public Transform target;
 public Rat_Data data;
 public float Yaw{get;private set;}
 float pitch,distance,dv;
 Vector3 anchor,vel;
 void OnEnable(){
  target.localPosition=Vector3.up*data.targetHeight;
  pitch=data.pitch;Yaw=target.eulerAngles.y;distance=data.distance;anchor=target.position;
  if(data.lockCursor)Cursor.lockState=CursorLockMode.Locked;
 }
 void OnDisable(){if(data.lockCursor)Cursor.lockState=CursorLockMode.None;}
 public void Orbit(Vector2 look){
  Yaw=Mathf.Repeat(Yaw+look.x,360);pitch=Mathf.Clamp(pitch-look.y,data.minPitch,data.maxPitch);
 }
 void LateUpdate(){
  anchor=Vector3.SmoothDamp(anchor,target.position,ref vel,data.followTime);
  var drift=anchor-target.position;
  if(drift.sqrMagnitude>.0001f && Physics.SphereCast(target.position,data.probe,drift.normalized,out var obstruction,drift.magnitude,data.environment,QueryTriggerInteraction.Ignore)){
   anchor=target.position+drift.normalized*Mathf.Max(0,obstruction.distance-.02f);vel=Vector3.zero;
  }
  var rot=Quaternion.Euler(pitch,Yaw,0);
  var back=rot*Vector3.back;
  float limit=data.distance;
  if(Physics.SphereCast(anchor,data.probe,back,out var hit,limit,data.environment,QueryTriggerInteraction.Ignore))
   limit=Mathf.Max(.03f,hit.distance-.04f);
  if(distance>=limit){distance=limit;dv=0;}else distance=Mathf.Min(limit,Mathf.SmoothDamp(distance,limit,ref dv,data.returnTime));
  transform.SetPositionAndRotation(anchor+back*distance,rot);
 }
}
