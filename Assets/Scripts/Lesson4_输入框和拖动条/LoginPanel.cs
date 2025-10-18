using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoginPanel : MonoBehaviour
{
    // 面板的显隐设置,方便所有脚本或对象都能快速调用
    private static LoginPanel instance;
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


    // 两个按钮
    public Rect btn1Pos;
    public Rect btn2Pos;
    // 两个文本
    public Rect lab3Pos;
    public Rect lab4Pos;
    // 两个输入
    public Rect lab1Pos;
    public Rect lab2Pos;
    private string inputName;
    private string inputPW;

    public Rect bkRect;
    public Texture bkTex;

    private void Awake()
    {
        instance = this;
        HideMe();
    }

    private void OnGUI()
    {
        GUI.DrawTexture(bkRect, bkTex);

        if (GUI.Button(btn1Pos, "登录"))
        {
            if(inputPW =="8888" && inputName == "admin")
            {
                SceneManager.LoadScene("GameScene");
            }
            else
            {
                Debug.Log("账户错误");
            }
        }
        if (GUI.Button(btn2Pos, "返回"))
        {
            LoginPanel.HideMe();
            BeginPanel.ShowMe();
        }
        GUI.Label(lab3Pos, "用户名");
        GUI.Label(lab4Pos, "密码");
        inputName = GUI.TextField(lab1Pos,inputName);
        inputPW = GUI.TextField(lab2Pos, inputPW);
    }
}
