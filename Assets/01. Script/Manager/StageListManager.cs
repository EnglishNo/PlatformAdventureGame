using UnityEngine;

public class StageListManager : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject[] StageList;
    public GameObject[] nextStageListBtn;

    void Update()
    {
        // StageChoice 2 Bottom
        if (gameManager.allClear < 20)
            nextStageListBtn[0].SetActive(false);
        else
            nextStageListBtn[0].SetActive(true);
    }

    public void NextStageMain(int index)
    {
        StageList[index].SetActive(false);
        StageList[index + 1].SetActive(true);
    }
    public void BackStageMain(int index)
    {
        StageList[index].SetActive(false);
        StageList[index - 1].SetActive(true);
    }
}
