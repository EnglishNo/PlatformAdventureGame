using UnityEngine;
using System.Collections;

public class FlareDiano : EnemyBoss
{
    [Header("Raycast Scale")]
    public float RaycastScale;

    [Header("Meteors")]
    public GameObject[] Meteors;
    public Transform[] MeteorsPosition;

    [Header("Player Position")]
    public Transform targetPlayer;

    void Awake()
    {
        firstSpeed = speed;
        rigid = GetComponent<Rigidbody2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        SpeedFix(firstSpeed);
        Think();
    }

    void FixedUpdate()
    {
        // Move
        rigid.linearVelocity = new Vector2(speed, rigid.linearVelocity.y);

        // Platform Check
        float tance;
        if (speed >= 0.1) tance = 1 * RaycastScale;
        else if (speed <= -0.1) tance = -1 * RaycastScale;
        else tance = 0;
        Vector2 frontVec = new Vector2(rigid.position.x + tance * 0.5f, rigid.position.y);
        Debug.DrawRay(frontVec, Vector3.down * 5, new Color(0, 1, 0));
        RaycastHit2D rayHit = Physics2D.Raycast(frontVec, Vector3.down, 1.3f * 5, LayerMask.GetMask("Platform"));

        if (rayHit.collider == null)
        {
            Turn();
        }
    }
    void AnimEnemy()
    {
        // Sprite Animation
        if (speed > 0.1 || speed < -0.1)
            anim.SetInteger("WalkSpeed", 1);
        else
            anim.SetInteger("WalkSpeed", 0);

        // Flip Sprite
        if (speed != 0)
            spriteRenderer.flipX = speed >= 0.1;
    }
    void Think()
    {
        // Set Next Active
        speed = fixedSpeed[Random.Range(0, 3)];

        AnimEnemy();

        // Recursive
        float nextThinkTime = Random.Range(1.5f, 3.5f);
        Invoke("Think", nextThinkTime);
    }
    void Turn()
    {
        speed = -speed;
        spriteRenderer.flipX = speed >= 0.1;
        CancelInvoke();

        float nextThinkTime = Random.Range(2f, 5f);
        Invoke("Think", nextThinkTime);
    }

    // 공격 패턴 (Attack Pattern)
    // 돌진 공격 (Rush)
    public IEnumerator RushAttack()
    {
        if (gameObject.layer == 24)
        {
            // Stop Moving
            CancelInvoke();
            speed = 0;

            yield return new WaitForSeconds(1);

            SpeedFix(5);
            if(gameObject.transform.position.x >= targetPlayer.position.x)
            {
                speed = -5;
                AnimEnemy();
            }
            else
            {
                speed = 5;
                AnimEnemy();
            }

            yield return new WaitForSeconds(5);

            CancelInvoke();
            SpeedFix(firstSpeed);
            StopCoroutine(RushAttack());
            Think();
        }
        else
            StopCoroutine(RushAttack());
    }
    // 운석 공격 (Meteor)
    public IEnumerator MeteorAttack()
    {
        if (gameObject.layer == 24)
        {
            // Stop Moving
            CancelInvoke();
            speed = 0;

            yield return new WaitForSeconds(1);

            int[] number = new int[Meteors.Length];
            bool[] metorActing = new bool[Meteors.Length];
            for (int i = 0; i < Meteors.Length; i++)
            {
                Meteors[i].transform.position = MeteorsPosition[i].position;

                number[i] = Random.Range(0, 2);
                if (number[i] == 0)
                    metorActing[i] = true;
                else
                    metorActing[i] = false;

                if (!metorActing[0] && !metorActing[1] && !metorActing[2])
                    metorActing[Random.Range(0, 2)] = true;

                Meteors[i].SetActive(metorActing[i]);

                if (targetPlayer.transform.position.x >= transform.position.x)
                    Meteors[i].GetComponent<FallingMeteo>().moveSpeed = -Meteors[i].GetComponent<FallingMeteo>().moveSpeed;
            }

            yield return new WaitForSeconds(2.5f);

            CancelInvoke();
            for (int i = 0; i < Meteors.Length; i++)
            {
                Meteors[i].transform.position = MeteorsPosition[i].position;

                Meteors[i].SetActive(false);
                Meteors[i].GetComponent<FallingMeteo>().moveSpeed = Meteors[i].GetComponent<FallingMeteo>().orignSpeed;
            }
            StopCoroutine(MeteorAttack());
            Think();
        }
        else
            StopCoroutine(MeteorAttack());
    }
}
