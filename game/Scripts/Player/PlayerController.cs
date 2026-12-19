using Godot;

public partial class PlayerController : CharacterBody3D
{
    [Export] public float WalkSpeed = 5.0f;
    [Export] public float SprintSpeed = 8.0f;
    [Export] public float JumpVelocity = 5.0f;
    [Export] public float MouseSensitivity = 0.0022f;

    private Node3D _head;
    private RayCast3D _ray;
    private Label _status;
    private int _collected;

    public override void _Ready()
    {
        _head = GetNode<Node3D>("Head");
        _ray = GetNode<RayCast3D>("Head/Camera3D/RayCast3D");
        _status = GetNode<Label>("/root/Main/Hud/Status");
        Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);
            _head.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
            var headRotation = _head.Rotation;
            headRotation.X = Mathf.Clamp(headRotation.X, -Mathf.Pi / 2f, Mathf.Pi / 2f);
            _head.Rotation = headRotation;
        }
        if (@event.IsActionPressed("pause"))
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
                ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;
        if (!IsOnFloor()) velocity.Y -= 20f * (float)delta;
        if (Input.IsActionJustPressed("jump") && IsOnFloor()) velocity.Y = JumpVelocity;

        Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        Vector3 direction = (Transform.Basis * new Vector3(input.X, 0, input.Y)).Normalized();
        float speed = Input.IsActionPressed("sprint") ? SprintSpeed : WalkSpeed;
        Vector2 planar = new Vector2(direction.X, direction.Z) * speed;
        velocity.X = planar.X;
        velocity.Z = planar.Y;
        Velocity = velocity;
        MoveAndSlide();

        if (Input.IsActionJustPressed("interact") && _ray.IsColliding())
        {
            Node collider = _ray.GetCollider() as Node;
            if (collider != null && collider.Name.ToString().Contains("Fragment"))
            {
                collider.QueueFree();
                _collected++;
            }
        }
        if (_status != null)
            _status.Text = $"WASD move | Shift sprint | E collect | Left mouse mine | Resources: {_collected}";
    }
}
