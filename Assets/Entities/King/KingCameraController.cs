using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Assets.Scripts.Utils;
public class KingCameraController : MonoBehaviour
{
    [HideInInspector]public CinemachineFreeLook thirdCamera;
    [HideInInspector]CinemachineImpulseSource impulseSource;
    public KingEntity king;
    public float fovChangeSpeed = 50f;
    public float zoomSpeed = 50f;
    public float destFov = 50;
    public float fakeScroll = 0;
    public float scroll = 0;
    public float maxFOV = 90;
    public float minFOV = 25;
    private void Awake()
    {
        thirdCamera = GetComponent<CinemachineFreeLook>();
    }
    private void Start()
    {
        
    }
    private void Update()
    {
        fovUpdate();
        targetUpdate();
    }
    private void fovUpdate()
    {
        if (king.hitpoint <= 0) return;
        scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0 || fakeScroll != 0)
        {
            var newFov = thirdCamera.m_Lens.FieldOfView - (scroll + fakeScroll) * zoomSpeed;
            newFov = Mathf.Clamp(newFov, minFOV, maxFOV);
            thirdCamera.m_Lens.FieldOfView = Mathf.Lerp(
            thirdCamera.m_Lens.FieldOfView,
            newFov,
            Time.deltaTime * fovChangeSpeed
            );

            //防止增加的FieldOfView越界
            if (fakeScroll < 0 && thirdCamera.m_Lens.FieldOfView >= destFov)
            {
                fakeScroll = 0;
                thirdCamera.m_Lens.FieldOfView = destFov;
                return;
            }
            //防止降低的FieldOfView越界
            if (fakeScroll > 0 && thirdCamera.m_Lens.FieldOfView <= destFov)
            {
                fakeScroll = 0;
                thirdCamera.m_Lens.FieldOfView = destFov;
                return;
            }
        }
    }
    private void targetUpdate()
    {
        if (king.isAttacking() && king.aim != null && king.hitpoint > 0)
        {
            Vector3 targetPosition = king.aim.getEntityBoxColliderPos();
            if (king.carryingObject != null)
            {
                targetPosition = king.carryingObject.transform.position;
            }
            float targetXAxisAngle = CinemachineXAxisCalculator.CalculateXAxisAngle(
                thirdCamera,
                targetPosition,
                true
            );
            float currentXAxisAngle = thirdCamera.m_XAxis.Value;
            float xAngleDifference = Mathf.Abs(Mathf.DeltaAngle(currentXAxisAngle, targetXAxisAngle));
            float targetYNormalized = CinemachineXAxisCalculator.CalculateYNormalizedValue(thirdCamera, targetPosition);
            float currentYNormalized = thirdCamera.m_YAxis.Value;
            float yValueDifference = Mathf.Abs(targetYNormalized - currentYNormalized);
            if (xAngleDifference > 0.5f || yValueDifference > 0.02f)
            {
                thirdCamera.m_XAxis.Value = Mathf.LerpAngle(
                    currentXAxisAngle,
                    targetXAxisAngle,
                    3f * Time.deltaTime
                );

                if(king.carryingObject != null)
                {
                    thirdCamera.m_YAxis.Value = Mathf.Lerp(currentYNormalized,targetYNormalized,6f * Time.deltaTime);
                    thirdCamera.m_YAxis.Value = Mathf.Clamp01(thirdCamera.m_YAxis.Value);
                }
            }
        }
    }




    public void shake(float pitch)
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
        impulseSource.GenerateImpulse(pitch);
    }
}
/// <summary>
/// 计算Cinemachine FreeLook相机X轴和Y轴角度的工具类
/// </summary>
public static class CinemachineXAxisCalculator
{
    /// <summary>
    /// 计算从相机位置看向目标位置所需的X轴角度（-180到180度范围）
    /// </summary>
    public static float CalculateXAxisAngle(Vector3 cameraPosition, Vector3 cameraForward, Vector3 targetPosition, bool lockYAxis = true)
    {
        // 计算从相机到目标的方向
        Vector3 directionToTarget = targetPosition - cameraPosition;

        // 如果锁定Y轴，忽略高度差
        if (lockYAxis)
        {
            directionToTarget.y = 0;
            cameraForward.y = 0;
        }

        // 确保方向向量不为零
        if (directionToTarget.sqrMagnitude < 0.001f)
            return 0f;

        // 归一化向量
        directionToTarget.Normalize();
        cameraForward = cameraForward.normalized;

        // 计算从相机前方向到目标方向的有符号角度（-180到180度）
        float angle = Vector3.SignedAngle(cameraForward, directionToTarget, Vector3.up);

        // 规范化角度到-180到180范围
        return NormalizeAngleTo180(angle);
    }

