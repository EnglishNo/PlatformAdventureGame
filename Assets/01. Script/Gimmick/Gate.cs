using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    public GameObject[] keys;
    int keyNumber = 0;

    void FixedUpdate()
    {
        if (!keys[keyNumber].activeSelf)
            keyNumber++;

        if (keyNumber == keys.Length)
            gameObject.SetActive(false);
    }
}
