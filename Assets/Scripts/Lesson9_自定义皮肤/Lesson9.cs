using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson9 : MonoBehaviour
{
    private void OnGUI()
    {
        #region 知识点一:全局颜色

        // 全局颜色
        // GUI.color = Color.Red

        // 文本着色颜色
        GUI.contentColor = Color.white;

        // 背景颜色 会和全局颜色相乘处理,也就是叠加
        GUI.backgroundColor = Color.white;

        #endregion

        #region 整体皮肤样式

        GUI.skin = null;
        #endregion
    }
}
