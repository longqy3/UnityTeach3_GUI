using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BeginPanel : MonoBehaviour
{
    // 面板的显隐设置,方便所有脚本或对象都能快速调用
    // 相当于自动控制自己
    private static BeginPanel instance;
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


    public Rect labRect;
    public GUIContent labContent;
    public GUIStyle labStyle;

    public Rect btn1Rect;
    public Rect btn2Rect;
    public Rect btn3Rect;

    public GUIStyle btnStyle;

    public Rect bkRect;
    public Texture bkTex;



    private void Awake()
    {
        instance = this;
    }

    private void OnGUI()
    {
        GUI.DrawTexture(bkRect, bkTex);

        GUI.Label(labRect, labContent, labStyle);

        if(GUI.Button(btn1Rect, "开始游戏", btnStyle))
        {
            //SceneManager.LoadScene("GameScene");
            LoginPanel.ShowMe();
            HideMe();
        }
        if(GUI.Button(btn2Rect, "设置", btnStyle))
        {
            HideMe();
            SettingPanel.ShowMe();
        }
        if (GUI.Button(btn3Rect, "退出游戏", btnStyle))
        {
            HideMe();
            QuitTipPanel.ShowMe();
        }
    }
}
