using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonCondition : MonoBehaviour
{
    Button button;

    [Header("Managers")]
    public GameManager gameManager;
    public StageListManager stageListManager;

    [Header("Button Condition")]
    public int stageCondition; // Button Condioion at Stage List

    ColorBlock buttonCol;

    void Awake()
    {
        button = GetComponent<Button>();
        buttonCol = button.colors;
    }

    void FixedUpdate() 
    {
        if (gameManager.allClear >= stageCondition)
        {
            button.interactable = true;
            buttonCol.normalColor = new Color(1, 1, 1, 1);
            buttonCol.highlightedColor = new Color(1, 1, 1, 1);
            buttonCol.pressedColor = new Color(0.95f, 0.95f, 0.95f, 1);
            buttonCol.selectedColor = new Color(1, 1, 1, 1);
            buttonCol.disabledColor = new Color(0.95f, 0.95f, 0.95f, 1);
        }
        else
        {
            button.interactable = false;
            buttonCol.normalColor = new Color(0.8f, 0.8f, 0.8f, 1);
            buttonCol.highlightedColor = new Color(0.8f, 0.8f, 0.8f, 1);
            buttonCol.pressedColor = new Color(0.65f, 0.65f, 0.65f, 1);
            buttonCol.selectedColor = new Color(0.8f, 0.8f, 0.8f, 1);
            buttonCol.disabledColor = new Color(0.65f, 0.65f, 0.65f, 1);
        }

        button.colors = buttonCol;
    }

    // Stage List 창에서 화살표 버튼 누르면 스테이지 선택 화면으로 이동 (Stage List -> Stage Choice)
    public void BackStageList(int index)
    {
        gameManager.stageList[index].gameObject.SetActive(false);
        gameManager.stageChoice.SetActive(true);
    }
}