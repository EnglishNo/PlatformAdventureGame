using UnityEngine;

public class PlayerPlatformMove : MonoBehaviour
{
    Rigidbody2D rigid;

    [Header("Settings")]
    public float time;
    public float speedX;
    public float speedY;

    [Header("Position")]
    public float firstPosX;
    public float firstPosY;

    GameObject sensingObj;
    int number;
    bool isMoving;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        firstPosX = gameObject.transform.position.x;
        firstPosY = gameObject.transform.position.y;

        number = 1;
    }

    void OnEnable()
    {
        rigid = GetComponent<Rigidbody2D>();
        firstPosX = gameObject.transform.position.x;
        firstPosY = gameObject.transform.position.y;

        number = 1;
    }

    void Update()
    {
        if ((rigid.linearVelocity == Vector2.zero && sensingObj != null) && isMoving)
            CancelInvoke();

        if ((rigid.linearVelocity == Vector2.zero && sensingObj == null) && isMoving)
        {
            Invoke("FirstPosition", 2f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        sensingObj = collision.gameObject;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if (sensingObj.tag != "Player")
            return;

        if (isMoving)
            return;

        Move();
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (sensingObj.tag != "Player")
            return;

        sensingObj = null;
    }

    void Move()
    {
        if (number != 0)
        {
            isMoving = true;
            rigid.linearVelocity = new Vector2(speedX, speedY);
            number--;

            Invoke("StopMoving", time);
        }
    }

    void StopMoving()
    {
        rigid.linearVelocity = Vector2.zero;
    }

    void FirstPosition()
    {
        isMoving = false;
        number = 1;

        gameObject.transform.position = new Vector3(firstPosX, firstPosY, 0);
        CancelInvoke();
    }
}