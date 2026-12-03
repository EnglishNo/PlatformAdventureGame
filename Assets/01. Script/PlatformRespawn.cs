using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformRespawn : MonoBehaviour
{
    public PlatformMove[] PlatformCode;
    public GameObject[] MovingPlatforms;

    public float[] platformX;
    public float[] platformY;

    int number = 1;

    public void SetPlatform()
    {
        for (int i = 0; i <= MovingPlatforms.Length - 1; i++)
        {
            if(number == 1)
            {
                platformX[i] = MovingPlatforms[i].transform.position.x;
                platformY[i] = MovingPlatforms[i].transform.position.y;
            }
        }

        number--;
    }

    public void ResetCondition()
    {
        for (int i = 0; i <= MovingPlatforms.Length - 1; i++)
        {
            MovingPlatforms[i].transform.position = new Vector3(platformX[i], platformY[i], 0);
        }

        for (int i = 0; i <= PlatformCode.Length - 1; i++)
        {
            PlatformCode[i].ResetMove();
        }
    }
}
