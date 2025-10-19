using System;
using System.Net.Sockets;
using UnityEngine;
using System.Text;
using System.Threading;
using System.Net;
using System.Collections.Concurrent;

public class Connection : MonoBehaviour
{
	public int serverPort = 5000;

	public enum Side
	{
		Server,
		Client
	};

    public Side side;
    public LANDiscovery lanDiscovery;
	public State state;

    private NetworkStream stream;
	private byte[] buffer = new byte[1024];
	private bool connected = false;

	public readonly ConcurrentQueue<Action> actionQueue = new();
	private readonly ConcurrentQueue<Thread> connectionThreads = new();

	// If client
	TcpClient tcpClient;

	// If server
	private volatile bool runningServer = false;
	private TcpListener tcpListener;
	private Thread listener;

	void ConnectToServer()
	{
		try
		{
			tcpClient = new(lanDiscovery.discoveredIP, serverPort);
			stream = tcpClient.GetStream();

			Debug.Log("Connected to server");
			connected = true;

			Thread thread = new(() => Receive());
			thread.IsBackground = true;
			thread.Start();
			connectionThreads.Enqueue(thread);
		}
		catch (Exception e)
		{
			Debug.LogError("Error connecting to server: " + e.Message);
		}
	}

	void ListenerFunc()
	{
		tcpListener = new TcpListener(IPAddress.Any, serverPort);
		tcpListener.Start();

		Debug.Log("Started server.");

		while (runningServer)
		{
			if (tcpListener.Pending())
			{
				TcpClient tcpClient = tcpListener.AcceptTcpClient();
				Debug.Log("Client connected");

				stream = tcpClient.GetStream();
				Thread thread = new(() => Receive());
				thread.IsBackground = true;
				thread.Start();
				connectionThreads.Enqueue(thread);
			}
			else
			{
				Thread.Sleep(50);
			}
		}
	}

	void StartServer()
	{
		if (runningServer)
			return;

		listener = new(ListenerFunc);
		listener.IsBackground = true;
		listener.Start();
		runningServer = true;
	}

	void CloseConnection()
	{
		if (side == Side.Client)
		{
			try
			{
				stream.Close();
				tcpClient.Close();
				connected = false;
				
				while (!connectionThreads.IsEmpty)
				{
					connectionThreads.TryDequeue(out var thread);
					thread.Abort();
				}

				Debug.Log("Connection closed");
			}
			catch (Exception e)
			{
				Debug.LogError("Error closing connection: " + e.Message);
			}
		}
		else if (side == Side.Server) 
		{
			if (!runningServer)
				return;

			runningServer = false;
			tcpListener.Stop();
			listener.Join();

			while (!connectionThreads.IsEmpty)
			{
				connectionThreads.TryDequeue(out var thread);
				thread.Abort();
			}

			Debug.Log("Stopped server.");
		}
	}

	public void Send(string msg)
	{
		try
		{
			byte[] msgBytes = Encoding.ASCII.GetBytes(msg);
			stream.Write(msgBytes, 0, msgBytes.Length);
			Debug.Log("Sent message: " + msg);
		}
		catch (System.IO.IOException)
		{
			Debug.Log("Connection closed by the other end.");
			CloseConnection();
			lanDiscovery.ResetState();
		}
		catch (Exception e)
		{
			Debug.LogError("Error sending message: " + e.Message);
			CloseConnection();
			lanDiscovery.ResetState();
		}
		finally 
		{
			CloseConnection();
		}
	}

	private void Receive()
	{
		try
		{
			int bytesRead = 0;

			while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) != 0)
			{
				string msg = Encoding.ASCII.GetString(buffer, 0, bytesRead);
				Debug.Log("Received message: " + msg);

				// Hardcode cube change here
				if (msg.Equals("changecolor"))
				{
					actionQueue.Enqueue(ChangeColorCube);
				}
			}
		}
		catch (Exception e)
		{
			Debug.LogError("Error receiving message: " + e.Message);
		}
	}

	private void Start()
	{
		if (side == Side.Server) 
		{
			StartServer();
		}
	}

	void Update()
    {
        if (side == Side.Client)
        {
            if (!connected && lanDiscovery.DiscoveredServer()) 
            {
				ConnectToServer();
            }
        }
        else if (side == Side.Server) 
        {
			while (actionQueue.TryDequeue(out var action))
			{
				action.Invoke();
			}
		}
    }

	private void OnApplicationQuit()
	{
		CloseConnection();
	}

	private void ChangeColorCube() 
	{
		state.ChangeColorCube();
	}
}
