using UnityEngine;

/// <summary>
/// 第三人称跟随相机：鼠标旋转、滚轮缩放、俯仰限制，并在被场景/敌人遮挡时自动把镜头拉近，
/// 避免贴身近战时 Boss 挡住玩家。
/// </summary>
public class CharacterView : MonoBehaviour
{
    public Transform viewTarget;
    public Transform viewCameraTrans;
    public float distance = 6f;
    public float minDistance = 2.2f;
    public float maxDistance = 10f;
    public float rotateSpeed = 200f;
    public float zoomSpeed = 5f;

    /// <summary>注视点高度（相对角色脚底）：抬高后能看清角色而不是只看到脚下</summary>
    [Header("遮挡处理")]
    public float pivotHeight = 1.5f;
    /// <summary>视线检测半径</summary>
    public float collisionRadius = 0.3f;
    /// <summary>是否开启遮挡回缩</summary>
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

        // 不检测玩家自身与 UI 层，避免镜头被自己顶回去
        int playerLayer = LayerMask.NameToLayer("Player");
        int uiLayer = LayerMask.NameToLayer("UI");
        int enemyLayer = LayerMask.NameToLayer("Enemy");
        obstacleMask = ~0;
        if (playerLayer >= 0) obstacleMask &= ~(1 << playerLayer);
        if (uiLayer >= 0) obstacleMask &= ~(1 << uiLayer);
        // 相机只和场景做碰撞：近战时若把敌人算进来，镜头会被 Boss 模型吞掉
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
            // 从注视点向后做球形检测，命中就把镜头拉到障碍物前面（允许贴近头部，避免卡进墙体）
            if (Physics.SphereCast(pivot, collisionRadius, back, out RaycastHit hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
                targetDistance = Mathf.Clamp(hit.distance - 0.05f, 1.2f, distance);
        }

        // 拉近要立刻生效（否则会穿模），拉远做插值，避免镜头抖动
        currentDistance = targetDistance < currentDistance
            ? targetDistance
            : Mathf.Lerp(currentDistance, targetDistance, 8f * Time.deltaTime);

        viewCameraTrans.position = pivot + back * currentDistance;
        viewCameraTrans.rotation = rotation;
    }
}
