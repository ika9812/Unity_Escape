using UnityEngine;

public class PlayerInteract
{
    [Header("Rayの発射位置")]private Transform RayOrigin;

    [Header("インタラクト可能距離")]private float InteractDistance = 2f;

    [Header("検出対象レイヤー")]private LayerMask InteractLayer;

    public PlayerInteract(Transform rayPos, LayerMask mask)
    {
        RayOrigin = rayPos;
        InteractLayer = mask;
    }
    /// <summary>
    /// インタラクトの実行
    /// </summary>
    public void TryInteract()
    {
        if (Physics.Raycast(
            RayOrigin.position,
            RayOrigin.forward,
            out RaycastHit hit,
            InteractDistance,
            InteractLayer))
        {
            IInteractable target = hit.collider.GetComponentInParent<IInteractable>();

            target?.Interact();
        }
    }

    public void OnDrawGizmosSelected()
    {
        if (RayOrigin == null) return;

        Gizmos.color = Color.red;

        Gizmos.DrawRay(
            RayOrigin.position,
            RayOrigin.forward * InteractDistance);
    }
}