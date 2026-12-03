using UnityEngine;

public class PixelPerfectFollow : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target == null) return;

        // Mathf.Round를 완전히 제거하고 target 위치를 그대로 추적 (Z축 -10 유지)
        transform.position = new Vector3(target.position.x, target.position.y, -10f);
    }
}