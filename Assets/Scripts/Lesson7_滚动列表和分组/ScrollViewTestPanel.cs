using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollViewTestPanel : MonoBehaviour
{
    public Rect svPos;
    public Rect showPos;
    public Vector2 v;

    public string[] sts;
    private void OnGUI()
    {
        showPos.height = sts.Length * 30;
        v = GUI.BeginScrollView(svPos,v,showPos);
        for(int i = 0; i < sts.Length; i++)
        {
            GUI.Label(new Rect(0,i*30,50,30),sts[i]);
        }

        GUI.EndScrollView();
    }
}
