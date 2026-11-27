using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class CapsuleMovement : NetworkBehaviour
{
    public float Speed = 10.0f;

    private Vector2 moveInput = Vector2.zero;
    private Vector3 direction;

    private bool isHuman = false;

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        OnSpawn();
    }

    private void Update()
    {
        if (isHuman && IsSpawned && IsOwner)
        {
            direction = transform.right * moveInput.x + transform.forward * moveInput.y;
            direction = Vector3.ClampMagnitude(direction, 1f);
            MoveCharacter(direction);
        }
    }

    private void OnSpawn()
    {
        isHuman = NetworkObject.IsPlayerObject;


        if (!isHuman || !IsOwner)
        {
            PlayerInput playerInput = GetComponent<PlayerInput>();
            if (playerInput != null)
                playerInput.enabled = false;
        }
    }

    public void MoveCharacter(Vector3 input)
    {
        transform.position += input * (Speed * Time.deltaTime);
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}
