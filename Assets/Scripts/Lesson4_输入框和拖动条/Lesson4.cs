using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lesson4 : MonoBehaviour
{
    private string inputString = "";
    private string inputPW = "";

    private float nowValue = 0;



    private void OnGUI()
    {
        #region 知识点一:输入框
        // 普通输入
        // 最后一个是最大长度
        inputString = GUI.TextField(new Rect(0, 0, 100, 20), inputString, 5);

        // 密码输入
        inputPW = GUI.PasswordField(new Rect(0, 80, 100, 20), inputPW, '*');

        #endregion

        #region 知识点二:拖动条
        // 水平拖动条
        nowValue = GUI.HorizontalSlider(new Rect(0, 200, 100, 20), nowValue, 0, 1);

        // 竖直拖动条
        nowValue = GUI.VerticalSlider(new Rect(200, 200, 100, 20), nowValue, 0, 1);
        #endregion
    }



}
