using Godot;
using System;

public partial class Player : CharacterBody3D
{
	[Export] private InputManager.ControlScheme _currentControler = InputManager.ControlScheme.P1;

	[ExportGroup("Camera")]
	[Export] private float _sensitivity = 0.25f;
	

	[ExportGroup("Movement")]
	[Export] private float _moveSpeed = 8.0f;
	[Export] private float _acceleration = 20.0f;

	//Node
	private Node3D _pivot;
	private Camera3D _playerCamera;
	private Node3D _playerSkin;

	private Vector2 _cameraInputDirection;
	private Vector3 _lastMovementDirection;
	

	public override void _EnterTree()
	{
		_pivot = GetNode<Node3D>("CameraOrigin");
		_playerSkin = GetNode<Node3D>("PlayerSkin");
		_playerCamera = GetNode<Camera3D>("%PlayerCamera");
	}

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}
	
	public override void _Input(InputEvent @event)
	{
		if (InputManager.IsActionJustPressed(InputManager.ControlScheme.P1, InputManager.InputType.ESCAPE))
		{
			Input.MouseMode = Input.MouseModeEnum.Visible;
		}
		if (InputManager.IsActionJustPressed(InputManager.ControlScheme.P1, InputManager.InputType.ATTACK))
		{
			Input.MouseMode = Input.MouseModeEnum.Captured;
		}
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if(@event is InputEventMouseMotion motion && Input.MouseMode==Input.MouseModeEnum.Captured)
        {
			_cameraInputDirection = motion.ScreenRelative * _sensitivity;
        }
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 rawInput = InputManager.GetInputVector(InputManager.ControlScheme.P1);
		_pivot.Rotation += new Vector3(_cameraInputDirection.Y * (float)delta, 0, 0);
		_pivot.Rotation = new Vector3(Mathf.Clamp(_pivot.Rotation.X, -Mathf.Pi / 6.0f, Mathf.Pi / 3.0f),_pivot.Rotation.Y,_pivot.Rotation.Z);
		_pivot.Rotation -= new Vector3(0, _cameraInputDirection.X * (float)delta, 0);
		_cameraInputDirection = Vector2.Zero;
		var forward = _playerCamera.GlobalBasis.Z;
		var right = _playerCamera.GlobalBasis.X;

		var moveDirection = forward * rawInput.Y + right * rawInput.X;
		moveDirection.Y = 0;
		moveDirection = moveDirection.Normalized();
		Velocity = Velocity.MoveToward(moveDirection * _moveSpeed, _acceleration * (float)delta);
		MoveAndSlide();
	}
}
