using UnityEngine;

public class Fire : MonoBehaviour
{
    [Header("Fire Sprite")]
    public GameObject fire_Off;
    public GameObject fire_On;

    [Header("Times")]
    public float onTime; // n초 동안 불 켜진 상태 유지
    public float offTime; // n초 동안 불 꺼진 상태 유지

    void Awake()
    {
        // Default Setting
        fire_Off.SetActive(true);
        fire_On.SetActive(false);

        Invoke("FireChange", offTime);
    }

    void FireChange()
    {
        if(fire_Off.activeSelf)
        {
            fire_Off.SetActive(false);
            fire_On.SetActive(true);

            Invoke("FireChange", onTime);
        }
        else
        {
            fire_Off.SetActive(true);
            fire_On.SetActive(false);

            Invoke("FireChange", offTime);
        }
    }
}
