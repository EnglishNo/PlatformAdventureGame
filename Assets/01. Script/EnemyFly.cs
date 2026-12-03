using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFly : MonoBehaviour
{
    Rigidbody2D rigid;
    Animator anim;
    SpriteRenderer SR;
    CapsuleCollider2D Bcollider;

    [Header("Move Speed")]
    public float MoveSet;
    public float nextMove;
    public float nextFly;

    float[] speed = new float[10];
    int speedIndex = 0;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();
        Bcollider = GetComponent<CapsuleCollider2D>();

        // 속도를 일정화하도록 하기 위해 (Regular velocity)
        for (float i = -MoveSet; i <= MoveSet; i += MoveSet)
        {
            if (i == MoveSet || i == -MoveSet || i == 0)
            {
                speed[speedIndex] = i;
                speedIndex++;
            }
        }

        Think();
    }

    void FixedUpdate()
    {
        // Move
        rigid.linearVelocity = new Vector2(nextMove, nextFly);
    }

    void Think()
    {
        // Set Next Active
        nextFly = Random.Range(-MoveSet, MoveSet + 1);
        nextMove = speed[Random.Range(0, 3)];

        // Animation
        if (nextMove == 0 && nextFly == 0)
            anim.SetInteger("Flying", 0);
        else
        {
            if ((nextMove != 0 && nextFly == 0) || (nextMove == 0 && nextFly != 0) || (nextMove != 0 && nextFly != 0))
                anim.SetInteger("Flying", 1);
        }


        // Flip Sprite
        if (nextMove != 0)
            SR.flipX = nextMove >= 0.1;

        // Recursive
        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);
    }

    void DeActive()
    {
        SR.flipY = false;
        gameObject.SetActive(false);
        Bcollider.enabled = true;
        SR.color = new Color(1, 1, 1, 1);
    }

    public void OnDamaged()
    {
        // Sprite Alpha
        SR.color = new Color(1, 1, 1, 0.4f);

        // Sprite FlipY
        SR.flipY = true;

        // Collider Disable
        Bcollider.enabled = false;

        // Die Effect Jump
        rigid.AddForce(Vector2.up * 5, ForceMode2D.Impulse);

        // Destory
        Invoke("DeActive", 0.35f);
    }
}
