using UnityEngine;

public class EnemyJumping : MonoBehaviour
{
    Rigidbody2D rigid;
    Animator anim;
    SpriteRenderer SR;
    CapsuleCollider2D Bcollider;

    float[] speed = new float[100];
    int speedIndex = 0;

    [Header("Enemy Moving Value")]
    public float MoveSet;
    public float nextMove;
    public float jumpPower;
    public bool isJump;

    static int platformMask;
    static int limitMask;
    static int gateMask;
    static int movingPlatformMask;

    void Awake()
    {
        Bcollider = GetComponent<CapsuleCollider2D>();
        rigid = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        SR = GetComponent<SpriteRenderer>();

        platformMask = LayerMask.GetMask("Platform");
        limitMask = LayerMask.GetMask("Limit");
        gateMask = LayerMask.GetMask("Gate");
        movingPlatformMask = LayerMask.GetMask("Moving Platform");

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
        rigid.linearVelocity = new Vector2(nextMove, rigid.linearVelocity.y);

        int tance;
        if (nextMove >= 0.1) tance = 1;
        else if (nextMove <= -0.1) tance = -1;
        else tance = 0;
        Vector2 turnVec = new Vector2(rigid.position.x + tance * 0.5f, rigid.position.y);

        RaycastHit2D turnRay = Physics2D.Raycast(turnVec, Vector3.down, 1.3f, platformMask);
        RaycastHit2D turnRayLimit = Physics2D.Raycast(turnVec, Vector3.down, 1.3f, limitMask);
        RaycastHit2D rayHitGate = Physics2D.Raycast(turnVec, Vector3.down, 1.3f, gateMask);

        if ((turnRay.collider == null && !isJump) || turnRayLimit.collider != null || rayHitGate.collider != null)
            Turn();

        if (rigid.linearVelocity.y <= 0 && isJump)
        {
            float raydis = rigid.linearVelocity.x * 0.05f;
            Vector2 jumpVec = new Vector2(rigid.position.x + raydis, rigid.position.y);

            RaycastHit2D jumpRay = Physics2D.Raycast(jumpVec, Vector3.down, 1, platformMask);
            RaycastHit2D jumpRayMoving = Physics2D.Raycast(jumpVec, Vector3.down, 1, movingPlatformMask);

            if (jumpRay.collider != null || jumpRayMoving.collider != null)
            {
                if (jumpRay.distance < 0.7)
                {
                    isJump = false;
                    anim.SetBool("isJump", false);
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "GameManager")
            gameObject.SetActive(false);
    }

    void Think()
    {
        nextMove = speed[Random.Range(0, 3)];

        if (nextMove != 0)
            anim.SetInteger("isWalk", 1);
        else
            anim.SetInteger("isWalk", 0);

        int jumpSet = Random.Range(0, 100);
        if (jumpSet < 20)
            Jump();
        else if (jumpSet < 40)
        {
            float jumpThinkTime = Random.Range(0, 2f);
            Invoke("Jump", jumpThinkTime);
        }
        else if (jumpSet < 50)
        {
            float jumpThinkTime = Random.Range(2f, 4f);
            Invoke("Jump", jumpThinkTime);
        }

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

    void Jump()
    {
        if (isJump)
            return;

        isJump = true;
        rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
        anim.SetBool("isJump", true);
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
        SR.color = new Color(1, 1, 1, 0.4f);
        SR.flipY = true;
        Bcollider.enabled = false;
        rigid.AddForce(Vector2.up * 5, ForceMode2D.Impulse);
        Invoke("DeActive", 0.35f);
    }
}