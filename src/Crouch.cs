using System;using System.Linq;using HarmonyLib;using UnityEngine;
namespace Goliath {
 /// The T9K45 of the PALA mod is as tall as the hold. In there it rides the way it does under the sloping roof of the C-75: radar folded, turret let down 40 cm. Rolling out it stays down until the tail is behind it, then it comes up again.
 sealed class Crouch:MonoBehaviour {
  const string Key="local_t9k45";const float Drop=.395f,Eye=.195f,Clear=-16.3f,Rise=1.4f;static System.Reflection.MethodInfo place,snap;static Type rig;
  Transform head,eye,from;Vector3 h0,e0,h1,e1;float k=1,give;
  public static void Hook(Harmony h){
   h.Patch(AccessTools.Method(typeof(CarriedUnit),"Initialize"),postfix:new HarmonyMethod(typeof(Crouch),nameof(Loaded)){priority=Priority.Last});
   h.Patch(AccessTools.Method(typeof(GroundVehicle),"DeployFromRamp"),postfix:new HarmonyMethod(typeof(Crouch),nameof(Rolls)){priority=Priority.Last});
   h.Patch(AccessTools.Method(typeof(CargoDeploymentSystem),"Initialize"),postfix:new HarmonyMethod(typeof(Crouch),nameof(Drops)){priority=Priority.Last});}
  /// Looked up when a T9K45 is there, so that the other mod may load before or after us, or not at all.
  static bool Find(GameObject vehicle){
   if(place!=null&&rig!=null)return true;var r=vehicle.GetComponents<MonoBehaviour>().FirstOrDefault(x=>x&&x.GetType().Name=="T45Rig");if(!r)return false;rig=r.GetType();
   var cargo=rig.Assembly.GetType(rig.Namespace+".Cargo");place=cargo==null?null:AccessTools.Method(cargo,"Place",new[]{typeof(Transform),typeof(bool)});snap=AccessTools.Method(rig,"SnapForTransport");
   if(place==null)Plugin.Log.LogWarning("this version of the T9K45 has no transport pose, it rides at full height");return place!=null;}
  static void Loaded(CarriedUnit __instance,UnitDefinition __0,UnitCargo __2){
   try{if(!__0||__0.jsonKey!=Key||!__2||Craft.Of(__2.GetAircraft())==null||!Find(__0.unitPrefab))return;place.Invoke(null,new object[]{__instance.transform,true});}catch(Exception e){Plugin.Log.LogError(e);}}
  static void Rolls(GroundVehicle __instance,Unit __0)=>Down(__instance,__0);
  static void Drops(Unit __0){if(__0 is GroundVehicle v&&v.definition&&v.definition.jsonKey==Key){Unit near=null;float d=30;foreach(var u in FindObjectsOfType<Aircraft>()){float x=Vector3.Distance(u.transform.position,v.transform.position);if(x<d&&Craft.Of(u)!=null){d=x;near=u;}}Down(v,near);}}
  static void Down(GroundVehicle v,Unit from){
   try{if(!v||!from||!v.definition||v.definition.jsonKey!=Key||Craft.Of(from)==null||v.GetComponent<Crouch>()||!Find(v.gameObject))return;
    var r=v.GetComponent(rig);var head=(Graft.Get<Component>(r,"Head"))?.transform;var eye=Graft.Get<Transform>(r,"Optic");if(!head)return;snap?.Invoke(r,null);
    var c=v.gameObject.AddComponent<Crouch>();c.head=head;c.eye=eye;c.from=from.transform;c.h0=head.localPosition;var up=v.transform.up;c.h1=c.h0+head.parent.InverseTransformVector(-up*Drop);if(eye){c.e0=eye.localPosition;c.e1=c.e0+eye.parent.InverseTransformVector(-up*Eye);}c.give=Time.time+25;c.Pose();}
   catch(Exception e){Plugin.Log.LogError(e);}}
  void Pose(){float t=k*k*(3-2*k);head.localPosition=Vector3.Lerp(h0,h1,t);if(eye)eye.localPosition=Vector3.Lerp(e0,e1,t);}
  void FixedUpdate(){
   if(!head){Destroy(this);return;}
   bool under=from&&Time.time<give;if(under){var p=from.InverseTransformPoint(transform.position);under=p.z>Clear&&p.z<12&&Mathf.Abs(p.x)<8&&Mathf.Abs(p.y)<9;}
   if(!under)k=Mathf.MoveTowards(k,0,Time.fixedDeltaTime/Rise);Pose();if(k==0)Destroy(this);}
 }
}
