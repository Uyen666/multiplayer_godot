using Godot;

public partial class Flashlight : SpotLight3D
{
	[Export] public float MaxBattery = 100.0f;
	[Export] public float DrainRate = 5.0f; // Battery per second
	
	public float CurrentBattery { get; private set; }
	
	public bool IsOn { get; private set; } = false;

	public override void _Ready()
	{
		CurrentBattery = MaxBattery;
		Visible = IsOn;
	}

	public override void _Process(double delta)
	{
		if (IsOn)
		{
			CurrentBattery -= DrainRate * (float)delta;
			CurrentBattery = Mathf.Max(CurrentBattery, 0f);

			if (CurrentBattery <= 0f)
			{
				TurnOff();
			}
		}
	}

	public override void _Input(InputEvent @event)
	{
		// Ensure only the local player can control their own flashlight
		if (!IsMultiplayerAuthority()) return;

		if (@event.IsActionPressed("toggle_flashlight"))
		{
			if (IsOn)
				TurnOff();
			else if (CurrentBattery > 0f)
				TurnOn();
		}
	}

	public void TurnOn()
	{
		IsOn = true;
		Visible = true;
	}

	public void TurnOff()
	{
		IsOn = false;
		Visible = false;
	}

	public void RefillBattery(float amount)
	{
		CurrentBattery += amount;
		CurrentBattery = Mathf.Min(CurrentBattery, MaxBattery);
	}
}
