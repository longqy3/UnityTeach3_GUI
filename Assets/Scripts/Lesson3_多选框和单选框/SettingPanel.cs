using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingPanel : MonoBehaviour
{
    // 面板的显隐设置,方便所有脚本或对象都能快速调用
    private static SettingPanel instance;
    public static void ShowMe()
    {
        if(instance != null)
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


    public Rect rectMusic;
    public Rect rectSound;

    public bool selMusic = true;
    public bool selSound = true;

    public GUIStyle style;

    public Rect rectBtn;
    public GUIStyle btnStyle;

    private float musicValue = 1;
    public Rect musicPos;

    private float soundValue = 1;
    public Rect soundPos;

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
        selMusic = GUI.Toggle(rectMusic, selMusic, "音乐开关", style);
        selSound = GUI.Toggle(rectSound, selSound, "音效开关", style);
        musicValue = GUI.HorizontalSlider(musicPos, musicValue, 0, 1);
        soundValue = GUI.HorizontalSlider(soundPos, soundValue, 0, 1);

        if(GUI.Button(rectBtn,"", btnStyle))
        {
            // 关闭设置界面的按钮
            HideMe();
            BeginPanel.ShowMe();
        }
    }
}

// 总结
//  1.要完成面板之间 相互控制显示 3种方法
//    第一种:都写在同一个OnGUI中,通过bool标识去控制显隐
//    第二种:挂载在同一个对象上,通过控制脚本的失活激活 enbale去控制代码是否执行
//    第三种:挂载在不同对象上,通过控制对象的 失活激活 来达到面板的显隐

//  2.关键的  如何在多个面板之间相互调用显隐,我们是通过静态变量和方法的形式来实现
//  但要注意要写在Awake中初始化变量,且选择控制失活
//  未启动时所有对象都要激活