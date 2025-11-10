using System;
using System.Net.Sockets;
using UnityEngine;
using System.Text;
using System.Threading;
using System.Net;
using System.Collections.Concurrent;

/* Class used specifically in the SensoryRoom application to send and receive UI updates 
 
 Allows to easily encode updates like these examples:
 a) "set button 2's property "clicked" to true"
 b) "set dropdown 0's current value to 1"
 */
[Serializable]
public class UpdateMessage 
{
	// What type of UI component? [button/bropdown/etc]
	public string type;

	// Which specific element in the scene of that type? [0/1/2/...]
	public string element;

	// What property of that UI element is to be modified? [clicked/value/selected/etc]
	public string property;

	// To what value is the value of the UI element being updated to? [true/false/2/3/"hello"/etc]
	public string value;
}

/*
 Script that communicates Unity apps using C# sockets.
 The client side waits until its LANDiscovery component finds any server app and connects to it.
 The server side just waits for clients to connect.

 Messages are sent in JSON format by serializing the UpdateMessage class above. Any other class can be sent with only a small
 modification to this script.

 The client side can send messages with the Send() method, that directly accepts a string. 
 By using JsonUtility.ToJson() this is easily done.

 The server side receives messages and stores them in the messageQueue, accessible from other scripts.
 */

public class Connection : MonoBehaviour
{
	// Has to match on both sides.
	public int serverPort = 5000;

	// Received messages are stored here, already in C# class format, not JSON.
	public readonly ConcurrentQueue<UpdateMessage> messageQueue = new();

	public enum Side
	{
		Server,
		Client
	};

    public Side side;
    public LANDiscovery lanDiscovery;

    public NetworkStream stream;
	private byte[] buffer = new byte[1024];
	public bool connected = false;

	// Only for proper clean up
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
				connected = true;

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
				if (stream != null)
					stream.Close();

				if (tcpClient != null)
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
			connected = false;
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
		if (!connected)
			return;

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
		catch (System.Threading.ThreadAbortException)
		{

		}
		catch (Exception e)
		{
			Debug.LogError("Error sending message: " + e.Message);
			CloseConnection();
			lanDiscovery.ResetState();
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

				UpdateMessage updateMessage = JsonUtility.FromJson<UpdateMessage>(msg);
				messageQueue.Enqueue(updateMessage);
			}
		}
		catch (System.Threading.ThreadAbortException)
		{

		}
		catch (System.IO.IOException) 
		{
			// Caused when the thread is aborted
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
    }

	private void OnApplicationQuit()
	{
		CloseConnection();
	}
}
