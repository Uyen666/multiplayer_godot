using Godot;

public partial class MainMenu : Control
{
	[Export] 
	public NetworkManager NetworkManagerNode { get; set; }

	private Button _hostButton;
	private Button _joinButton;
	private LineEdit _ipLineEdit;

	public override void _Ready()
	{
		// Fetch the UI elements from the scene
		_hostButton = GetNode<Button>("VBoxContainer/HostButton");
		_joinButton = GetNode<Button>("VBoxContainer/JoinButton");
		_ipLineEdit = GetNode<LineEdit>("VBoxContainer/IPLineEdit");

		// Connect button signals to our methods
		_hostButton.Pressed += OnHostPressed;
		_joinButton.Pressed += OnJoinPressed;
		
		// Give focus to the host button for keyboard/controller support
		_hostButton.GrabFocus();
	}

	private void OnHostPressed()
	{
		if (NetworkManagerNode == null)
		{
			GD.PrintErr("NetworkManagerNode is not assigned in MainMenu!");
			return;
		}
		
		NetworkManagerNode.CreateGame();
		Hide(); // Hide the menu when the game starts
	}

	private void OnJoinPressed()
	{
		if (NetworkManagerNode == null)
		{
			GD.PrintErr("NetworkManagerNode is not assigned in MainMenu!");
			return;
		}

		string ip = string.IsNullOrEmpty(_ipLineEdit.Text) ? "127.0.0.1" : _ipLineEdit.Text;
		NetworkManagerNode.JoinGame(ip);
		Hide(); // Hide the menu when joining starts
	}
}
