using System;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class FPSLook : NetworkBehaviour
{
    public float Sensitivity = 1.0f;
    public Camera FPSCamera;

    private Vector2 lookInput = Vector2.zero;
    private float pitch;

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
            RotateCamera();
        }
    }

    private void OnSpawn()
    {
        isHuman = NetworkObject.IsPlayerObject;

        if (isHuman && IsOwner)
        {
            SwitchCamera();
        }
        else
        {
            FPSCamera.enabled = false;
            PlayerInput playerInput = GetComponent<PlayerInput>();
            if (playerInput != null)
                playerInput.enabled = false;
        }
    }

    private void RotateCamera()
    {
        transform.Rotate(0, lookInput.x * Sensitivity, 0);
        pitch = Mathf.Clamp(pitch - lookInput.y * Sensitivity, -80f, 80f);
        FPSCamera.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
    }

    private void SwitchCamera()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.enabled = false;
            mainCamera.GetComponent<AudioListener>().enabled = false;
        }

        FPSCamera.GetComponent<AudioListener>().enabled = true;
        FPSCamera.tag = mainCamera.tag;

        Renderer mainRenderer = GetComponent<Renderer>();
        if (mainRenderer != null)
            mainRenderer.enabled = false;

        foreach (Renderer renderer in GetComponentsInChildren<Renderer>())
            renderer.enabled = false;
    }

    public void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }
}
