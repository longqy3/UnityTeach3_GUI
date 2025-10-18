using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson7 : MonoBehaviour
{
    public Rect groupRect;

    public Rect scPos;
    public Rect showPos;
    private Vector2 nowPos;

    private string[] str = { "123", "345", "还有好多", "很多的插件" };
    private void OnGUI()
    {
        #region 知识点一:分组
        // 用于批量控制控件位置
        // 可以理解为 包裹着的控件加了一个父对象
        // 可以通过控制分组来控制包裹控件的位置
        // 是一对方法出现的
        // 里面的控件位置都是基于父对象的
        // 有点像前端的div盒子
        GUI.BeginGroup(groupRect);
        GUI.Button(new Rect(0, 0, 100, 40), "测试按钮");
        GUI.EndGroup();
        #endregion

        #region 知识点二:滚动列表
        nowPos = GUI.BeginScrollView(scPos, nowPos, showPos);
        GUI.Toolbar(new Rect(0, 60, 200, 100), 0, str);
        GUI.Toolbar(new Rect(0, 120, 200, 100), 0, str);
        GUI.Toolbar(new Rect(0, 180, 200, 100), 0, str);
        GUI.Toolbar(new Rect(0, 240, 200, 100), 0, str);
        GUI.EndScrollView();
        #endregion
    }
}
