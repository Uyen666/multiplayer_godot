using Godot;

public partial class NetworkManager : Node
{
	private ENetMultiplayerPeer _peer = new ENetMultiplayerPeer();
	
	[Export]
	public PackedScene PlayerScene { get; set; }

	public override void _Ready()
	{
		Multiplayer.PeerConnected += OnPeerConnected;
		Multiplayer.PeerDisconnected += OnPeerDisconnected;
	}

	public void CreateGame(int port = 25565)
	{
		Error error = _peer.CreateServer(port);
		if (error != Error.Ok)
		{
			GD.PrintErr($"Failed to create server: {error}");
			return;
		}
		Multiplayer.MultiplayerPeer = _peer;
		GD.Print("Server created successfully.");
		
		// Spawn local player
		SpawnPlayer(1);
	}

	public void JoinGame(string ip = "127.0.0.1", int port = 25565)
	{
		Error error = _peer.CreateClient(ip, port);
		if (error != Error.Ok)
		{
			GD.PrintErr($"Failed to create client: {error}");
			return;
		}
		Multiplayer.MultiplayerPeer = _peer;
		GD.Print("Client started, attempting to connect...");
	}

	private void OnPeerConnected(long id)
	{
		GD.Print($"Player {id} connected.");
		if (Multiplayer.IsServer())
		{
			SpawnPlayer((int)id);
		}
	}

	private void OnPeerDisconnected(long id)
	{
		GD.Print($"Player {id} disconnected.");
		if (Multiplayer.IsServer())
		{
			Node playerNode = GetNodeOrNull(id.ToString());
			if (playerNode != null)
			{
				playerNode.QueueFree();
			}
		}
	}

	private void SpawnPlayer(int id)
	{
		if (PlayerScene == null)
		{
			GD.PrintErr("PlayerScene is not assigned in NetworkManager.");
			return;
		}

		Player player = PlayerScene.Instantiate<Player>();
		player.Name = id.ToString();
		
		// Spawn players slightly above the floor and randomize X/Z slightly to prevent overlapping
		float randomX = (float)GD.RandRange(-2.0, 2.0);
		float randomZ = (float)GD.RandRange(-2.0, 2.0);
		player.Position = new Vector3(randomX, 2.0f, randomZ);
		
		AddChild(player);
	}
}
