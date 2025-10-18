using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson2 : MonoBehaviour
{
    public Texture tex;
    public Rect rect;
    public Rect rect1;
    public GUIContent content;
    public GUIStyle style;

    public Rect btnRect;
    public GUIStyle btnStyle;
    public GUIContent btnConten;

    private void OnGUI()
    {
        #region 知识点一:GUI控件绘制的共同点
        // 1.它们都是GUI公共类中提供的静态函数式,直接调用
        // 2.它们的参数都大同小异
        //      位置参数:Rect参数, x y位置 w h尺寸
        //      显示文本:string参数
        //      图片信息:Texture参数
        //      综合信息:GUIContent参数
        //      自定义样式:GUIStyle参数
        // 3.每一种控件都有重载,就是不同参数的排列组合  
        // 4.必备的参数内容是:位置信息和显示信息
        #endregion

        #region 知识点二:文本控件
        // 基本使用
        GUI.Label(new Rect(0, 0, 500, 400), "这是新的知识点",style);
        GUI.Label(rect, tex);
         
        // 综合使用
        GUI.Label(rect1, content);
        // 鼠标放上去后可以显示目标的tooltip信息,没什么用
        Debug.Log(GUI.tooltip);

        // 自定义样式
        // 就是在后面多加个GUIStyle类型参数
        #endregion

        #region 知识点三:按钮控件
        // 返回bool类型,所以可以直接if
        if(GUI.Button(btnRect, btnConten, btnStyle))
        {
            // 处理逻辑
            Debug.Log("按钮被点击");
        }
        // 这是长按的,上面的抬起才true
        if (GUI.RepeatButton(btnRect, btnConten, btnStyle))
        {
            // 处理逻辑
            Debug.Log("按钮被点击");
        }
        #endregion
    }
}
