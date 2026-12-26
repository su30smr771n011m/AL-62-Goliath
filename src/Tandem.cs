using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
using Obj=UnityEngine.Object;
namespace Goliath {
 /// The front of the AL-62: the pilot behind, the gunner in front, each under a top of his own that is blown off before he ejects. Crew, seats, sticks, warning lights and the ejection itself are the Chicane's.
 static partial class Build {
  /// One block of our files as one renderer with the game's materials. Nothing here takes paint or damage.
  static Renderer Plate(string name,Transform on,int layer,string block,params string[] mats){
   var L=Files.Blocks.Where(b=>b.name==block&&(mats.Length==0||mats.Contains(b.mat))).ToList();Require(L.Count>0,"no shape "+block);
   var o=new GameObject(name);o.layer=layer;o.transform.SetParent(on,false);o.AddComponent<MeshFilter>().sharedMesh=Shape(name,o.transform,L);var r=o.AddComponent<MeshRenderer>();r.sharedMaterials=L.Select(b=>Mat(b.mat)).ToArray();return r;}
  /// The dark inner side of a frame. It lies on the paint sheet, but only shows from close by.
  static Texture2D bold;
  /// The crack lines of the game drawn thicker, for eyes that are metres away and not an arm's length. They lie in the same places, so both sides of a pane tell the same story.
  static Texture2D Bold(Texture lines){
   if(bold)return bold;int w=lines.width,h=lines.height;var rt=RenderTexture.GetTemporary(w,h,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear);var before=RenderTexture.active;Graphics.Blit(lines,rt);RenderTexture.active=rt;
   var t=new Texture2D(w,h,TextureFormat.RGBA32,true,true){name="AL62_cracks",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Trilinear,anisoLevel=8};t.ReadPixels(new Rect(0,0,w,h),0,0);RenderTexture.active=before;RenderTexture.ReleaseTemporary(rt);
   var a=t.GetPixels32();var b=new Color32[a.Length];for(int y=0;y<h;y++)for(int x=0;x<w;x++){int m=0;for(int j=-2;j<=2;j++)for(int i=-2;i<=2;i++){int d=i*i+j*j;if(d>4)continue;int v=a[(y+j+h)%h*w+(x+i+w)%w].a;if(d>1)v=v*(d==2?8:4)/10;if(v>m)m=v;}b[y*w+x]=new Color32(255,255,255,(byte)m);}
   t.SetPixels32(b);t.Apply(true,true);return bold=t;}
  static void Frame(Transform part,Transform on,string block){var r=Plate(block,on,part.gameObject.layer,block);close.Add(r);Graft.Get<DamageMaterial>(part.GetComponent<UnitPart>(),"damageMaterial").renderers.Add(r);}
  static void Inner(Transform part,string block)=>close.Add(Plate(block,part,part.gameObject.layer,block));
  static readonly string[] outer={"QuadVTOL1_canopy","glass_edge"};static string Pane=>Files.Has("AL_glass")?"al_glass":"QuadVTOL1_glass_int";const int InCockpit=3;

