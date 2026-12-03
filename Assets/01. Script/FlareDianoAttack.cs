using UnityEngine;
using System.Collections;

public class FlareDianoAttack : MonoBehaviour
{
    FlareDiano flareDiano;
    int[] attackIndex = new int[100];
    bool attacking = false;

    void Awake()
    {
        flareDiano = GetComponentInParent<FlareDiano>();

        for (int i = 0; i < attackIndex.Length; i++)
            attackIndex[i] = i;
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player" && flareDiano.gameObject.layer == 24)
        {
            if (!attacking)
            {
                int index = attackIndex[Random.Range(0, 100)];
                StartCoroutine(AttackingEnemy());

                if (index % 2 == 0)
                    StartCoroutine(flareDiano.RushAttack());
                else if (index % 2 == 1)
                    StartCoroutine(flareDiano.MeteorAttack());
            }

        }
    }
    // 공격 중일 때에는 다른 공격을 사용하지 않거나 연속으로 사용하지 않도록 하기 위해 (No Other Attack, No Continual Attack)
    IEnumerator AttackingEnemy()
    {
        attacking = true;

        yield return new WaitForSeconds(10);

        attacking = false;
        StopCoroutine(AttackingEnemy());
    }
}
