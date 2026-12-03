using UnityEngine;

public class UnDieEnemy : MonoBehaviour
{
    Rigidbody2D rigid;
    Animator anim;
    SpriteRenderer SR;
    CapsuleCollider2D Bcollider;

    public float MoveSet;
    public float nextMove;
    float[] speed = new float[100];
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
        rigid.linearVelocity = new Vector2(nextMove, rigid.linearVelocity.y);

        // Platform Check
        int tance;
        if (nextMove >= 0.1) tance = 1;
        else if (nextMove <= -0.1) tance = -1;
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

    // 나머지 Think, Turn 함수는 그대로 유지
    void Think()
    {
        nextMove = speed[Random.Range(0, 3)];

        if (nextMove != 0)
            anim.SetInteger("WalkStop", 1);
        else
            anim.SetInteger("WalkStop", 0);

        if (nextMove != 0)
            SR.flipX = nextMove >= 0.1;

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);
    }

    void Turn()
    {
        nextMove = -nextMove;
        SR.flipX = nextMove >= 0.1;
        CancelInvoke();

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);
    }
}