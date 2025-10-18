using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson3 : MonoBehaviour
{
    public bool isSel;

    public bool isSel2;
    public GUIStyle style;

    public int nowSelIndex = 1;
    private void OnGUI()
    {
        #region 知识点一:多选框
        // 普通样式
        isSel = GUI.Toggle(new Rect(0, 0, 500, 80), isSel, "按钮开关");

        // 自定义样式
        isSel2 = GUI.Toggle(new Rect(0, 150, 500, 80), isSel2, "音效开关", style);

        // 修改固定宽高 fixedWidth和fixedHeight
        // 修改从GUIStyle边缘到内容起始处的空间 padding
        #endregion

        #region 知识点二:单选框
        // 是基于多选框的
        if(GUI.Toggle(new Rect(500,0,70,20), nowSelIndex == 1, "选项一"))
        {
            nowSelIndex = 1;
        }
        if (GUI.Toggle(new Rect(500, 50, 70, 20), nowSelIndex == 2, "选项二"))
        {
            nowSelIndex = 2;
        }
        if (GUI.Toggle(new Rect(500, 100, 70, 20), nowSelIndex == 3, "选项三"))
        {
            nowSelIndex = 3;
        }

        #endregion
    }
}
