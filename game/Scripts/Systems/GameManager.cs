using Godot;

public partial class GameManager : Node
{
    [Export] public int TargetFragments = 12;
    private int _collected;

    public override void _Ready()
    {
        GetNode<Label>("/root/Main/Hud/Mode").Text = "STORY MODE — Industrial Trial";
        GetNode<Label>("/root/Main/Hud/Objective").Text = "Objective: collect egg fragments and investigate the lab";
        DisplayServer.WindowSetTitle("Rude Crack — Functional Prototype");
    }

    public void OnFragmentCollected()
    {
        _collected++;
        if (_collected >= TargetFragments)
            GetNode<Label>("/root/Main/Hud/Objective").Text = "Objective complete — extraction unlocked";
    }
}
