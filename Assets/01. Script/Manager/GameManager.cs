using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    AudioSource audioSource;

    [Header ("UI Numbers")]
    public int totalPoint;
    public int stagePoint;
    public int stageIndex;
    public int health;
    int HP;

    [Header("Player")]
    public PlayerMove player; // 플레이어 (Player)
    public GameObject PlayerObject;

    [Header("UI Objects")]
    public Image[] UIHealth; // 체력바 (HP UI)
    public Text UIPoint; // 점수판 (Score UI)
    public Text UIStage; // 스테이지 텍스트 (Stage UI)
    public Text[] UITotalPoint;

    [Header("Menu")]
    public GameObject gameMain;
    public GameObject stageChoice;
    public DrawingBook drawingBookMain;

    [Header("Drawing Book")]
    public GameObject monsterDrawingBook;
    public GameObject bossDrawingBook;
    public GameObject monsterDescImg;
    public Image EnemyImage;
    public Text EnemyName;
    public Text EnemyQuality;
    public Text EnemyDescText;
    public GameObject bossDescImg;
    public Image BossImage;
    public Text BossName;
    public Text BossQuality;
    public Text BossDescText;

    [Header("UI Stage Choice")]
    public GameObject[] stageList;

    [Header("Retry And Next Stage Button")]
    public GameObject retryBtn;
    public GameObject nextStageBtn;

    [Header("Audio")]
    public AudioClip Down; // 떨어져 체력이 깍일 때 발생하는 효과음

    [Header("Stages")]
    public GameObject[] Stages;

    [Header("Stage Number")]
    public int clearStageScore;
    public int allClear;

    [Header("etc.")]
    public bool isDrawingBook;
    public bool isSeeEnemy;

    void Start()
    {
        Application.targetFrameRate = 300;
    }

    void Awake()
    {
        Time.timeScale = 1;
        audioSource = GetComponent<AudioSource>();
        HP = health;

        // Save Clear Stage Number
        if (!PlayerPrefs.HasKey("AllClear"))
            PlayerPrefs.SetInt("AllClear", 0);

        if (PlayerPrefs.GetInt("AllClear") > 0)
            allClear = PlayerPrefs.GetInt("AllClear");

        Debug.Log(PlayerPrefs.GetInt("AllClear"));

        // Save Total Score Point
        if (!PlayerPrefs.HasKey("TotalScore"))
            PlayerPrefs.SetInt("TotalScore", 0);
        else
            totalPoint = PlayerPrefs.GetInt("TotalScore");
    }

    void Update()
    {
        if (clearStageScore > 0)
        {
            UIPoint.text = stagePoint.ToString();

            if (Stages.Length > stageIndex)
                UIStage.text = Stages[stageIndex].name;
            else
                UIStage.text = "Clear!";
        }

        if (isDrawingBook)
        {
            UITotalPoint[0].text = "Score : " + totalPoint.ToString();
            UITotalPoint[1].text = "Score : " + totalPoint.ToString();
        }
    }

    //게임 시작 버튼 누르면 스테이지 선택 화면으로 이동 (Game Main -> Stage Choice)
    public void GoToStageChoiceMain()
    {
        gameMain.SetActive(false);
        stageChoice.SetActive(true);
    }
    public void GoToDrawingBook()
    {
        isDrawingBook = true;
        gameMain.SetActive(false);
        monsterDrawingBook.SetActive(true);
    }

    //Exit 버튼 클릭 시 게임 종료 (Game Exit)
    public void GameExitButton()
    {
        Application.Quit();
    }
    // Stage(n) 버튼을 누르면 Stage(n) 스테이지 목록들을 볼 수 있음 (Stage Choice Main -> Stage(n) List)
    public void GoToStage(int index) // 0 - Stage1 / 1 - Stage2 / 2 - Stage3 / 3 - Stage4
    {
            stageChoice.SetActive(false);
            stageList[index].SetActive(true);
    }
    // 화살표 버튼 누르면 다시 게임 시작 창으로 ( 예) Stage Choice Main -> Game Main)
    public void ReturnGameMain()
    {
        if (isSeeEnemy)
            return;

        if (isDrawingBook)
        {
            isDrawingBook = false;
            monsterDrawingBook.SetActive(false);
        }
        else
            stageChoice.SetActive(false);

        gameMain.SetActive(true);
    }
    // Enemy Drawing Book <-> Boss Drawing Book
    public void BossList()
    {
        if (isSeeEnemy)
            return;

        if (monsterDrawingBook.activeSelf)
        {
            monsterDrawingBook.SetActive(false);
            bossDrawingBook.SetActive(true);
        }
        else
        {
            bossDrawingBook.SetActive(false);
            monsterDrawingBook.SetActive(true);
        }
    }
    // 적에 대한 정보를 출력할 때 사용 (Enemy Description)
    public void SeeEnemyDesc(int id)
    {
        EnemyDesc enemyDesc = drawingBookMain.GetData(id);

        isSeeEnemy = true;
        monsterDescImg.SetActive(true);
        EnemyImage.sprite = enemyDesc.EnemyImg;
        EnemyName.text = enemyDesc.enemyName;
        EnemyQuality.text = "특징 : " + enemyDesc.enemyQual;
        EnemyDescText.text = enemyDesc.EnemyDescstr;
    }
    public void BackEnemyDesc()
    {
        monsterDescImg.SetActive(false);
        isSeeEnemy = false;
    }

    // 보스 몬스터에 대한 정보를 출력할 때 사용 (Boss Description)
    public void SeeBossDesc(int id)
    {
        EnemyDesc bossDesc = drawingBookMain.GetData(id);

        isSeeEnemy = true;
        bossDescImg.SetActive(true);
        BossImage.sprite = bossDesc.EnemyImg;
        BossName.text = bossDesc.enemyName;
        BossQuality.text = "특징 : " + bossDesc.enemyQual;
        BossDescText.text = bossDesc.EnemyDescstr;
    }
    public void BackBossDesc()
    {
        bossDescImg.SetActive(false);
        isSeeEnemy = false;
    }

    // 스테이지 맵에 들어가는 버튼을 눌렸거나 재지작 버튼을 눌렸을 때, 다음 스테이지 버튼을 눌렸을 때
    public void StageBtn(int index) // 0, 5, 10, ... - Stage n-1 / 1, 6, 11, ... - Stage n-2 / .....
    {
        SceneManager.LoadScene(1 + index);
    }

    // 게임 플레이 창에서 Exit 버튼을 누르면 게임 메뉴 창으로 가는 함수 (Game Play -> Game Main)
    public void GamePlayExit()
    {
        SceneManager.LoadScene(0);
    }

    // 체력 감소 함수(HP)
    public void HealthDown()
    {
        UIHealth[health - 1].color = new Color(1, 0, 0, 0.4f);

        if (health > 1)
        {
            health--;
        }

        else
        {
            health--;
            player.OnDie();
            Stages[stageIndex].SetActive(false); // 스테이지 비활성화 (Stage Deactivation)
            retryBtn.SetActive(true); // 재시작 버튼 활성화 (Retry Button)
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // Sound
            audioSource.clip = Down;
            audioSource.Play();

            // Health Down
            HealthDown();

            // Player Reposition
            if (health >= 1) PlayerReposition();

            else if (health == 0)
            {
                player.OnDie();
                retryBtn.SetActive(true); // 재시작 버튼 활성화 (Retry Button)
            }
        }
    }

    // 게임 클리어 시 작동시킬 함수 (Game Clear)
    public void GameClearBtn() // 게임 클리어 했을 때 활성화
    {
        Time.timeScale = 0;

        // AllClear Stage
        if(PlayerPrefs.GetInt("AllClear") == 0 || clearStageScore > PlayerPrefs.GetInt("AllClear"))
            allClear++;
        PlayerPrefs.SetInt("AllClear", allClear);

        // Score Save
        if (PlayerPrefs.GetInt("TotalScore") < 1999999999)
        {
            totalPoint = PlayerPrefs.GetInt("TotalScore");
            totalPoint += stagePoint;
            stagePoint = 0;
            PlayerPrefs.SetInt("TotalScore", totalPoint);
        }

        if (PlayerPrefs.GetInt("TotalScore") >= 1999999999 || totalPoint >= 1999999999)
        {
            totalPoint = 1999999999;
            stagePoint = 0;
            PlayerPrefs.SetInt("TotalScore", 1999999999);
        }
            

        PlayerPrefs.Save();

        // Retry & NextStage Button
        retryBtn.SetActive(true); // 재시작 버튼 활성화 (Retry Button)
        nextStageBtn.SetActive(true); // 다음 스테이지 버튼 활성화 (Next Stage Button)
    }

    // etc
    void PlayerReposition()
    {
        player.transform.position = new Vector3(-3.5f, 0, 0);
        player.VelocityZero();
    }
    void RePlayer()
    {
        PlayerReposition();
        health = HP;

        for (int i = 0; i < health; i++)
        {
            UIHealth[i].color = new Color(255, 255, 255);
        }

        player.ReCollider();
    }
}
