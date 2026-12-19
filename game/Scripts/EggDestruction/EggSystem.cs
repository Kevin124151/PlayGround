using Godot;

public partial class EggSystem : Node3D
{
    [Export] public float Health = 100f;
    [Export] public float MineRadius = 1.25f;

    private Node3D _egg;
    private MeshInstance3D _meshInstance;

    public override void _Ready()
    {
        _egg = GetNode<Node3D>("Egg");
        _meshInstance = GetNode<MeshInstance3D>("Egg/MeshInstance3D");
    }

    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("attack") && Health > 0)
            Mine();
    }

    public void Mine()
    {
        Health = Mathf.Max(0, Health - 8f);
        var scale = 0.15f + 0.85f * (Health / 100f);
        _egg.Scale = new Vector3(scale, scale, scale);

        var fragment = new RigidBody3D();
        fragment.Name = "EggFragment";
        var mesh = new MeshInstance3D { Mesh = new SphereMesh { Radius = 0.12f, Height = 0.24f } };
        var shape = new CollisionShape3D { Shape = new SphereShape3D { Radius = 0.12f } };
        fragment.AddChild(mesh);
        fragment.AddChild(shape);
        var material = new StandardMaterial3D { AlbedoColor = new Color(0.9f, 0.82f, 0.58f), Roughness = 0.7f };
        mesh.MaterialOverride = material;
        fragment.Position = _egg.Position + new Vector3(GD.Randf() - 0.5f, 1.5f, GD.Randf() - 0.5f);
        AddChild(fragment);
        fragment.ApplyImpulse(new Vector3((GD.Randf()-.5f)*2f, 2f, (GD.Randf()-.5f)*2f));

        if (Health <= 0)
        {
            _egg.Visible = false;
            GD.Print("Egg shell removed — deeper layer event");
        }
    }
}
