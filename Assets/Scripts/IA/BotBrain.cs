using System;
using Unity.Netcode;
using UnityEngine;

public class BotBrain : NetworkBehaviour
{
    public float sqrMinDistance = 16f;

    private CapsuleMovement capsuleMovement;
    private NetworkManager networkManager;

    private void Start()
    {
        capsuleMovement = GetComponent<CapsuleMovement>();
        networkManager = NetworkManager.Singleton;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        if (NetworkObject.IsPlayerObject)
            enabled = false;
    }

    private void Update()
    {
        NetworkObject target = GetTarget();
        if (!target)
            return;

        Vector3 delta = target.transform.position - transform.position;
        delta.y = 0;

        transform.rotation = Quaternion.LookRotation(delta);
        if (delta.sqrMagnitude > sqrMinDistance)
            capsuleMovement.MoveCharacter(delta.normalized);
        else
        {
            GetComponent<CapsuleCombat>().ShootRpc(transform.forward);
        }
    }

    private NetworkObject GetTarget()
    {
        var clients = networkManager.ConnectedClientsList;
        float distance = float.PositiveInfinity;
        NetworkObject target = null;

        foreach (NetworkClient client in clients)
        {
            float tmpDistance = Vector3.Distance(transform.position, client.PlayerObject.transform.position);

            if (!(tmpDistance < distance)) continue;

            distance = tmpDistance;
            target = client.PlayerObject;
        }

        return target;
    }
}