  static GameObject Front(Aircraft air,Dictionary<Obj,Obj> map){
   Encyclopedia.Lookup.TryGetValue("AttackHelo1",out var c);Require(c is AircraftDefinition,"the Chicane is missing");
   var third=Obj.Instantiate(c.unitPrefab,bank,false);third.name="chicane";third.transform.localPosition=Vector3.zero;third.transform.localRotation=Quaternion.identity;var W=Names(third);
   foreach(var r in third.GetComponentsInChildren<Renderer>(true))foreach(var m in r.sharedMaterials)if(m&&!M.ContainsKey(m.name))M.Add(m.name,m);
   if(!M.ContainsKey("glass_edge")){var e=new Material(Mat("Matte_black")){name="AL62_glass_edge"};foreach(var n in new[]{"_BaseColor","_Color"})if(e.HasProperty(n))e.SetColor(n,new Color(.10f,.235f,.165f));M["glass_edge"]=e;}
   if(Files.Has("AL_glass"))Thick("al_glass","AL_glass",8.9f);
   // the same cracks for the eyes outside: clear glass without tint or dirt, so that nothing shows until it breaks
   if(Files.Has("AL_glass")&&!M.ContainsKey("al_crack")){
    const string sheet="Texture2D_15033af04b7f42909945f09cd1b851a9",cracks="_SampleTexture2D_51ab9e981153496b807052eb4be84d33_Texture_1_Texture2D";var white=new Color(1,1,1,0);
    var k=new Material(Mat("al_glass")){name="AL62_al_crack"};var clear=new Texture2D(1,1,TextureFormat.RGBA32,false){name="AL62_clear"};clear.SetPixel(0,0,white);clear.Apply();k.SetTexture(sheet,clear);k.SetColor("Color_ebc4234c048d46f093d81898c9ff2cd0",white);
    foreach(var n in new[]{"_Transmission_Strength","_Transmission_Roughness"})k.SetTexture(n,Texture2D.blackTexture);k.SetFloat("_Strength_Mult",.1f);var lines=k.GetTexture(cracks);if(lines)k.SetTexture(cracks,Bold(lines));M["al_crack"]=k;}
   // the frames that hold the glass: a sheet of clamping bars, seals and pins, and plain dark paint for the rest
   if(Files.Has("AL_trim")&&!M.ContainsKey("al_trim")){
    // two sheets of our own for the inside: the frames of the glass, and the walls and shelves beside the seats
    foreach(var (mat,n) in new[]{("al_trim","AL_trim"),("al_side","AL_side")}){var t=new Material(Mat("AttackHelo1_cockpit")){name="AL62_"+mat.Substring(3)};foreach(var (k,f,lin) in new[]{("_BaseMap","",false),("_MainTex","",false),("_BumpMap","_n",true),("_MetallicGlossMap","_m",true),("_OcclusionMap","_ao",true)})t.SetTexture(k,Files.Tex(n+f,lin));M[mat]=t;}
    var d=new Material(Mat("Matte_black")){name="AL62_dark"};foreach(var k in new[]{"_BaseMap","_MainTex"})d.SetTexture(k,Files.Tex("AL_dark",false));foreach(var k in new[]{"_BaseColor","_Color"})d.SetColor(k,Color.white);d.SetFloat("_Smoothness",.12f);M["al_dark"]=d;}
   bool made=Files.Blocks.Any(b=>b.mat=="al_trim");
   var ck=V["cockpit"];var nose=V["nose"];var inside=V["cockpit_internal"];var was=V["pilot"].GetComponent<Pilot>();var kind=was.pilotType;var trim=Graft.Get<ControlsFilter>(was,"autoTrimmer");
   // what the VL-49 has up here goes: glass, doors, seats, a crew of three, sticks
   var gone=new HashSet<string>{"cockpit_LOD1","dash","glass_cockpit","glass_cockpit_int","cockpit_glass","doorMount_FFL","doorMount_FFR","pilot","copilot","WSO","nose_LOD1","nose_glass","nose_glass_int","nose_int","cockpit_internal_simple","warningLights","warningLightsTerrain"};
   foreach(var t in ck.GetComponentsInChildren<Transform>(true).Where(t=>gone.Contains(t.name)).ToArray())Kill(t);
   foreach(var n in new[]{"joystick_L","joystick_R","throttle_L","throttle_R","roof_F_LOD1","floor_FF_LOD1"})Kill(V[n]);
   // skin and solid shapes
   Skin(ck,ck,false,"al_shell");Solid(ck,false,"al_shell");Skin(nose,nose,false,"al_nose");Solid(nose,false,"al_nose");Frame(ck,ck,"al_arch");
   var roof=V["roof_F"];Skin(roof,roof,false,"al_roof_F");Solid(roof,false,"al_roof_F");Skin(V["floor_FF"],V["floor_FF"],false,"al_floor_FF");
   // what shows through holes in the skin, and closes the hold towards the front
   Inner(ck,"al_in_shell");Inner(nose,"al_in_nose");Inner(roof,"al_in_roof_F");Inner(V["floor_FF"],"al_in_floor_FF");Inner(V["floor_FF"],"al_in_room");Inner(V["gearbox_F"],"al_in_gearbox_F");
   // behind the nose: hoops, boxes, the radar, and shreds of skin on both sides of the break
   Inner(ck,"al_in_bay");Frame(ck,ck,"al_torn_shell");Frame(nose,nose,"al_torn_nose");
   NoseRadar.Fit(air,nose,new Vector3(0,-2.55f,15.05f));
   // armoured against everything below 30 mm; the joints carry the extra weight
   Tune(ck,1400,0,.1f);Tune(nose,350,0,.05f);Guard(ck,250,10,120,8);foreach(var j in Part(ck).Joints){j.breakForce*=2.4f;j.breakTorque*=2.4f;}

   Bare(inside);var view=new List<Renderer>();var seen=new List<Renderer>();
   view.Add(Plate("crew stations",inside,InCockpit,"al_inside"));view.Add(Plate("barrier",inside,InCockpit,"al_barrier"));
   seen.Add(Plate("crew stations from outside",inside,ck.gameObject.layer,"al_inside"));seen.Add(Plate("barrier from outside",inside,ck.gameObject.layer,"al_barrier"));
   var crew=new List<Pilot>();var tops=new List<Canopy>();var sticks=new List<Transform>();var levers=new List<Transform>();var lamps=new List<Renderer>();Renderer ground=null;
   foreach(var q in new[]{
     (n:"pilot",right:true,at:new Vector3(0,-.838f,11.168f),tub:new Vector3(0,-.8476f,8.712f),top:new Vector3(0,-.28f,11.17f),a:new Vector3(.438f,.211f,10.075f),b:new Vector3(.432f,.156f,11.370f)),
     (n:"gunner",right:false,at:new Vector3(0,-1.658f,13.018f),tub:new Vector3(0,-1.6476f,10.562f),top:new Vector3(0,-1.10f,13.29f),a:new Vector3(-.469f,-.618f,12.405f),b:new Vector3(-.426f,-.670f,13.240f))}){
    // the man and his seat
    var t=W[q.n];t.SetParent(ck,true);t.position=In(q.at);t.rotation=root.rotation;var p=t.GetComponent<Pilot>();p.pilotType=kind;p.exitDirection=q.right?Pilot.ExitDirection.Right:Pilot.ExitDirection.Left;p.aircraft=air;
    Graft.Set(p,"unitPart",(UnitPart)Part(ck));Graft.Set(p,"ejectionSeat",true);Graft.Set(p,"autoTrimmer",q.right?trim:null);crew.Add(p);close.AddRange(t.GetComponentsInChildren<Renderer>(true));
    // stick and warning lights, where they are in the Chicane's rear cockpit
    Transform Bring(string n){var s=W[n];var o=Obj.Instantiate(s.gameObject,inside,false).transform;o.name=n+"_"+q.n;o.position=In(third.transform.InverseTransformPoint(s.position)+q.tub);o.rotation=root.rotation;foreach(var x in o.GetComponentsInChildren<Transform>(true))x.gameObject.layer=InCockpit;return o;}
    var stick=Bring("joystick");sticks.Add(stick);view.AddRange(stick.GetComponentsInChildren<Renderer>(true));levers.Add(Lever("collective_"+q.n,inside,q.right?new Vector3(-.385f,-.913f,10.70f):new Vector3(-.385f,-1.713f,12.55f),view));Boot.On(levers[levers.Count-1],inside,q.right?Vector3.zero:new Vector3(0,-.80f,1.85f),InCockpit,view);lamps.Add(Bring("warningLightMissile").GetComponent<Renderer>());if(q.right)ground=Bring("warningLightTerrain").GetComponent<Renderer>();
    // the top over his head, a part of its own that comes off whole, with the door on it
    var top=Child(ck,"top_"+q.n,q.top,Quaternion.identity);var part=Graft.Copy(W["canopyframe"].GetComponent<AeroPart>(),top.gameObject);part.parentUnit=air;Graft.Set(part,"liftNormal",null);Graft.Set(part,"damageMaterial",new DamageMaterial());Tune(top,300,0,.01f);Guard(top,250,10,120,8);
    part.Joints=new[]{Joint(Part(ck).Joints[0],Part(ck),2.5e5f)};Skin(top,top,false,"al_top_"+q.n);Solid(top,false,"al_top_"+q.n);
    var hinge=Child(Child(top,"doorMount_"+q.n,q.a,Hinge(q.b-q.a,Vector3.up)),"doorHinge_"+q.n,q.a,Quaternion.identity);hinge.localRotation=Quaternion.identity;Skin(top,hinge,false,"al_door_"+q.n);
    if(made){close.Add(Plate("frame_"+q.n,top,top.gameObject.layer,"al_topin_"+q.n));close.Add(Plate("frame_door_"+q.n,hinge,top.gameObject.layer,"al_doorin_"+q.n));}else{Frame(top,top,"al_topin_"+q.n);Frame(top,hinge,"al_doorin_"+q.n);}
    added.Add(Plate("glass_top_"+q.n,top,ck.gameObject.layer,"al_glass_top_"+q.n,outer));added.Add(Plate("glass_door_"+q.n,hinge,ck.gameObject.layer,"al_glass_door_"+q.n,outer));
    // the pane over his head is a hatch of its own: charges throw it off, then the rocket pulls him out through the hole. The rest of the top stays on.
    var mid=Files.Blocks.First(b=>b.name=="al_glass_roof_"+q.n);var lo=mid.v.Aggregate(Vector3.Min);var hi=mid.v.Aggregate(Vector3.Max);var hatch=Child(top,"hatch_"+q.n,(lo+hi)/2,Quaternion.identity);Child(ck,"wayout_"+q.n,(lo+hi)/2,Quaternion.identity);
    added.Add(Plate("glass_roof_"+q.n,hatch,ck.gameObject.layer,"al_glass_roof_"+q.n,outer));if(made)close.Add(Plate("frame_roof_"+q.n,hatch,ck.gameObject.layer,"al_hatchin_"+q.n));var box=hatch.gameObject.AddComponent<BoxCollider>();box.size=new Vector3(hi.x-lo.x,.07f,hi.z-lo.z);box.enabled=false;
    var panes=new[]{Plate("glass_top_"+q.n+"_int",top,InCockpit,"al_glass_top_"+q.n,Pane),Plate("glass_door_"+q.n+"_int",hinge,InCockpit,"al_glass_door_"+q.n,Pane),Plate("glass_roof_"+q.n+"_int",hatch,InCockpit,"al_glass_roof_"+q.n,Pane)};view.AddRange(panes);
    if(Files.Blocks.Any(b=>b.mat=="al_crack")){var cr=new[]{Plate("cracks_top_"+q.n,top,ck.gameObject.layer,"al_glass_top_"+q.n,"al_crack"),Plate("cracks_door_"+q.n,hinge,ck.gameObject.layer,"al_glass_door_"+q.n,"al_crack"),Plate("cracks_roof_"+q.n,hatch,ck.gameObject.layer,"al_glass_roof_"+q.n,"al_crack")};added.AddRange(cr);panes=panes.Concat(cr).ToArray();}
    var can=Graft.Copy(W["canopyframe"].GetComponent<Canopy>(),hatch.gameObject);can.ejectionTransform=hatch;can.attachedPart=part;can.mass=60;can.ejectionCollider=box;Graft.Set(can,"ejectionForce",new Vector3(0,9000,-2500));Graft.Set(can,"forcePosition",new Vector3(0,0,.12f));Graft.Set(can,"glassRenderers",panes);
    var hf=Graft.Field(typeof(Canopy),"canopyHinges");var hs=Array.CreateInstance(hf.FieldType.GetElementType(),1);var h=Activator.CreateInstance(hf.FieldType.GetElementType(),true);Graft.Set(h,"transform",hinge);Graft.Set(h,"hingeAngle",q.right?90f:-85f);hs.SetValue(h,0);hf.SetValue(can,hs);tops.Add(can);
   }
   // who sits where, what is drawn from inside and what from outside
   var head=crew[0].GetComponentsInChildren<Transform>(true).First(x=>x.name=="helmetCamPoint");head.position=In(new Vector3(0,-.08f,11.10f));air.cockpitViewPoint=head;air.pilots=crew.ToArray();Graft.Set(air,"canopies",tops.ToArray());
   var glass=V["tacScreen"];glass.gameObject.layer=InCockpit;craft.Glass=root.InverseTransformPoint(glass.position);glass.GetComponent<MeshFilter>().sharedMesh=Panels.Faces(craft,null);view.Add(glass.GetComponent<Renderer>());
   Graft.Set(air,"cockpitRenderers",view.ToArray());Graft.Set(air,"exteriorRenderers",seen.ToArray());foreach(var r in view)r.enabled=false;close.AddRange(seen);
   var cp=inside.GetComponent<Cockpit>();var js=(Array)Graft.Field(typeof(Cockpit),"joysticks").GetValue(cp);for(int i=0;i<2;i++)Graft.Set(js.GetValue(i),"transform",sticks[i]);Levers(inside,levers.ToArray());
   var wl=inside.GetComponent<CockpitWarningLights>();Graft.Set(wl,"lightRenderers",lamps.ToArray());Graft.Set(wl,"terrainWarningRenderer",ground);
   map[third.GetComponent<Aircraft>()]=air;map[third]=root.gameObject;map[third.transform]=root;foreach(var n in new[]{"cockpit_R","cockpit_F"})map[Part(W[n])]=Part(ck);
   return third;}
 }
}
