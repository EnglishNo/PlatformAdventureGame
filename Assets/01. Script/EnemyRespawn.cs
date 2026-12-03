using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRespawn : MonoBehaviour
{
    public GameObject[] Enemys;

    public EnemyMove[] EnemyCode;
    public EnemyFly[] FlyCode;

    public float[] enemyX;
    public float[] enemyY;

    int number = 1;
    public void PositionSet()
    {
        if (number == 1)
        {
            for (int i = 0; i <= Enemys.Length - 1; i++)
            {
                enemyX[i] = Enemys[i].transform.position.x;
                enemyY[i] = Enemys[i].transform.position.y;
            }

            number--;
        }
    }

    public void Respawn()
    {
        // 몹을 다시 활성화시키는 코드
        for (int i = 0; i <= Enemys.Length - 1; i++)
        {
            Enemys[i].SetActive(true);
        }

        // 몹들을 제자리로 돌리는 코드
        for (int i = 0; i <= Enemys.Length - 1; i++)
        {
            Enemys[i].transform.position = new Vector3(enemyX[i], enemyY[i], 0);
        }
    }
}
