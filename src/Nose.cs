using System;using NuclearOption.Jobs;using UnityEngine;
namespace Goliath {
 /// The forward search radar of the AL-62, always on board. Against aircraft it is an ordinary nose radar of this game, with the wide view of a fixed array.
 /// Vehicles and ships give no radar return here, every sensor finds them by size and line of sight, so the ground search is that same rule with more reach than the naked eye and only inside the beam.
 /// A radar on the mast takes its place, as the radome of the EW-25 does with the radar in its nose. Lose the nose and it is gone.
 sealed class NoseRadar:global::Radar {
  public float Reach=30000,Gain=2.5f,Slow=45,Beam=60;
  protected override void TargetSearch(){
   base.TargetSearch();var at=scanner.position;var ahead=scanner.forward;var L=DetectorManager.GetLoSRequests();BattlefieldGrid.GetUnitsInRangeNonAlloc(at.ToGlobalPosition(),Reach,unitsInRange);
   foreach(var u in unitsInRange){
    if(!u||u is Scenery||u.disabled||u.NetworkHQ==attachedUnit.NetworkHQ||u.speed>Slow||detectedTargets.Contains(u))continue;var to=u.transform.position-at;
    if(to.sqrMagnitude<Mathf.Pow(u.GetVisibility()*Gain,2)&&Vector3.Angle(to,ahead)<Beam)L.Add(new DetectionRequest(this,u,null,0,0));}}
  public static void Fit(Aircraft air,Transform nose,Vector3 at){
   var g=new GameObject("nose radar");g.layer=nose.gameObject.layer;g.transform.SetParent(nose,false);g.transform.position=air.transform.TransformPoint(at);g.transform.rotation=air.transform.rotation;var r=g.AddComponent<NoseRadar>();
   Graft.Set(r,"attachedUnit",(Unit)air);Graft.Set(r,"scanner",g.transform);Graft.Set(r,"part",nose.GetComponent<UnitPart>());Graft.Set(r,"checkInterval",4f);Graft.Set(r,"alertCheckInterval",4f);
   var f=Graft.Field(typeof(TargetDetector),"rotators");f.SetValue(r,Array.CreateInstance(f.FieldType.GetElementType(),0));
   Graft.Set(r,"jamTolerance",.5f);Graft.Set(r,"radarCone",60f);Graft.Set(r,"powerDraw",3f);r.RadarParameters=new RadarParams{maxRange=40000,maxSignal=4,minSignal=.5f,clutterFactor=.2f,dopplerFactor=.1f};}
 }
}
