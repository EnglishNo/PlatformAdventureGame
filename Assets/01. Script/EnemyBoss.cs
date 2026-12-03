using UnityEngine;
using System.Collections;

public class EnemyBoss : MonoBehaviour
{
    [Header("Boss Statistics")]
    public int hp;
    public float speed;
    public float firstSpeed;
    public float offDamagedTime;
    public float[] fixedSpeed = new float[3];

    int speedIndex = 0;

    [Header("Boss Clear")]
    public GameObject destination;
    public AudioClip bossDieSound;

    [Header("Boss Object Component")]
    public Rigidbody2D rigid;
    public CapsuleCollider2D capsuleCollider;
    public SpriteRenderer spriteRenderer;
    public Animator anim;
    public AudioSource audioSource;

    // Boss Damanged
    public void OnDamaged()
    {
        hp--;

        if (hp != 0)
        {
            rigid.AddForce(new Vector2(0, 5), ForceMode2D.Impulse); // 피격 당할시 반발력
            anim.SetTrigger("Damaged");
            speed = 0; // 공격 당한 몹이 움직이지 않게 하기 위해 (no Moving)
            gameObject.layer = 25; // 피격 당한 상태의 보스 레이어는 25 (OnDamagedBoss Layer 25)
            spriteRenderer.color = new Color(1, 1, 1, 0.4f); // 이 때 오브젝트의 색깔을 연하게
            Invoke("OffDamaged", offDamagedTime); // n초 후에 다시 원래 상태로 (use offDamaged)
        }
        else
        {
            OnDie();
        }
    }
    // Boss Dead
    public void OnDie()
    {
        CancelInvoke();

        audioSource.Play(); // 보스 사망시 나오는 브금 (Boss Clear BGM)
        rigid.AddForce(new Vector2(0, 5) * 1.25f, ForceMode2D.Impulse);
        speed = 0;

        spriteRenderer.color = new Color(1, 1, 1, 0.4f);
        spriteRenderer.flipY = true; // y축 기준으로 상하반전
        capsuleCollider.enabled = false; // 콜라이더 비활성화 (Collider Deactivation)

        StartCoroutine(DestinationActivation()); // 2초 후에 목적지 오브젝트 등장
    }
    // Boss OffDamaged
    public void OffDamaged()
    {
        spriteRenderer.color = new Color(1, 1, 1, 1);
        gameObject.layer = 24; // 평소 상태의 보스 레이어는 24 (BossEnemy Layer 24)
        speed = firstSpeed; // 원래 속도로 (Moving Start)
    }
    // 목적지 활성화 및 보스 오브젝트 비활성화 (Destination Activation & Boss Deactivation)
    IEnumerator DestinationActivation()
    {
        yield return new WaitForSeconds(2); // wait 2 Seconds

        gameObject.SetActive(false); // 보스 오브젝트 비활성화
        destination.gameObject.SetActive(true);

        StopCoroutine(DestinationActivation());
    }

    // 몹의 속력을 일정화시킬 때 사용 (Fixed Speed)
    public void SpeedFix(float toFixSpeed)
    {
        for (float i = -toFixSpeed; i <= toFixSpeed; i += toFixSpeed)
        {
            if (i == toFixSpeed || i == -toFixSpeed || i == 0)
            {
                fixedSpeed[speedIndex] = i;
                speedIndex++;
            }
        }

        speedIndex = 0;
    }
}