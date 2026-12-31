using System;
using UnityEngine;
namespace COW.GamePlay
{
    public partial class SceneEditBoxSelectTool : Component
    {
        public static int MzFrame;
        public static GUIStyle MzStyle;
        public void OnGUI()
        {
            try{
                MzFrame++;
                if(MzStyle==null){
                    MzStyle=new GUIStyle();
                    MzStyle.fontSize=22;
                    MzStyle.alignment=TextAnchor.MiddleCenter;
                    MzStyle.normal.textColor=new Color(1,1,1,1);
                }
                GUI.color=new Color(1,0,0,1);
                GUI.DrawTexture(new Rect(Screen.width*0.5f-120,Screen.height*0.3f,240,44),Texture2D.whiteTexture);
                GUI.color=new Color(1,1,1,1);
                GUI.Label(new Rect(Screen.width*0.5f-200,Screen.height*0.3f,400,44),"TEST v5 OK frame="+MzFrame,MzStyle);
                GUI.Label(new Rect(10,10,300,24),"TEST v5 frames="+MzFrame,MzStyle);
            }catch(Exception){
                try{GUI.Label(new Rect(10,40,300,24),"TEST v5 ERR",MzStyle);}catch(Exception){}
            }
        }
    }
}
