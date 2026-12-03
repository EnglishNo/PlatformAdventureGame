using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMove : MonoBehaviour
{
    [Header("Managers")]
    public GameManager gameManager;

    [Header("Player Settings")]
    public float maxSpeed;
    public float jumpPower;
    int jumpNumber = 1;

    Rigidbody2D rigid;
    SpriteRenderer spriteRenderer;
    Animator anim;
    CapsuleCollider2D Bcollider;
    AudioSource audioSource;

    [Header("AudioClips")]
    public AudioClip audioDie;
    public AudioClip audioItem;
    public AudioClip audioFinish;
    public AudioClip audioJump;
    public AudioClip audioDamaged;
    public AudioClip audioAttack;
    public AudioClip audioBounce;

    [Header("Flag Variables")]
    public bool isDamaged;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        Bcollider = GetComponent<CapsuleCollider2D>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // Player Active
        if (gameManager.health != 0)
        {
            //Jump
            if (Input.GetButtonDown("Jump") && jumpNumber == 1)
            {
                Sound("Jump");
                jumpNumber = 0;
                rigid.AddForce(Vector2.up * jumpPower, ForceMode2D.Impulse);
                anim.SetBool("isJumping", true);
            }

            //Stop Speed
            if (Input.GetButtonUp("Horizontal"))
            {
                rigid.linearVelocity = new Vector2(rigid.linearVelocity.normalized.x * 0.5f, rigid.linearVelocity.y);
            }

            //Direction Sprite
            if (Input.GetButton("Horizontal"))
                spriteRenderer.flipX = Input.GetAxisRaw("Horizontal") == -1;
        }

        // Animation
        if (Mathf.Abs(rigid.linearVelocity.x) < 0.3)
            anim.SetBool("isWalking", false);
        else
            anim.SetBool("isWalking", true);
    }

    void FixedUpdate() // Play Move And Jump Control
    {
        // Player Active
        if (gameManager.health != 0)
        {
            // Move Speed
            float h = Input.GetAxisRaw("Horizontal");
            rigid.AddForce(Vector2.right * h, ForceMode2D.Impulse);
        }

        // Max Speed
        if (rigid.linearVelocity.x > maxSpeed) // Right Max Speed
            rigid.linearVelocity = new Vector2(maxSpeed, rigid.linearVelocity.y); // Play Right Speed Control

        if (rigid.linearVelocity.x < maxSpeed * (-1)) // Left Max Speed
            rigid.linearVelocity = new Vector2(maxSpeed * (-1), rigid.linearVelocity.y); // Play Left Speed Control

        // Landing Platform
        if (rigid.linearVelocity.y <= 0)
        {
            float raydis = rigid.linearVelocity.x * 0.05f;
            Vector2 ray = new Vector2(rigid.position.x + raydis, rigid.position.y);
            Debug.DrawRay(ray, Vector3.down, new Color(0, 1, 0));
            RaycastHit2D rayHit = Physics2D.Raycast(ray, Vector3.down, 1, LayerMask.GetMask("Platform"));
            RaycastHit2D rayHitMoving = Physics2D.Raycast(ray, Vector3.down, 1, LayerMask.GetMask("Moving Platform"));
            RaycastHit2D rayHitGate = Physics2D.Raycast(ray, Vector3.down, 1, LayerMask.GetMask("Gate"));

            if (rayHit.collider != null || rayHitMoving.collider != null || rayHitGate.collider != null)
            {
                if (rayHit.distance < 0.7)
                {
                    anim.SetBool("isJumping", false);
                    jumpNumber = 1;
                }
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "Fake" || collision.gameObject.tag == "Fly"
            || collision.gameObject.tag == "UnDie" || collision.gameObject.tag == "Boss"
            || collision.gameObject.tag == "Jumping")
        {
            Sound("Damaged"); audioSource.Play();

            // Attack Enemy
            if (collision.gameObject.tag == "Enemy")
            {
                if (rigid.linearVelocity.y < 0 && transform.position.y > collision.transform.position.y)
                {
                    Sound("Attack");
                    OnAttack(collision.transform);
                }

                else
                    OnDamaged(collision.transform.position);
            }

            // Attack Fly Enemy
            else if (collision.gameObject.tag == "Fly")
            {
                if (rigid.linearVelocity.y <= 0 && transform.position.y > collision.transform.position.y)
                {
                    Sound("Attack");
                    OnAttack_Fly(collision.transform);
                }

                else
                    OnDamaged(collision.transform.position);
            }

            // Attack UnDie Enemy
            else if (collision.gameObject.tag == "UnDie")
            {

                if (rigid.linearVelocity.y < 0 && transform.position.y > collision.transform.position.y)
                {
                    Sound("Attack");
                    rigid.AddForce(Vector2.up * 8, ForceMode2D.Impulse);
                }
                else
                    OnDamaged(collision.transform.position);
            }

            // Attack Boss
            else if (collision.gameObject.tag == "Boss")
            {
                if (rigid.linearVelocity.y <= 0 && transform.position.y > collision.transform.position.y)
                {
                    Sound("Attack");
                    OnAttack_Boss(collision.transform);
                }

                else
                    OnDamaged(collision.transform.position);
            }
            // Attack Fly Enemy
            else if (collision.gameObject.tag == "Jumping")
            {
                if (rigid.linearVelocity.y <= 0 && transform.position.y > collision.transform.position.y)
                {
                    Sound("Attack");
                    OnAttack_Jumping(collision.transform);
                }

                else
                    OnDamaged(collision.transform.position);
            }

            if (collision.gameObject.tag == "Fake") OnDamaged(collision.transform.position);
        }

        if (collision.gameObject.tag == "Bounce")
        {
            jumpNumber = 0;
            anim.SetBool("isJumping", true);
            Sound("Bounce");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Item")
        {
            Sound("Item");

            // Point
            bool isBronze = collision.gameObject.name.Contains("Bronze");
            bool isSilver = collision.gameObject.name.Contains("Silver");
            bool isGold = collision.gameObject.name.Contains("Gold");

            if (isBronze) gameManager.stagePoint += 5;
            else if (isSilver) gameManager.stagePoint += 10;
            else if (isGold) gameManager.stagePoint += 15;

            // Deactive Item
            collision.gameObject.SetActive(false);
        }

        else if (collision.gameObject.tag == "Finish")
        {
            Sound("Finish");

            gameManager.Stages[gameManager.stageIndex].SetActive(false);
            gameManager.stageIndex++;
            if (gameManager.Stages.Length > gameManager.stageIndex)
            {
                transform.position = new Vector3(-3.5f, 0, 0);
                gameManager.Stages[gameManager.stageIndex].SetActive(true);
            }
            else
                gameManager.GameClearBtn();
        }
    }

    void OnDamaged(Vector2 targetPos)
    {
        if (isDamaged)
            return;

        isDamaged = true;

        //Health Dowm
        gameManager.HealthDown();

        // Change Layer (Immortal Active)
        gameObject.layer = 15;

        // View Alpha
        spriteRenderer.color = new Color(1, 1, 1, 0.4f);

        // Reaction Force
        int dirc = transform.position.x - targetPos.x > 0 ? 1 : -1;
        rigid.AddForce(new Vector2(dirc, 1) * 7, ForceMode2D.Impulse);

        // Animation
        anim.SetTrigger("isDamaged");

        if (gameManager.health >= 1)
            Invoke("OffDamaged", 1.5f);
    }

    void OnAttack(Transform enemy)
    {
        // Point
        gameManager.stagePoint += 5;

        // Reaction Force
        rigid.AddForce(Vector2.up * 8, ForceMode2D.Impulse);

        // Enemy
        EnemyMove enemyMove = enemy.GetComponent<EnemyMove>();
        enemyMove.OnDamaged();
    }

    void OnAttack_Fly(Transform enemy)
    {
        // Point
        gameManager.stagePoint += 10;

        // Reaction Force
        rigid.AddForce(Vector2.up * 5, ForceMode2D.Impulse);

        // Enemy
        EnemyFly enemyFly = enemy.GetComponent<EnemyFly>();
        enemyFly.OnDamaged();
    }

    void OnAttack_Boss(Transform enemy)
    {
        // Reaction Force
        rigid.AddForce(Vector2.up * 5, ForceMode2D.Impulse);

        // Enemy
        EnemyBoss enemyBoss = enemy.GetComponent<EnemyBoss>();
        enemyBoss.OnDamaged();
    }

    void OnAttack_Jumping(Transform enemy)
    {
        // Point
        gameManager.stagePoint += 10;

        // Reaction Force
        rigid.AddForce(Vector2.up * 5, ForceMode2D.Impulse);

        // Enemy
        EnemyJumping enemyJumping = enemy.GetComponent<EnemyJumping>();
        enemyJumping.OnDamaged();
    }

    void OffDamaged()
    {
        gameObject.layer = 14;
        spriteRenderer.color = new Color(1, 1, 1, 1);
        isDamaged = false;
    }

    public void OnDie()
    {
        Sound("Die");

        // Sprite Alpha
        spriteRenderer.color = new Color(1, 1, 1, 0.4f);

        // Sprite FlipY
        spriteRenderer.flipY = true;

        // Collider Disable
        Bcollider.enabled = false;

        // Die Effect Jump
        rigid.AddForce(Vector2.up * 5, ForceMode2D.Impulse);
    }

    public void VelocityZero()
    {
        rigid.linearVelocity = Vector2.zero;
    }

    public void Sound(string act)
    {
        switch (act)
        {
            case "Jump": audioSource.clip = audioJump; break;
            case "Attack": audioSource.clip = audioAttack; break;
            case "Damaged": audioSource.clip = audioDamaged; break;
            case "Item": audioSource.clip = audioItem; break;
            case "Die": audioSource.clip = audioDie; break;
            case "Finish": audioSource.clip = audioFinish; break;
            case "Bounce": audioSource.clip = audioBounce; break;
        }

        audioSource.Play();
    }

    public void ReCollider()
    {
        spriteRenderer.color = new Color(1, 1, 1, 1);
        spriteRenderer.flipY = false;
        Bcollider.enabled = true;
    }
}
