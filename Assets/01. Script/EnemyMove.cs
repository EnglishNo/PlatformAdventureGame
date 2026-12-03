using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMove : MonoBehaviour
{
    Rigidbody2D rigid;
    Animator anim;
    SpriteRenderer SR;
    CapsuleCollider2D Bcollider;

    public int MoveSet;
    public int nextMove;
    int[] speed = new int[100];
    int speedIndex = 0;

    // 캐싱용 마스크 추가
    int platformMask;
    int gateMask;

    void Awake()
    {
        Bcollider = GetComponent<CapsuleCollider2D>();
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();

        platformMask = LayerMask.GetMask("Platform");
        gateMask = LayerMask.GetMask("Gate");

        for (int i = -MoveSet; i <= MoveSet; i++)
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
        rigid.linearVelocity = new Vector2(nextMove, rigid.linearVelocity.y);

        // Platform Check
        int tance;
        if (nextMove >= 1) tance = 1;
        else if (nextMove <= -1) tance = -1;
        else tance = 0;
        Vector2 frontVec = new Vector2(rigid.position.x + tance * 0.5f, rigid.position.y);

        Debug.DrawRay(frontVec, Vector3.down, new Color(0, 1, 0));

        RaycastHit2D rayHitPlatform = Physics2D.Raycast(frontVec, Vector3.down, 1.3f, platformMask);
        RaycastHit2D rayHitGate = Physics2D.Raycast(frontVec, Vector3.down, 1.3f, gateMask);

        if (rayHitPlatform.collider == null || rayHitGate.collider != null)
        {
            Turn();
        }
    }

    // 나머지 함수 그대로 유지
    void Think()
    {
        nextMove = speed[Random.Range(0, 3)];
        anim.SetInteger("WalkSpeed", nextMove);

        if (nextMove != 0)
            SR.flipX = nextMove >= 1;

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);
    }

    void Turn()
    {
        nextMove = -nextMove;
        SR.flipX = nextMove >= 1;
        CancelInvoke();

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);
    }

    void DeActive()
    {
        SR.flipY = false;
        Bcollider.enabled = true;
        SR.color = new Color(1, 1, 1, 1);
        gameObject.SetActive(false);
    }

    public void OnDamaged()
    {
        SR.color = new Color(1, 1, 1, 0.4f);
        SR.flipY = true;
        Bcollider.enabled = false;
        rigid.AddForce(Vector2.up * 3.3f, ForceMode2D.Impulse);
        Invoke("DeActive", 0.20f);
    }
}