using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson8 : MonoBehaviour
{
    private Rect drawPos = new Rect(0,400,300,100);
    private void OnGUI()
    {
        #region 知识点一:窗口
        // 有一个窗口id,不能重复
        // 除了区分不同的窗口,还可以在同一个函数中根据不同id执行不同逻辑
        GUI.Window(0, new Rect(450, 200, 600, 700), DrawWindow, "测试窗口");
        #endregion

        #region 知识点二:模态窗口

        // 可以让其他控件不再有用
        // 相当于出现了该窗口时,它是在最上层的,其他内容都无法点击
        //GUI.ModalWindow(1, new Rect(0, 200, 300, 100), DrawWindow, "模态窗口");

        #endregion

        #region 知识点三:拖动窗口
        drawPos = GUI.Window(2, drawPos, DrawWindow, "拖动窗口");
        #endregion
    }

    private void DrawWindow(int i)
    {
        switch (i)
        {
            // 都是相对位置
            case 0:
                GUI.Button(new Rect(0, 20, 100, 50), "按钮");
                break;
            case 1:
                GUI.Button(new Rect(0, 20, 70, 50), "按钮");
                break;
            case 2:
                // 加了这个才能拖动
                // 参数决定了拖哪里才能动,无参就是整个窗口内随意位置都可以移动
                GUI.DragWindow();
                break;
        }
    }
}
