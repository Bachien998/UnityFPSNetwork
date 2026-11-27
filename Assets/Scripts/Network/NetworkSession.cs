using System;
using Unity.Netcode;
using UnityEngine;

public class NetworkSession : MonoBehaviour
{
    public GameObject LoginPanel;
    public GameObject LogoutPanel;
    public NetworkObject BotPrefab;

    private NetworkManager networkManager;

    public void Start()
    {
        networkManager = NetworkManager.Singleton;
        LoginPanel.SetActive(true);
        LogoutPanel.SetActive(false);
    }

    public void HostBtn_Click()
    {
        if (networkManager.StartHost())
        {
            Debug.Log("Host Started");
            LoginPanel.SetActive(false);
            LogoutPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Failed to start Host");
        }
    }

    public void ClientBtn_Click()
    {
        if (networkManager.StartClient())
        {
            Debug.Log("Client Started");
            LoginPanel.SetActive(false);
            LogoutPanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Failed to start Client");
        }
    }

    public void LogoutBtn_Click()
    {
        if (networkManager.IsConnectedClient)
        {
            networkManager.Shutdown();
            LoginPanel.SetActive(true);
            LogoutPanel.SetActive(false);
        }
    }

    public void ForceShutdownBtn_Click()
    {
        networkManager.Shutdown();
    }

    public void SpawnBotBtn_Click()
    {
        if (networkManager.IsHost || networkManager.IsServer)
        {
            NetworkObject bot = Instantiate(BotPrefab, new(0, 1, 6), Quaternion.identity);

            bot.Spawn();
        }
    }
}
