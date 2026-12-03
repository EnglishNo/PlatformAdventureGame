using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformMove : MonoBehaviour
{
    Rigidbody2D rigid;

    [Header("Time Setting")]
    public float time;

    [Header("Speed Settings")]
    public float speedX;
    public float speedY;

    [Header("Moving Speed")]
    public float movingSpeedX;
    public float movingSpeedY;

    int number = 1;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();

        if (number == 1)
        {
            PlatformPattern();
            number--;
        }
    }

    void PlatformPattern()
    {
        movingSpeedX = speedX;
        movingSpeedY = speedY;

        Invoke("Move", 0);
    }

    void Move()
    {
        rigid.linearVelocity = new Vector2(movingSpeedX, movingSpeedY);

        movingSpeedX = -movingSpeedX;
        movingSpeedY = -movingSpeedY;

        Invoke("Move", time);
    }

    public void ResetMove()
    {
        CancelInvoke();

        PlatformPattern();
    }
}
