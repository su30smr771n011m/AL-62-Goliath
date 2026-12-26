using System.Collections.Generic;using UnityEngine;
namespace Goliath {
 /// The rubber boot round the foot of the collective, like the one on the gear stick of a car. Its foot is clamped to the shelf, its top to the lever, and the folds in between follow the lever. boot.py has the same sums.
 sealed class Boot:MonoBehaviour {
  const int Rings=30,Seg=28,Folds=5;const float A=.096f,B=.043f,Top=.342f,R1=.0222f,Rise=45.5f*Mathf.Deg2Rad;
  static readonly Vector2[] Band={new Vector2(.0005f,.0246f),new Vector2(.0100f,.0246f),new Vector2(.0112f,.0225f),new Vector2(.0116f,.0180f)};      // the clamp: along the lever, radius
  static readonly Vector3 Foot=new Vector3(-.385f,-.7199f,10.8738f),Along=new Vector3(0,-.596f,1).normalized,Up=new Vector3(0,1,.596f).normalized;
  public Transform lever;public Vector3 shift;Mesh m;Renderer seen;Vector3[] v;Vector3 last;
  static Material rubber;
  static Material Rubber(){
   if(rubber)return rubber;rubber=Build.Dark("AL62_boot",Color.white);const int N=256;var t=new Texture2D(2,N,TextureFormat.RGBA32,true,false){name="AL62_boot",wrapMode=TextureWrapMode.Clamp,anisoLevel=4};var c=new Color32[N*2];
   for(int i=0;i<N;i++){float u=(i+.5f)/N,k=u/.94f,f=Mathf.Abs(Mathf.Cos(Mathf.PI*Folds*k));float b=(k<1?9+17*Mathf.Pow(f,1.4f):20)*(.72f+.28f*Mathf.Clamp01(u*3));byte g=(byte)Mathf.RoundToInt(b);c[i*2]=c[i*2+1]=new Color32(g,g,(byte)(g+1),255);}
   t.SetPixels32(c);t.Apply(true,true);foreach(var n in new[]{"_BaseMap","_MainTex"})if(rubber.HasProperty(n))rubber.SetTexture(n,t);if(rubber.HasProperty("_Smoothness"))rubber.SetFloat("_Smoothness",.3f);return rubber;}
  public static void On(Transform lever,Transform inside,Vector3 shift,int layer,List<Renderer> view){
   var o=Build.Spot("boot_"+lever.name,inside);o.gameObject.layer=layer;o.gameObject.AddComponent<MeshFilter>();var r=o.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=Rubber();r.enabled=false;view.Add(r);var b=o.gameObject.AddComponent<Boot>();b.lever=lever;b.shift=shift;}
  void LateUpdate(){
   if(!seen)seen=GetComponent<Renderer>();if(!seen.enabled||!lever)return;
   var d=transform.InverseTransformDirection(lever.TransformDirection(new Vector3(0,Mathf.Sin(Rise),Mathf.Cos(Rise))));if(m&&(d-last).sqrMagnitude<1e-7f)return;last=d;Fold(transform.InverseTransformPoint(lever.position),d);}
  void Fold(Vector3 pivot,Vector3 d){
   int K=Rings+1+Band.Length;bool fresh=!m;if(fresh){m=new Mesh{name="AL62_boot"};m.MarkDynamic();v=new Vector3[K*Seg];}
   var c0=Foot+shift;var c1=pivot+d*Top;float L=Vector3.Distance(c0,c1);var m0=Up*(L*1.25f);var m1=d*L;
   for(int k=0;k<K;k++){
    float ra,rb,p=2,w=0;Vector3 c,n;
    if(k<=Rings){float t=k/(float)Rings,t2=t*t,t3=t2*t,h=t2*(3-2*t),q=Mathf.Pow(1-t,1.35f);c=c0*(2*t3-3*t2+1)+m0*(t3-2*t2+t)+c1*(-2*t3+3*t2)+m1*(t3-t2);n=(Up*(1-h)+d*h).normalized;ra=R1+(A-R1)*q;rb=R1+(B-R1)*q;p=2+2.2f*(1-t)*(1-t);w=.0052f*Mathf.Min(1,Mathf.Min(t*7,(1-t)*5))*(2*Mathf.Abs(Mathf.Cos(Mathf.PI*Folds*t))-1.25f);}
    else{var s=Band[k-Rings-1];ra=rb=s.y;c=c1+d*s.x;n=d;}
    var y=Vector3.Cross(n,Vector3.right).normalized;if(Vector3.Dot(y,Along)<0)y=-y;
    for(int i=0;i<Seg;i++){float a=i*2*Mathf.PI/Seg,cs=Mathf.Cos(a),sn=Mathf.Sin(a),r=p==2?1:Mathf.Pow(Mathf.Pow(Mathf.Abs(cs),p)+Mathf.Pow(Mathf.Abs(sn),p),-1/p);v[k*Seg+i]=c+y*((ra+w)*cs*r)+Vector3.right*((rb+w)*sn*r);}}
   m.vertices=v;
   if(fresh){
    var uv=new Vector2[v.Length];for(int k=0;k<K;k++)for(int i=0;i<Seg;i++)uv[k*Seg+i]=new Vector2(.5f,k<=Rings?k/(float)Rings*.94f:.95f+.05f*(k-Rings)/Band.Length);m.uv=uv;
    var t=new int[(K-1)*Seg*6];int o=0;for(int k=0;k<K-1;k++)for(int i=0;i<Seg;i++){int j=(i+1)%Seg,a=k*Seg+i,b=k*Seg+j,e=(k+1)*Seg+j,f=(k+1)*Seg+i;t[o++]=a;t[o++]=b;t[o++]=e;t[o++]=a;t[o++]=e;t[o++]=f;}
    // outwards: the first ring tells which way round that is
    var g=Vector3.Cross(v[Seg*9+1]-v[Seg*9],v[Seg*10+1]-v[Seg*9]);var mid=Vector3.zero;for(int i=0;i<Seg;i++)mid+=v[Seg*9+i]/Seg;if(Vector3.Dot(g,v[Seg*9]-mid)<0)for(int i=0;i<t.Length;i+=3)(t[i+1],t[i+2])=(t[i+2],t[i+1]);m.triangles=t;GetComponent<MeshFilter>().sharedMesh=m;}
   m.RecalculateNormals();m.RecalculateBounds();}
  void OnDestroy(){if(m)Destroy(m);}
 }
}
