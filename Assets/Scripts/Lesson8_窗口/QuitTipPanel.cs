using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuitTipPanel : MonoBehaviour
{
    // 面板的显隐设置,方便所有脚本或对象都能快速调用
    // 相当于自动控制自己
    private static QuitTipPanel instance;
    public static void ShowMe()
    {
        if (instance != null)
        {
            instance.gameObject.SetActive(true);
        }
    }

    public static void HideMe()
    {
        if (instance != null)
        {
            instance.gameObject.SetActive(false);
        }
    }


    public Rect winPos;
    public Rect labPos;

    public Rect btn1Pos;
    public Rect btn2Pos;

    private void Awake()
    {
        instance = this;
        HideMe();
    }

    private void OnGUI()
    {
        GUI.ModalWindow(1, winPos, DrawWindow, "提示");
    }

    private void DrawWindow(int i)
    {
        GUI.Label(labPos, "是否退出?");

        if (GUI.Button(btn1Pos, "退出"))
        {
            Application.Quit();
        }

        if (GUI.Button(btn2Pos, "取消"))
        {
            HideMe();
            BeginPanel.ShowMe();
        }
    }
}
