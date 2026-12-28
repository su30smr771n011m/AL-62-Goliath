using System;using System.Collections;using System.Collections.Generic;using System.Linq;using HarmonyLib;using UnityEngine;
using Obj=UnityEngine.Object;
namespace Goliath {
 /// A blade that breaks comes off in one piece from where it broke, with the speed and the spin it had. When the crew ejects that place is the root, so whole blades sail away to the sides.
 static class Shed {
  public static GameObject Charge;static float bang=-1;
  static readonly Type S=AccessTools.Inner(typeof(SwashRotor),"RotorSegment");
  static object Of(object s,string n)=>AccessTools.Field(S,n).GetValue(s);
  public static bool Before(SwashRotor __instance,Aircraft ___aircraft,Array ___segments,RotorShaft ___rotorShaft,Transform ___hub,ref float ___length,float ___originalLength,ref float ___mass,float ___originalMass,ref int ___lastAttachedSegmentIndex){
   if(Craft.Of(___aircraft)==null)return true;
   int n=___segments.Length,last=___lastAttachedSegmentIndex,first=last+1;float left=___length/___originalLength;___mass=___originalMass*left;
   while(first>0&&left<(first-.5f)/n)first--;
   if(first>last)return false;___lastAttachedSegmentIndex=first-1;
   for(int i=first;i<=last;i++){var s=___segments.GetValue(i);AccessTools.Field(S,"detached").SetValue(s,true);((MeshFilter)Of(s,"meshFilter")).mesh=(Mesh)Of(s,"slowMesh");((MeshRenderer)Of(s,"meshRenderer")).material=(Material)Of(s,"slowMaterial");}
   // the pieces hang one inside the other, so the first one carries the rest
   var t=(Transform)Of(___segments.GetValue(first),"transform");float long_=___originalLength*(last-first+1)/n;float k=t.lossyScale.z;var mid=t.TransformPoint(0,0,long_/2/k);var axis=Graft.Get<Transform>(___rotorShaft,"hubRotator").up;
   var spin=axis*(Graft.Get<float>(___rotorShaft,"angularSpeed")*Graft.Get<int>(___rotorShaft,"directionMult"));var body=___aircraft.rb;var part=__instance.GetComponentInParent<UnitPart>();if(part&&part.rb)body=part.rb;
   var v=(body?body.GetPointVelocity(mid):Vector3.zero)+Vector3.Cross(spin,mid-___hub.position);if(body)spin+=body.angularVelocity;
   t.SetParent(null);foreach(var x in t.GetComponentsInChildren<Transform>(true))x.gameObject.layer=PhysicsLayers.IgnoreCollisions;
   var box=t.gameObject.AddComponent<BoxCollider>();box.center=new Vector3(0,0,long_/2/k);box.size=new Vector3(.6f,.12f,long_)/k;
   var rb=t.gameObject.AddComponent<Rigidbody>();rb.mass=___originalMass*(last-first+1)/n;rb.maxAngularVelocity=40;rb.linearVelocity=v+axis*2;rb.angularVelocity=spin;rb.interpolation=RigidbodyInterpolation.Interpolate;rb.linearDamping=.08f;rb.angularDamping=.12f;
   // thrown off on purpose: a small charge goes off at the root of every blade, and flash and smoke travel on with the aircraft
   if(first==0&&___aircraft.HasEjected()&&Charge){var e=Obj.Instantiate(Charge,Datum.origin);foreach(var g in e.GetComponentsInChildren<SetGlobalParticles>(true))Obj.DestroyImmediate(g);   // this one would pin the smoke to the world a frame later
    e.transform.SetPositionAndRotation(t.TransformPoint(0,0,.2f/k),Quaternion.LookRotation(axis));e.SetActive(true);e.AddComponent<Drift>().v=body?body.GetPointVelocity(t.position):Vector3.zero;
    e.transform.localScale=Vector3.one*.17f;foreach(var p in e.GetComponentsInChildren<ParticleSystem>(true)){p.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=p.main;m.simulationSpace=ParticleSystemSimulationSpace.Local;m.scalingMode=ParticleSystemScalingMode.Hierarchy;m.startLifetimeMultiplier*=.45f;p.Play();}foreach(var l in e.GetComponentsInChildren<Light>(true))l.range*=.3f;if(Time.time-bang>.05f){bang=Time.time;foreach(var r in e.GetComponents<RandomSound>())r.Play();}Obj.Destroy(e,8);}
   Obj.Destroy(t.gameObject,30);return false;}
 }
 /// A puff that leaves with the speed of the aircraft and then slows down faster than it does.
 sealed class Drift:MonoBehaviour {public Vector3 v;void Update(){transform.position+=v*Time.deltaTime;v*=Mathf.Exp(-1.1f*Time.deltaTime);}}
 /// The way out of the AL-62: the glass over the head goes first, then a small rocket climbs a rail behind the seat, pulls its line tight and drags the man out after it by his harness, stretched out and through the middle of the hatch. The seat stays where it is: with knees and seat pan nobody fits through.
 sealed class Tractor:MonoBehaviour {
  /// The game lets everyone climb out who is slower than 10 m/s. In the air that is a fall, so there the seats are used at any speed; standing on its wheels the crew still walks away.
  public static void Choose(PilotDismounted __instance){
   if(__instance.NetworkejectType!=PilotDismounted.EjectType.BailOut||!UnitRegistry.TryGetUnit((PersistentID?)__instance.parentUnit,out Aircraft a))return;var c=Craft.Of(a);if(c==null||!c.Tandem||a.radarAlt<3)return;
   __instance.NetworkejectType=PilotDismounted.EjectType.EjectionSeat;}
  const float Line=3.4f,Pull=620;      // metres of line, m/s2 of the rocket alone
  static readonly AccessTools.FieldRef<EjectionSeat,Transform> Nozzle=AccessTools.FieldRefAccess<EjectionSeat,Transform>("nozzle");static readonly AccessTools.FieldRef<EjectionSeat,Rigidbody> Body=AccessTools.FieldRefAccess<EjectionSeat,Rigidbody>("pilotRB");
  static readonly AccessTools.FieldRef<EjectionSeat,ParticleSystem[]> Flames=AccessTools.FieldRefAccess<EjectionSeat,ParticleSystem[]>("ejectParticles");static readonly AccessTools.FieldRef<EjectionSeat,float> Burn=AccessTools.FieldRefAccess<EjectionSeat,float>("duration");
  static Mesh shape;static Material paint,cord;
  static readonly Dictionary<PilotDismounted,Tractor> all=new Dictionary<PilotDismounted,Tractor>();static readonly AccessTools.FieldRef<PilotDismounted,Animator> Pose=AccessTools.FieldRefAccess<PilotDismounted,Animator>("animator");
  EjectionSeat seat;UnitPart part;PilotDismounted man;Transform rocket;LineRenderer rope;Vector3 at,dir,free;float t,taut=-1;bool let;
  public static bool Before(EjectionSeat __instance,UnitPart unitPart){
   var c=Craft.Of(unitPart?unitPart.parentUnit:null);if(c==null||!c.Tandem)return true;if(__instance.TryGetComponent<Tractor>(out _))return true;
   __instance.gameObject.AddComponent<Tractor>().Begin(__instance,unitPart);return false;}
  void Begin(EjectionSeat s,UnitPart p){
   seat=s;part=p;man=s.GetComponentInParent<PilotDismounted>();if(man)all[man]=this;Burn(seat)=.8f;at=part.transform.InverseTransformPoint(Body(seat).position);
   var r=s.GetComponent<MeshRenderer>();var m=s.GetComponent<MeshFilter>();if(r&&m){var e=new GameObject("empty seat");e.layer=part.gameObject.layer;e.transform.SetParent(part.transform,false);e.transform.SetPositionAndRotation(s.transform.position,s.transform.rotation);e.AddComponent<MeshFilter>().sharedMesh=m.sharedMesh;e.AddComponent<MeshRenderer>().sharedMaterials=r.sharedMaterials;r.enabled=false;}
   // the way out: from the chest to the middle of the hatch
   var out_=part.GetComponentsInChildren<Transform>(true).Where(x=>x.name.StartsWith("wayout_")).OrderBy(x=>(x.position-s.transform.position).sqrMagnitude).FirstOrDefault();var n=Nozzle(seat);if(out_)n.rotation=Quaternion.FromToRotation(n.up,out_.position-s.transform.TransformPoint(0,.35f,-.05f))*n.rotation;
   var g=new GameObject("tractor rocket");rocket=g.transform;g.AddComponent<MeshFilter>().sharedMesh=shape?shape:shape=Shape();g.AddComponent<MeshRenderer>().sharedMaterial=paint?paint:paint=Build.Dark("tractor rocket",new Color(.30f,.31f,.30f));
   var l=new GameObject("line");l.transform.SetParent(rocket,false);rope=l.AddComponent<LineRenderer>();rope.sharedMaterial=cord?cord:cord=Build.Dark("tractor line",new Color(.10f,.10f,.09f));rope.useWorldSpace=true;rope.positionCount=6;rope.startWidth=rope.endWidth=.035f;rope.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   foreach(var f in Flames(seat))if(f){f.transform.SetParent(rocket,false);f.transform.localPosition=new Vector3(f.name.EndsWith("L")?-.07f:.07f,.06f,0);f.Play();}
   dir=Nozzle(seat).up;Place(0);}
  Vector3 Hook=>man?man.transform.TransformPoint(0,.62f,-.10f):seat.transform.TransformPoint(0,.62f,-.10f);
  /// The rocket sits behind the head rest and leads by the length of the line.
  void Place(float ahead){rocket.position=Hook+dir*(ahead-.5f);rocket.rotation=Quaternion.FromToRotation(Vector3.up,dir);float slack=Mathf.Clamp01(1-Mathf.Max(ahead,0)/Line);var a=Hook;var b=rocket.position;for(int i=0;i<6;i++){float k=i/5f;rope.SetPosition(i,Vector3.Lerp(a,b,k)+part.transform.right*(Mathf.Sin(k*Mathf.PI)*slack*.25f));}}
  void FixedUpdate(){
   if(!seat){Destroy(this);return;}t+=Time.fixedDeltaTime;
   if(taut<0){var b=Body(seat);if(part&&b){b.Move(part.transform.TransformPoint(at),part.transform.rotation);if(part.rb&&!b.isKinematic){b.linearVelocity=part.rb.GetPointVelocity(b.position);b.angularVelocity=part.rb.angularVelocity;}}
    if(.5f*Pull*t*t>=Line){taut=t;seat.Fire(part);}}}
  /// The parachute waits until the rocket has done its work and the man has flown free for a while. Close to the ground it opens at once.
  public static void Wait(PilotDismounted __instance,ref bool __result){
   if(!__result||!all.TryGetValue(__instance,out var x)||!x)return;if(x.taut>=0&&x.t-x.taut>Burn(x.seat)+2.5f)return;float vy=__instance.rb.linearVelocity.y;if(vy<-1&&__instance.radarAlt/-vy<2.4f)return;__result=false;}
  void LateUpdate(){
   // pulled by the shoulders he hangs straight instead of sitting on air
   if(man&&taut>=0&&t-taut>.07f&&man.animationState<PilotDismounted.PilotState.parachuting)Pose(man).SetInteger("PilotState",(int)PilotDismounted.PilotState.parachuting);
   if(!rocket||!seat)return;
   if(taut<0){dir=Nozzle(seat).up;Place(Mathf.Min(.5f*Pull*t*t,Line));return;}
   if(!let){dir=Vector3.Slerp(dir,Vector3.RotateTowards(Nozzle(seat).up,Vector3.up,.5f,0),4*Time.deltaTime).normalized;Place(Line);free=(Body(seat)?Body(seat).linearVelocity:Vector3.zero)+dir*22;if(t-taut>Burn(seat)){let=true;foreach(var f in Flames(seat))if(f)f.Stop(true,ParticleSystemStopBehavior.StopEmitting);Destroy(rocket.gameObject,6);}return;}
   // the line lets go of the man and trails behind the rocket
   free+=Physics.gravity*Time.deltaTime;rocket.position+=free*Time.deltaTime;var f_=free.normalized;rocket.rotation=Quaternion.Slerp(rocket.rotation,Quaternion.FromToRotation(Vector3.up,f_),3*Time.deltaTime);for(int i=0;i<6;i++)rope.SetPosition(5-i,rocket.position-f_*(Line*i/5f)+Vector3.down*(.06f*i*i));}
  void OnDestroy(){if(!(man is null))all.Remove(man);if(rocket&&!let)Destroy(rocket.gameObject);}
  /// Tube, round nose and four nozzles that point past the man below.
  static Mesh Shape(){
   var v=new List<Vector3>();var tr=new List<int>();const int N=12;
   void Lathe(Vector2[] p,Vector3 o,Quaternion q){int b=v.Count;foreach(var c in p)for(int i=0;i<=N;i++){float a=i*2*Mathf.PI/N;v.Add(o+q*new Vector3(c.x*Mathf.Cos(a),c.y,c.x*Mathf.Sin(a)));}
    for(int k=0;k<p.Length-1;k++)for(int i=0;i<N;i++){int a=b+k*(N+1)+i,c=a+N+1;tr.AddRange(new[]{a,c,a+1,a+1,c,c+1});}}
   Lathe(new[]{new Vector2(0,0),new Vector2(.055f,0),new Vector2(.055f,.02f),new Vector2(.055f,.62f),new Vector2(.05f,.70f),new Vector2(.03f,.76f),new Vector2(0,.78f)},Vector3.zero,Quaternion.identity);
   for(int k=0;k<4;k++){var q=Quaternion.Euler(0,90*k+45,0)*Quaternion.Euler(0,0,155);Lathe(new[]{new Vector2(.016f,0),new Vector2(.03f,.11f),new Vector2(.022f,.10f),new Vector2(0,.03f)},Quaternion.Euler(0,90*k+45,0)*new Vector3(.045f,.10f,0),q);}
   var m=new Mesh{name="AL62_tractor_rocket"};m.SetVertices(v);m.SetTriangles(tr,0);m.RecalculateNormals();m.RecalculateBounds();return m;}
 }
}
