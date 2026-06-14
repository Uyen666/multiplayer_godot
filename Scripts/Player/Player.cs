using Godot;

public partial class Player : CharacterBody3D
{
	[Export] public float WalkSpeed = 5.0f;
	[Export] public float SprintSpeed = 8.0f;
	[Export] public float JumpVelocity = 4.5f;
	[Export] public float MouseSensitivity = 0.002f;

	// Get the gravity from the project settings to be synced with RigidBody nodes.
	public float Gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();

	private Camera3D _camera;
	private Node3D _head;
	
	// Footsteps
	private double _footstepTimer = 0.0;
	[Export] public double FootstepIntervalWalk = 0.5;
	[Export] public double FootstepIntervalSprint = 0.3;

	private bool _hasLanded = false;

	public override void _EnterTree()
	{
		// For multiplayer synchronization, set authority to the peer ID (which is the node name).
		SetMultiplayerAuthority(int.Parse(Name));
	}

	public override void _Ready()
	{
		_camera = GetNode<Camera3D>("Head/Camera3D");
		_head = GetNode<Node3D>("Head");

		if (IsMultiplayerAuthority())
		{
			_camera.MakeCurrent();
			Input.MouseMode = Input.MouseModeEnum.Captured;

			// Client needs to initialize its OWN spawn position because it's the authority.
			// Otherwise it spawns at (0,0,0) inside the floor and overrides the Server's spawn location.
			float randomX = (float)GD.RandRange(-2.0, 2.0);
			float randomZ = (float)GD.RandRange(-2.0, 2.0);
			Position = new Vector3(randomX, 2.0f, randomZ);

			// Hide the local player's mesh to avoid blocking the camera
			MeshInstance3D mesh = GetNodeOrNull<MeshInstance3D>("MeshInstance3D");
			if (mesh != null)
			{
				mesh.Visible = false;
			}
		}
	}

	public override void _Input(InputEvent @event)
	{
		if (!IsMultiplayerAuthority()) return;

		// Toggle mouse visibility
		if (@event.IsActionPressed("ui_cancel"))
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		else if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left && mouseButton.Pressed)
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}

		if (@event is InputEventMouseMotion mouseMotion)
		{
			if (Input.MouseMode == Godot.Input.MouseModeEnum.Captured)
			{
				RotateY(-mouseMotion.Relative.X * MouseSensitivity);
				_head.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
				
				Vector3 headRot = _head.Rotation;
				headRot.X = Mathf.Clamp(headRot.X, Mathf.DegToRad(-89f), Mathf.DegToRad(89f));
				_head.Rotation = headRot;
			}
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!IsMultiplayerAuthority()) return;

		Vector3 velocity = Velocity;

		if (!_hasLanded)
		{
			// Instead of TestMove (which might accidentally hit another player's collision box and trigger early),
			// we gently move down at a very slow speed until IsOnFloor() becomes true.
			// This ensures we don't fall into the void while the floor is loading.
			if (IsOnFloor())
			{
				_hasLanded = true;
			}
			else
			{
				velocity.Y = -0.1f;
			}
		}

		if (_hasLanded)
		{
			// Add the gravity.
			if (!IsOnFloor())
				velocity.Y -= Gravity * (float)delta;

			// Handle Jump.
			if (Input.IsActionJustPressed("jump") && IsOnFloor())
				velocity.Y = JumpVelocity;
		}

		// Get the input direction and handle the movement/deceleration.
		Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		
		bool isSprinting = Input.IsActionPressed("sprint");
		float currentSpeed = isSprinting ? SprintSpeed : WalkSpeed;

		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * currentSpeed;
			velocity.Z = direction.Z * currentSpeed;

			// Handle footsteps
			if (IsOnFloor())
			{
				_footstepTimer -= delta;
				if (_footstepTimer <= 0)
				{
					PlayFootstep();
					_footstepTimer = isSprinting ? FootstepIntervalSprint : FootstepIntervalWalk;
				}
			}
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, currentSpeed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, currentSpeed);
			if (_hasLanded)
			{
				_footstepTimer = 0; // reset timer when stopped
			}
		}

		Velocity = velocity;
		MoveAndSlide();
	}

	private void PlayFootstep()
	{
		// Placeholder for footstep audio logic
	}
}
