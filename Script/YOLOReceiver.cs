
using UnityEngine;
using TMPro;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Collections.Concurrent;

public class YOLOReceiver : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text detectionStatusText;
    public TMP_Text confidenceText;

    [Header("Object Spawner")]
    public ObjectSpawner objectSpawner;

    [Header("Connection")]
    public int port = 5055;

    private TcpListener server;
    private Thread serverThread;
    private volatile bool isRunning = false;

    private readonly ConcurrentQueue<string> messages =
        new ConcurrentQueue<string>();

    void Start()
    {
        detectionStatusText.text = "Waiting for Python YOLO...";
        confidenceText.text = "Confidence: Waiting...";
        StartServer();
    }

    void Update()
    {
        while (messages.TryDequeue(out string message))
        {
            string[] parts = message.Split('|');

            if (parts.Length != 2)
            {
                Debug.LogWarning("Invalid YOLO message: " + message);
                continue;
            }

            string objectName = parts[0];
            string confidenceValue = parts[1];

            string friendlyMessage;

            if (objectName == "cup")
            {
                friendlyMessage =
                    "Coffee Mug - Ready for your morning coffee!";
            }
            else if (objectName == "bottle")
            {
                friendlyMessage =
                    "Water Bottle - Stay hydrated!";
            }
            else
            {
                friendlyMessage = "Detected: " + objectName;
            }

            detectionStatusText.text = friendlyMessage;
            confidenceText.text = "Confidence: " + confidenceValue + "%";

            if (objectSpawner != null)
            {
                objectSpawner.SpawnObject(objectName);
            }

            Debug.Log("YOLO message: " + message);
        }
    }

    void StartServer()
    {
        try
        {
            server = new TcpListener(IPAddress.Loopback, port);
            server.Start();

            isRunning = true;
            serverThread = new Thread(ListenForPython);
            serverThread.IsBackground = true;
            serverThread.Start();

            Debug.Log("YOLO receiver started on port " + port);
        }
        catch (Exception e)
        {
            Debug.LogError("Could not start YOLO receiver: " + e.Message);
        }
    }

    void ListenForPython()
    {
        while (isRunning)
        {
            TcpClient client = null;

            try
            {
                client = server.AcceptTcpClient();

                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader =
                       new StreamReader(stream, Encoding.UTF8))
                {
                    while (isRunning)
                    {
                        string message = reader.ReadLine();

                        if (message == null)
                            break;

                        messages.Enqueue(message);
                    }
                }
            }
            catch (SocketException)
            {
                if (isRunning)
                    Debug.LogWarning("Python connection ended.");
            }
            catch (Exception e)
            {
                if (isRunning)
                    Debug.LogWarning("YOLO connection error: " + e.Message);
            }
            finally
            {
                if (client != null)
                    client.Close();
            }
        }
    }

    void OnDestroy()
    {
        isRunning = false;

        if (server != null)
            server.Stop();

        if (serverThread != null && serverThread.IsAlive)
            serverThread.Join(500);
    }
}
