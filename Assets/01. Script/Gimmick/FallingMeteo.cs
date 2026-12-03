using UnityEngine;

public class FallingMeteo : MonoBehaviour
{
    Rigidbody2D rigid;

    [Header("First Position")]
    public float firstTransX;
    public float firstTransY;

    [Header("Position Number")]
    public float reTime;
    public float rotateSpeed;
    public float moveSpeed;
    public float orignSpeed;


    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        orignSpeed = moveSpeed;

        // 본래 자리 저장 (Position Save)
        firstTransX = transform.position.x;
        firstTransY = transform.position.y;

        Invoke("RePosition", reTime);
    }

    // Fall
    void FixedUpdate()
    {
        transform.Rotate(0, 0, Time.deltaTime * rotateSpeed, Space.Self);

        Vector2 vec = new Vector2(moveSpeed, rigid.linearVelocity.normalized.y);
        rigid.AddForce(vec, ForceMode2D.Impulse);
    }

    // Return Position
    void RePosition()
    {
        // 제자리로 (Return)
        transform.position = new Vector2(firstTransX, firstTransY);

        // 가속도 제거 (Remove Velocity)
        rigid.linearVelocity = Vector2.zero;

        // reTime초 후에 다시 제자리로
        Invoke("RePosition", reTime);
    }
}
