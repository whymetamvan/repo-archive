using System;
using System.Collections;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool : Component
    {
        public static bool MzEsp=true,MzAim=true;
        public static int MzCount;
        public void OnGUI()
        {
            try{MzTick();}catch(Exception){}
        }
        static void MzTick()
        {
            if(Event.current!=null&&Event.current.type==EventType.MouseDown)
            {
                Vector2 mp=Event.current.mousePosition;
                if(mp.x<260&&mp.y<100)
                {
                    if(mp.y<50)MzEsp=!MzEsp;else MzAim=!MzAim;
                }
            }
            GUI.color=new Color(1,1,1,1);
            GUI.Label(new Rect(10,10,340,20),"TEST ESP/AIM "+(MzEsp?"ESP ON":"ESP OFF")+" / "+(MzAim?"AIM ON":"AIM OFF")+" players="+MzCount);
            var match=COW.GameFacade.CurrentMatch();if(match==null){MzCount=0;return;}
            IList players=match.ICECFHAFBJC();if(players==null){MzCount=0;return;}
            var local=COW.GameFacade.GetLocalPlayerOrObServer();
            var cam=Camera.main;if(cam==null)return;
            MzCount=players.Count;
            Player best=null;float bestDist=0;bool haveBest=false;Vector3 bestHead=new Vector3();
            for(int i=0;i<players.Count;i++)
            {
                Player p=players[i] as Player;if(p==null)continue;
                if(local!=null&&System.Object.ReferenceEquals(p,local))continue;
                try{
                    if(p.CurHP<=0||p.IsDieing)continue;
                    if(p.IsLocalTeammate(false))continue;
                    Transform headT=p.GetHeadTF(),rootT=p.RootTransform;if(headT==null||rootT==null)continue;
                    Vector3 head=headT.position,root=rootT.position;
                    Vector3 hs=cam.WorldToScreenPoint(head),rs=cam.WorldToScreenPoint(root);
                    if(hs.z<0||rs.z<0)continue;
                    float hx=hs.x,hy=Screen.height-hs.y,rx=rs.x,ry=Screen.height-rs.y;
                    float h=ry-hy;if(h<4)continue;
                    float w=h*0.45f,x=(hx+rx)*0.5f-w*0.5f,y=hy;
                    if(MzEsp)
                    {
                        MzBox(x,y,w,h);
                        GUI.Label(new Rect(x-30,y-16,200,16),p.NickName+" HP"+p.CurHP+"/"+p.MaxHP);
                    }
                    float dx=hx-Screen.width*0.5f,dy=hy-Screen.height*0.5f,d=dx*dx+dy*dy;
                    if(!haveBest||d<bestDist){bestDist=d;best=p;bestHead=head;haveBest=true;}
                }catch(Exception){}
            }
            if(MzAim&&best!=null&&local!=null&&local.IsFiring())
            {
                try{
                    Vector3 origin=local.AimStartPostion;
                    float dx=bestHead.x-origin.x,dy=bestHead.y-origin.y,dz=bestHead.z-origin.z;
                    float len2=dx*dx+dy*dy+dz*dz;
                    if(len2>0.0001f)
                    {
                        Vector3 dir=Vector3.Normalize(new Vector3(dx,dy,dz));
                        local.SetAimRotation(Quaternion.LookRotation(dir),true);
                        JNHPMNJDKEN info=local.AHIECPJOJOL;
                        if(info!=null)
                        {
                            info.GNJEAJLMLOD=best.gameObject;
                            info.FDLEJHEJIOO=best.HeadCollider;
                            info.IOOEGEGOKKM=bestHead;
                            info.FNGPECCEDNC=bestHead;
                            info.DMHAABEHJFF=dir;
                            info.DBLKHBPJNBJ=origin;
                            info.IDLCMKAOCBK=origin;
                            info.IPHCIFLEPML=EPKKBKAKNIP.Head;
                            info.NHKCHAMMHNI=false;
                            info.LOGJFDGHMJL=false;
                            info.LPEFMMIGMNB=0;
                        }
                    }
                }catch(Exception){}
            }
            if(best!=null)GUI.Label(new Rect(Screen.width*0.5f+12,Screen.height*0.5f-8,220,16),"AIM:"+best.NickName);
        }
        static void MzBox(float x,float y,float w,float h)
        {
            Texture tex=Texture2D.whiteTexture;if(tex==null)return;
            float t=2f;
            GUI.color=new Color(1,0.2f,0.2f,1);
            GUI.DrawTexture(new Rect(x,y,w,t),tex);
            GUI.DrawTexture(new Rect(x,y+h-t,w,t),tex);
            GUI.DrawTexture(new Rect(x,y,t,h),tex);
            GUI.DrawTexture(new Rect(x+w-t,y,t,h),tex);
            GUI.color=new Color(1,1,1,1);
        }
    }
}
