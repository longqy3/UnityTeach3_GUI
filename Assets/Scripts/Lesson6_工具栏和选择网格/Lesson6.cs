using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson6 : MonoBehaviour
{
    private int toolbarIndex = 0;
    private string[] toolbarValue = { "选项一", "选项二", "选项三" };

    private int selGridIndex = 0;
    private void OnGUI()
    {
        #region 知识点一:工具栏
        toolbarIndex = GUI.Toolbar(new Rect(0,0,200,40), toolbarIndex, toolbarValue);
        // 工具栏可以帮助我们根据不同的返回索引,来处理不同逻辑
        switch (toolbarIndex)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                break;
        }

        #endregion



        #region 知识点二:选择网格
        // 跟工具栏很像
        // xCount表示水平方向最多可以有多少个按钮
        selGridIndex = GUI.SelectionGrid(new Rect(0, 100, 200, 40), selGridIndex, toolbarValue, 3);
        #endregion
    }
}
