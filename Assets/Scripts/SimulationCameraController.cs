using UnityEngine;
using UnityEngine.InputSystem; // New Input System用

public class SimulationCameraController : MonoBehaviour
{
    [Header("Target Settings")]
    public Transform targetTransform; // 中心点（ダミーオブジェクトなど）

    [Header("Movement Settings")]
    public float moveSpeed = 50f;
    public float turboMultiplier = 4f;
    public float zoomSpeed = 0.5f;
    public float lookSensitivity = 0.2f;
    public float smoothing = 10f;

    [Header("Snap Settings")]
    public float snapDistance = 150f;

    private Vector3 targetPosition;
    private Quaternion targetRotation;

    void Start()
    {
        targetPosition = transform.position;
        targetRotation = transform.rotation;
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null) return;

        HandleMovement();
        HandleRotation();
        HandleSnapping();
        ApplyTransform();
    }

    void HandleMovement()
    {
        var kb = Keyboard.current;

        // Shiftキー加速
        float currentMoveSpeed = kb.leftShiftKey.isPressed ? moveSpeed * turboMultiplier : moveSpeed;
        float dt = Time.deltaTime;

        Vector3 moveVector = Vector3.zero;

        // --- 1. WASD操作 (奥行き重視) ---
        // W/S: カメラの正面方向へ進む/下がる (Zoom in/out的な動き)
        if (kb.wKey.isPressed) moveVector += transform.forward;
        if (kb.sKey.isPressed) moveVector -= transform.forward;

        // A/D: カメラの右方向へ動く (Truck/Crab)
        if (kb.dKey.isPressed) moveVector += transform.right;
        if (kb.aKey.isPressed) moveVector -= transform.right;

        // Q/E: 垂直上昇・下降 (ワールド座標のY軸)
        if (kb.eKey.isPressed) moveVector += Vector3.up;
        if (kb.qKey.isPressed) moveVector -= Vector3.up;


        // --- 2. 矢印キー操作 (画面平面移動) ---
        // 上下矢印: 画面の「上」「下」へ動く (カメラのローカルY軸)
        if (kb.upArrowKey.isPressed) moveVector += transform.up;
        if (kb.downArrowKey.isPressed) moveVector -= transform.up;

        // 左右矢印: 画面の「右」「左」へ動く (WASDのADと同じ)
        if (kb.rightArrowKey.isPressed) moveVector += transform.right;
        if (kb.leftArrowKey.isPressed) moveVector -= transform.right;


        // 移動の適用
        targetPosition += moveVector * currentMoveSpeed * dt;

        // --- 3. マウスホイール (微調整ズーム) ---
        float scroll = Mouse.current.scroll.ReadValue().y;
        if (Mathf.Abs(scroll) > 0.1f)
        {
            targetPosition += transform.forward * scroll * zoomSpeed * 0.01f;
        }
    }

    void HandleRotation()
    {
        var mouse = Mouse.current;
        if (mouse.rightButton.isPressed)
        {
            Vector2 delta = mouse.delta.ReadValue();
            float mouseX = delta.x * lookSensitivity;
            float mouseY = delta.y * lookSensitivity;

            Vector3 euler = targetRotation.eulerAngles;
            // X軸回転(上下)とY軸回転(左右)
            targetRotation = Quaternion.Euler(euler.x - mouseY, euler.y + mouseX, 0);
        }
    }

    void HandleSnapping()
    {
        var kb = Keyboard.current;

        if (kb.digit1Key.wasPressedThisFrame) SnapTo(Vector3.back);
        if (kb.digit2Key.wasPressedThisFrame) SnapTo(Vector3.right);
        if (kb.digit3Key.wasPressedThisFrame) SnapTo(Vector3.down); // Top view
        if (kb.digit4Key.wasPressedThisFrame) SnapTo(Vector3.forward);
        if (kb.digit5Key.wasPressedThisFrame) SnapTo(Vector3.left);
        if (kb.digit6Key.wasPressedThisFrame) SnapTo(Vector3.up);   // Bottom view

        if (kb.fKey.wasPressedThisFrame)
        {
            Vector3 center = GetTargetPosition();
            targetPosition = center - (transform.forward * snapDistance);
        }
    }

    void SnapTo(Vector3 lookFromDirection)
    {
        Vector3 center = GetTargetPosition();
        Vector3 newPos = Vector3.zero;
        Quaternion newRot = Quaternion.identity;

        if (lookFromDirection == Vector3.down)
        {
            newPos = center + (Vector3.up * snapDistance);
            newRot = Quaternion.Euler(90, 0, 0);
        }
        else if (lookFromDirection == Vector3.back)
        {
            newPos = center + (Vector3.back * snapDistance);
            newRot = Quaternion.Euler(0, 0, 0);
        }
        else if (lookFromDirection == Vector3.right)
        {
            newPos = center + (Vector3.right * snapDistance);
            newRot = Quaternion.Euler(0, -90, 0);
        }
        else if (lookFromDirection == Vector3.forward)
        {
            newPos = center + (Vector3.forward * snapDistance);
            newRot = Quaternion.Euler(0, 180, 0);
        }
        else if (lookFromDirection == Vector3.left)
        {
            newPos = center + (Vector3.left * snapDistance);
            newRot = Quaternion.Euler(0, 90, 0);
        }
        else if (lookFromDirection == Vector3.up)
        {
            newPos = center + (Vector3.down * snapDistance);
            newRot = Quaternion.Euler(-90, 0, 0);
        }

        targetPosition = newPos;
        targetRotation = newRot;
    }

    Vector3 GetTargetPosition()
    {
        return targetTransform != null ? targetTransform.position : Vector3.zero;
    }

    void ApplyTransform()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothing);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * smoothing);
    }
}