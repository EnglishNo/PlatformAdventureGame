using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DrawingBook : MonoBehaviour
{
    [Header ("Game Manager")]
    public GameManager gameManager;

    [Header("UIs")]
    public GameObject drawingBookBtn;
    public GameObject bossDrawingBookBtn;
    public GameObject[] enemyBtns;
    public Sprite[] EnemyImgList;

    Dictionary<int, EnemyDesc> enemyData;

    void Awake()
    {
        enemyData = new Dictionary<int, EnemyDesc>();

        GenerateData();
    }

    void Update()
    {
        if(gameManager.allClear >= 1 && gameManager.totalPoint >= 1000)
        {
            drawingBookBtn.SetActive(true);
            enemyBtns[0].SetActive(true);
        }

        if (gameManager.allClear >= 6 && gameManager.totalPoint >= 5000)
            enemyBtns[1].SetActive(true);

        if (gameManager.allClear >= 7 && gameManager.totalPoint >= 6000)
            enemyBtns[2].SetActive(true);

        if (gameManager.allClear >= 11)
        {
            if(gameManager.totalPoint >= 10000)
                enemyBtns[3].SetActive(true);
            if (gameManager.totalPoint >= 15000)
                enemyBtns[4].SetActive(true);
        }

        if(gameManager.allClear >= 16 && gameManager.totalPoint >= 30000)
        {
            enemyBtns[5].SetActive(true);
        }

        if (gameManager.allClear >= 20 && gameManager.totalPoint >= 50000)
        {
            bossDrawingBookBtn.SetActive(true);
            enemyBtns[6].SetActive(true);
        }

        if (gameManager.allClear >= 21 && gameManager.totalPoint >= 60000)
        {
            enemyBtns[7].SetActive(true);
        }

        if (gameManager.allClear >= 22)
        {
            if (gameManager.totalPoint >= 65000)
                enemyBtns[8].SetActive(true);
            if (gameManager.totalPoint >= 70000)
                enemyBtns[9].SetActive(true);
        }
    }

    void GenerateData()
    {
        // 1.Diano
        enemyData.Add(1, new EnemyDesc());
        enemyData[1].EnemyImg = EnemyImgList[0];
        enemyData[1].enemyName = "디아노";
        enemyData[1].enemyQual = "일반";
        enemyData[1].EnemyDescstr = "길 가다보면 늘 보이는 생명체.\n" +
            "아무런 특징이 없지만 적응력이 강해 낯선 환경에 살게 되더라도 금방 진화하면서 살아간다.\n" +
            "장수한 어떤 개체는 오랜 세월동안 진화하면서 여러 유전자를 얻게 되어 강한 힘을 얻었다고 한다.";

        // 2.Cloud Spirit
        enemyData.Add(2, new EnemyDesc());
        enemyData[2].EnemyImg = EnemyImgList[1];
        enemyData[2].enemyName = "구름 정령";
        enemyData[2].enemyQual = "비행";
        enemyData[2].EnemyDescstr = "해발고도 8000m 이상 올라가면 보이는 생명체.\n" +
            "몸무게가 매우 가벼워 비행에 매우 적합한 특징을 가졌으나, 해발고도가 낮은 곳으로 가게 되면 몸이 찌부러질 정도로 허약하다.\n" +
            "그 대신 내열성이 강해 마찰열에 면역이 있다.";

        // 3.Small Sky Diano
        enemyData.Add(3, new EnemyDesc());
        enemyData[3].EnemyImg = EnemyImgList[2];
        enemyData[3].enemyName = "작은 하늘 디아노";
        enemyData[3].enemyQual = "일반";
        enemyData[3].EnemyDescstr = "높은 해발고도에 살게 되면서 적응하게 된 디아노.\n" +
            "낙하날 때 충격을 덜 받기 위해 몸무게가 몸 크기가 줄어들었으며, 바람에 쉽게 날아가게 되었다.\n" +
            "바람에 쉽게 날아가게 된 덕분에 이동속도가 빨라지기도 했다.";
        
        // 4.UF-M
        enemyData.Add(4, new EnemyDesc());
        enemyData[4].EnemyImg = EnemyImgList[3];
        enemyData[4].enemyName = "UF-M";
        enemyData[4].enemyQual = "비행";
        enemyData[4].EnemyDescstr = "UF-M, UFO-Monster의 약자.....\n" +
            "위에서 내려주신 임무를 수행하기 위해 지구 근처를 떠도는 중-\n" +
            "삐삑- 지구 생명체 발견. 위에서 보고 중-";

        // 5.Metoo Diano
        enemyData.Add(5, new EnemyDesc());
        enemyData[5].EnemyImg = EnemyImgList[4];
        enemyData[5].enemyName = "운석 디아노";
        enemyData[5].enemyQual = "불사";
        enemyData[5].EnemyDescstr = "우주에 있는 운석의 환경에 적응한 디아노.\n" +
            "운석에 있는 성분을 흡수한 덕분에 높은 경도를 가지게 되어 어떤 공격에도 통하지 않게 되었다.\n" +
            "하지만 너무 경도가 높아지면서 몸무게도 늘어나게 되어 이동속도가 느려졌다.";

        // 6.F-UF-M
        enemyData.Add(6, new EnemyDesc());
        enemyData[6].EnemyImg = EnemyImgList[5];
        enemyData[6].enemyName = "F-UF-M";
        enemyData[6].enemyQual = "불사, 비행";
        enemyData[6].EnemyDescstr = "비상- 비상- 오류로 태양으로 목적지 설정.\n" +
            "현재 강렬한 열로 인해 몸체가 녹아내리는 중. 삐삑-\n" +
            "비상 기능으로 몸체에 타오르고 있는 불을 몸체로 대신 삼겠다. 삐삑-";

        // 7.Flare Diano
        enemyData.Add(7, new EnemyDesc());
        enemyData[7].EnemyImg = EnemyImgList[6];
        enemyData[7].enemyName = "플레어 디아노";
        enemyData[7].enemyQual = "강적";
        enemyData[7].EnemyDescstr = "태양 깊은 곳에 존재한다고 전해진 생명체.\n" +
            "과학기술의 한계로 태양 깊숙이 탐사하기 힘들어 도시전설로만 남겨진 디아노.\n" +
            "오랫동안 태양 깊은 곳에 살아간 덕분에 일반 생명체가 가질 수 있는 그 이상의 힘을 가지게 되었다.";

        // 8.Rock Diano
        enemyData.Add(8, new EnemyDesc());
        enemyData[8].EnemyImg = EnemyImgList[7];
        enemyData[8].enemyName = "암석 디아노";
        enemyData[8].enemyQual = "불사";
        enemyData[8].EnemyDescstr = "주로 동굴이나 지하에 서식하는 디아노 아종.\n" +
            "암석들로 가득한 지하에 서식한 결과로 돌 같은 신체로 진화되었다고 한다.\n" +
            "운석 디아노보단 덜 단단하지만, 그 덕에 무게가 덜 나가면서 그나마 빠르다고 한다.";

        // 9.Spidme
        enemyData.Add(9, new EnemyDesc());
        enemyData[9].EnemyImg = EnemyImgList[8];
        enemyData[9].enemyName = "스파미";
        enemyData[9].enemyQual = "점핑";
        enemyData[9].EnemyDescstr = "주로 동굴 같이 어두운 곳에서 서식한다는 거미 몬스터.\n" +
            "점프에 능숙하다고 하며, 몸체가 작은 덕분에 이동속도가 빠르다고 한다.\n" +
            "몸 색깔 때문에 독이 있다는 생각이 들지만, 이외로 독이 없다고 한다.";

        // 10.Itsbat
        enemyData.Add(10, new EnemyDesc());
        enemyData[10].EnemyImg = EnemyImgList[9];
        enemyData[10].enemyName = "박쥐지";
        enemyData[10].enemyQual = "비행";
        enemyData[10].EnemyDescstr = "주로 어둡고 습한 동굴 속에 서식하는 박쥐 몬스터.\n" +
            "구름 정령과 비슷한 외형이라 구름 정령의 아종으로 보이지만, 별개의 종이라고 한다.\n" +
            "좁은 동굴 속에 서식하는 데에도 불구하고 날개가 잘 발달되어 있어 비행 속도가 빠르다고 한다.";
    }

    public EnemyDesc GetData(int id)
    {
        return enemyData[id];
    }
}
