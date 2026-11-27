using System;
using Unity.Netcode;
using UnityEngine;

public class CapsuleCombat : NetworkBehaviour
{
    public NetworkVariable<int> Health = new NetworkVariable<int>(100);
    public int Damage = 10;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (IsServer || IsHost)
            Health.Value = 100;
        if (IsOwner)
            Health.OnValueChanged += OnHealthChanged;
    }

    public void TakeDamage(int damage)
    {
        Health.Value -= damage;
    }

    public void OnAttack()
    {
        if (NetworkObject.IsPlayerObject && IsOwner)
        {
            Debug.Log("Client Shooted");
            ShootRpc(GetComponent<FPSLook>().FPSCamera.transform.forward);
        }
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    public void ShootRpc(Vector3 direction)
    {
        FireOnServer(direction);
    }

    private void FireOnServer(Vector3 direction)
    {
        Vector3 position = transform.position;

        RaycastHit hit;

        if (Physics.Raycast(position, direction, out hit, float.PositiveInfinity))
        {
            CapsuleCombat capsuleCombat = hit.collider.GetComponent<CapsuleCombat>();

            if (!capsuleCombat) return;
            capsuleCombat.TakeDamage(Damage);
        }

        DrawShotRpc(position, hit.point, hit.collider);
    }

    [Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server)]
    private void DrawShotRpc(Vector3 start, Vector3 end, bool bHit)
    {
        Debug.DrawLine(start, end, bHit ? Color.yellow: Color.red, 0.4f);
    }

    private void OnHealthChanged(int prevHealth, int health)
    {
        Debug.Log($"Health Changed : {prevHealth} to {health}");
    }
}
