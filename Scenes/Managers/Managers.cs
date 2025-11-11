using Godot;
using System;

public partial class Managers : Node
{
    public static Managers Instance {get;private set;}

    public override void _Ready()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            QueueFree();
        }
    }


}
