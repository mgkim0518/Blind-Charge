using System;
using System.IO;
using Mirror;
using UnityEngine;

[RequireComponent(typeof(NetworkManager))]
public class ServerAddressLoader : MonoBehaviour
{
    class ServerConfig
    {
        public string address = "localhost";
    }

    void Awake()
    {
        var path = Path.Combine(Application.streamingAssetsPath, "server.json");
        var config = new ServerConfig();

        try
        {
            JsonUtility.FromJsonOverwrite(File.ReadAllText(path), config);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"server.json을 읽지 못해 localhost를 씁니다: {e.Message}");
        }

        GetComponent<NetworkManager>().networkAddress = config.address.Trim();
        Debug.Log($"접속 주소: {config.address}");
    }
}