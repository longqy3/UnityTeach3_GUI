using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson5 : MonoBehaviour
{
    public Rect drawRect;
    public Texture tex;
    // 主要是用ScaleToFit就行了,其他都会变形
    public ScaleMode scaleMode = ScaleMode.StretchToFill;
    // 是否透明
    public bool alpha = true;
    public float wh = 0;
    private void OnGUI()
    {
        #region 知识点一:图片绘制
        GUI.DrawTexture(drawRect, tex, scaleMode, alpha, wh);

        #endregion

        #region 知识点二:框绘制
        // 没什么用不写了
        #endregion
    }
}
