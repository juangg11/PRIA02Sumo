using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public Button hostButton;
    public Button clientButton;
    public Button colorButton;
    public TMP_Text statusText;
    public TMP_Text playersText;

    private float nextUpdate;

    void Start()
    {
        hostButton.onClick.AddListener(StartHost);
        clientButton.onClick.AddListener(StartClient);
        colorButton.onClick.AddListener(ChangeColor);
    }

    void StartHost()
    {
        if (NetworkManager.Singleton.StartHost())
            statusText.text = "Modo HOST";
    }

    void StartClient()
    {
        if (NetworkManager.Singleton.StartClient())
            statusText.text = "Conectando como CLIENTE";
    }

    void Update()
    {
        if (Time.time < nextUpdate) return;
        nextUpdate = Time.time + 0.5f;

        var network = NetworkManager.Singleton;
        if (network == null) return;

        colorButton.interactable = network.IsConnectedClient
            && network.LocalClient.PlayerObject != null;

        if (network.IsConnectedClient)
            statusText.text = network.IsHost
                ? "Modo HOST" : "Modo CLIENTE";

        playersText.text = "Jugadores conectados:\n";

        var objects = FindObjectsByType<NetworkObject>(
            FindObjectsSortMode.None);

        foreach (var obj in objects)
        {
            if (obj.IsPlayerObject && obj.IsSpawned)
                playersText.text += "Cliente ID: "
                    + obj.OwnerClientId + "\n";
        }
    }

    void ChangeColor()
    {
        var network = NetworkManager.Singleton;
        if (network == null || !network.IsConnectedClient)
            return;

        var player = network.LocalClient.PlayerObject;
        if (player != null)
            player.GetComponent<MovementPlayer>().RequestColorRpc();
    }
}
