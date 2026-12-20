using UnityEngine;
public class Rat_Animation:MonoBehaviour {
 public Animator animator;
 static readonly int speed=Animator.StringToHash("Speed"),moving=Animator.StringToHash("IsMoving"),ground=Animator.StringToHash("IsGrounded"),sprint=Animator.StringToHash("IsSprinting"),vertical=Animator.StringToHash("VerticalVelocity"),walkRate=Animator.StringToHash("WalkRate"),runRate=Animator.StringToHash("RunRate");
 // Speed is in blend-tree units. The configured walk pace maps to threshold 2.
 public float Posture(){
  var st=animator.GetCurrentAnimatorStateInfo(0);
  if(st.IsName("Quadrupedal Locomotion"))return 1;
  if(st.IsName("Walk to Run"))return Mathf.SmoothStep(0,1,Mathf.InverseLerp(.06f,.87f,st.normalizedTime));
  if(st.IsName("Run to Walk"))return 1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.12f,.95f,st.normalizedTime));
  return 0;
 }
 public void Sync(Rat_Movement motor,Rat_Data d,bool request,bool clearance,float dt){
  float v=motor.Speed;
  animator.SetFloat(speed,v*2/d.walk,.065f,dt);
  animator.SetFloat(walkRate,Mathf.Lerp(1,Mathf.Clamp(v/d.walkStrideSpeed,.65f,2.2f),Mathf.Clamp01(v/d.walk)));
  animator.SetFloat(runRate,(!clearance&&v<.025f)?0:Mathf.Clamp(v/d.runStrideSpeed,.32f,2.3f));
  animator.SetBool(moving,v>.035f);
  animator.SetBool(sprint,(request&&v>.06f)||(!clearance&&Posture()>.48f));
  animator.SetBool(ground,motor.Grounded);animator.SetFloat(vertical,motor.Vertical);
 }
}
