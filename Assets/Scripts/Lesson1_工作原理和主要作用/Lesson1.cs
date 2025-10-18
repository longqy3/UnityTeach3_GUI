using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson1 : MonoBehaviour
{
    #region 知识点一:GUI是什么
    // GUI全称:即使模式游戏用户交互界面(IMGUI)
    // 在Unity中简称为GUI
    // 是一个代码驱动的UI系统,是Unity最早提供的UI系统
    #endregion

    #region 知识点二:GUI的主要作用
    // 1.作为程序员的调试工具,创建游戏内调试工具
    // 2.为脚本组件创建自定义检视面板
    // 3.创建新的编辑器窗口和工具以拓展Unity本身(一般用作内置游戏工具)

    // 注意:不要用它为玩家制作UI功能
    #endregion

    #region 知识点三:GUI的工作原理
    // 在继承了MonoBehaviour的脚本中的特殊函数里
    // 提供了GUI的方法
    // 类似生命周期函数
    private void OnGUI()
    {
        // GUI逻辑
    }

    // 注意:
    // 1.它每帧都执行,相当于专门绘制GUI的函数
    // 2.一般只在其中执行GUI相关绘制和操作逻辑
    // 3.该函数是在 OnDisable之前,在LateUpdate后执行
    // 4.只要是继承了Mono的函数都可以调用这个函数

    #endregion
}
