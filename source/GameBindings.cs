// Build-time declarations only (updated for new game version dump).
// ESP + aimbot test: only members used by MizzeTest.cs.
using System;
using System.Collections;
using UnityEngine;
[assembly: System.Reflection.AssemblyVersion("0.86.0.518")]
namespace GCommon
{
    public class SingletonModule<T> where T:class {public static T instance {get {return null;}}}
    public class UIModelManager : SingletonModule<UIModelManager> {public T GetModel<T>() where T:class {return null;}}
    public class ResHotUpdater {public void FinalHash(){}}
}
namespace COW
{
    public static partial class GameFacade
    {
        public static GamePlay.HGLGCJPLLHH CurrentMatch(){return null;}
        public static GamePlay.Player GetLocalPlayerOrObServer(){return null;}
    }
}
namespace COW.GamePlay
{
    public enum EPKKBKAKNIP {Default=0,Head=1,Body=2}
    public class JNHPMNJDKEN
    {
        public GameObject GNJEAJLMLOD;
        public Collider FDLEJHEJIOO;
        public Vector3 IOOEGEGOKKM,FNGPECCEDNC,DMHAABEHJFF,DBLKHBPJNBJ,IDLCMKAOCBK;
        public int AGNKEFKEIKN;public float IKPHKDEOIGF;
        public EPKKBKAKNIP IPHCIFLEPML;public short LPEFMMIGMNB;public bool NHKCHAMMHNI,LOGJFDGHMJL;
    }
    public class HGLGCJPLLHH {public IList ICECFHAFBJC(){return null;}}
    public class Player : Component
    {
        public JNHPMNJDKEN AHIECPJOJOL;
        public bool IsClientBot;
        public string NickName {get {return "";}}
        public int CurHP {get {return 0;}}
        public int MaxHP {get {return 0;}}
        public bool IsDieing {get {return false;}}
        public bool IsLocalPlayer(){return false;}
        public bool IsLocalTeammate(bool b){return false;}
        public bool IsFiring(){return false;}
        public Transform RootTransform {get {return null;}}
        public Transform GetHeadTF(){return null;}
        public Collider HeadCollider {get {return null;}}
        public Vector3 AimStartPostion {get {return new Vector3();}}
        public void SetAimRotation(Quaternion q,bool b){}
    }
}
