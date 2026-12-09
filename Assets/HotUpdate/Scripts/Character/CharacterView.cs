using UnityEngine;
public class CharacterView : MonoBehaviour
{
    public Transform viewTarget;
    public Transform viewCameraTrans;
    public float distance = 6f;
    public float minDistance = 2.2f;
    public float maxDistance = 10f;
    public float rotateSpeed = 200f;
    public float zoomSpeed = 5f;
        [Header("遮挡处理")]
    public float pivotHeight = 1.5f;
        public float collisionRadius = 0.3f;
        public bool avoidObstacles = true;
    private float yaw;
    private float pitch;
    private int obstacleMask;
    private float currentDistance;
    void Start()
    {
        if (Camera.main == null)
        {
            Debug.LogError("[CharacterView] 场景缺少 MainCamera，相机跟随已禁用");
            enabled = false;
            return;
        }
        viewCameraTrans = Camera.main.transform;
        yaw = viewTarget.eulerAngles.y;
        currentDistance = distance;
        Cursor.lockState = CursorLockMode.Locked;
        int playerLayer = LayerMask.NameToLayer("Player");
        int uiLayer = LayerMask.NameToLayer("UI");
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        obstacleMask = ~0;
        if (playerLayer >= 0) obstacleMask &= ~(1 << playerLayer);
        if (uiLayer >= 0) obstacleMask &= ~(1 << uiLayer);
        if (enemyLayer >= 0) obstacleMask &= ~(1 << enemyLayer);
    }
    void LateUpdate()
    {
        yaw += Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
        pitch -= Input.GetAxis("Mouse Y") * rotateSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -Mathf.Atan2(1.5f, distance) * Mathf.Rad2Deg + 5f, 80f);
        distance -= Input.GetAxis("Mouse ScrollWheel") * zoomSpeed;
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = viewTarget.position + Vector3.up * pivotHeight;
        Vector3 back = rotation * Vector3.back;
        float targetDistance = distance;
        if (avoidObstacles)
        {
            if (Physics.SphereCast(pivot, collisionRadius, back, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
                targetDistance = Mathf.Clamp(hit.distance - 0.05f, 1.2f, distance);
        }
        currentDistance = targetDistance < currentDistance
            ? targetDistance
            : Mathf.Lerp(currentDistance, targetDistance, 8f * Time.deltaTime);
        viewCameraTrans.position = pivot + back * currentDistance;
        viewCameraTrans.rotation = rotation;
    }
}