    /// <summary>
    /// 计算从相机看向目标实体所需的X轴角度
    /// </summary>
    public static float CalculateXAxisAngle(Transform cameraTransform, Transform targetTransform, bool lockYAxis = true)
    {
        return CalculateXAxisAngle(
            cameraTransform.position,
            cameraTransform.forward,
            targetTransform.position,
            lockYAxis
        );
    }

    /// <summary>
    /// 计算从Cinemachine相机看向目标位置所需的X轴角度
    /// </summary>
    public static float CalculateXAxisAngle(CinemachineFreeLook freeLookCamera, Vector3 targetPosition, bool lockYAxis = true)
    {
        if (freeLookCamera == null)
            return 0f;

        return CalculateXAxisAngle(
            freeLookCamera.transform.position,
            freeLookCamera.transform.forward,
            targetPosition,
            lockYAxis
        );
    }

    /// <summary>
    /// 计算从Cinemachine相机看向目标实体所需的X轴角度
    /// </summary>
    public static float CalculateXAxisAngle(CinemachineFreeLook freeLookCamera, Transform targetTransform, bool lockYAxis = true)
    {
        if (freeLookCamera == null || targetTransform == null)
            return 0f;

        return CalculateXAxisAngle(
            freeLookCamera.transform.position,
            freeLookCamera.transform.forward,
            targetTransform.position,
            lockYAxis
        );
    }

    /// <summary>
    /// 计算Y轴归一化值（0到1范围）
    /// 0 = 正视前方，1 = 直视下方
    /// </summary>
    public static float CalculateYNormalizedValue(CinemachineFreeLook freeLookCamera, Vector3 targetPosition)
    {
        if (freeLookCamera == null)
            return 0f; // 默认正视前方

        // 计算从相机到目标的方向
        Vector3 directionToTarget = targetPosition - freeLookCamera.transform.position;
        if (directionToTarget.sqrMagnitude < 0.001f)
            return 0f;

        // 归一化方向向量
        directionToTarget.Normalize();

        // 计算垂直角度（-90到90度）
        float verticalAngle = Mathf.Asin(directionToTarget.y) * Mathf.Rad2Deg;

        // 将-90到90度映射到0到1的归一化范围
        // 0度 = 0（正视前方），-90度 = 1（直视下方），90度 = 0（直视上方）
        float normalizedValue = (-verticalAngle) / 90f;

        // 确保在0到1范围内
        return Mathf.Clamp01(normalizedValue);
    }

    /// <summary>
    /// 规范化角度到-180到180范围
    /// </summary>
    public static float NormalizeAngleTo180(float angle)
    {
        while (angle <= -180f) angle += 360f;
        while (angle > 180f) angle -= 360f;
        return angle;
    }

    /// <summary>
    /// 将角度从0-360范围转换到-180到180范围
    /// </summary>
    public static float ConvertTo180Range(float angle360)
    {
        return NormalizeAngleTo180(angle360);
    }

    /// <summary>
    /// 将角度从-180到180范围转换到0-360范围
    /// </summary>
    public static float ConvertTo360Range(float angle180)
    {
        return angle180 < 0 ? angle180 + 360f : angle180;
    }
}

