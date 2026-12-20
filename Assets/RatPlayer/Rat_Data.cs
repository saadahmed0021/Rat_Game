using UnityEngine;
[CreateAssetMenu(menuName="Rat/Locomotion")]
public class Rat_Data:ScriptableObject {
 [Header("Metres and seconds")]
 public float walk=2,run=5.5f, acceleration=8, deceleration=10,turnTime=.12f,gravity=-20,terminal=35;
 public float walkStrideSpeed=.56f,runStrideSpeed=2.23f;
 [Header("Contacts")]
 public LayerMask environment=~0;
 public float slope=48,step=.16f,snap=.11f,radius=.216f,standing=1.19f,running=.59f,runOffset=.16f;
 [Header("Orbit")]
 public float distance=2.85f,targetHeight=.67f,pitch=15,minPitch=-27,maxPitch=68,mouse=.115f,stick=160,followTime=.055f,returnTime=.17f,probe=.16f;
 public bool lockCursor=true;
}
