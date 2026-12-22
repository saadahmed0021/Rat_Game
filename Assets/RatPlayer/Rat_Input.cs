using UnityEngine;
using UnityEngine.InputSystem;
public class Rat_Input:MonoBehaviour {
 public InputActionAsset actions;
 InputActionMap map;
 public InputAction Action(string actionName) => map.FindAction(actionName,true);
 InputAction move,look,sprint;
 public Vector2 Move=>Vector2.ClampMagnitude(move.ReadValue<Vector2>(),1);
 public bool Sprint=>sprint.IsPressed();
 public Vector2 Orbit(Rat_Data d,float dt)=>look.ReadValue<Vector2>()*(look.activeControl?.device is Gamepad?d.stick*dt:d.mouse);
 void OnEnable(){
  if(map==null){map=actions.FindActionMap("Player",true).Clone();move=map["Move"];look=map["Look"];sprint=map["Sprint"];}
  map.Enable();
 }
 void OnDisable()=>map?.Disable();
 void OnDestroy()=>map?.Dispose();
}

