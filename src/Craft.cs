using UnityEngine;
namespace Goliath {
 /// The attack version. From the hold backwards it is the same machine as the VL-62, which is a mod of its own.
 sealed class Craft {
  public string Key,Code,Name,Text,Pics="";public bool Tandem;public int Hash;public float Price,Empty;public Vector3 Glass;public AircraftDefinition Definition;
  public static readonly Craft Attack=new Craft{Key="AL62",Code="AL-62",Name="AL-62 Goliath",Pics="al_",Tandem=true,Hash=0x414C6201,Price=32,Empty=32500,
   Text="The attack version of the Goliath keeps the 40 ton hold and adds an armored tandem cockpit with ejection seats. It brings the firepower of a gunship and its own ground force to the same fight."};
  public static readonly Craft[] All={Attack};
  public static Craft Of(Unit u){if(u){object d=u.definition;foreach(var c in All)if(!(c.Definition is null)&&ReferenceEquals(d,c.Definition))return c;}return null;}
  /// A drawing of its own where there is one, else the one of the first aircraft.
  public string Pic(string n)=>Pics!=""&&Files.Has(Pics+n)?Pics+n:n;
  public string List(string n)=>System.IO.Path.Combine(Files.Folder,Pic(n)+".txt");
 }
}
