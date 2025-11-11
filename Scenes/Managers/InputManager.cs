using Godot;
using System;
using System.Collections.Generic;

public partial class InputManager : Node
{
    public static InputManager Instance { get; private set; }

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

    public enum ControlScheme
    {
        P1,
        P2
    }

    //InputManager.IsActionJustPressed(UtilManager.ControlScheme.P1, InputManager.InputType.TOOL_FORWARD)
    public enum InputType
    {
        LEFT, RIGHT, UP, DOWN,
        PAN_LEFT, PAN_RIGHT, PAN_UP, PAN_DOWN,
        ESCAPE,
        JUMP,
        ATTACK,
        DEFEND,
    }

    public static readonly Dictionary<ControlScheme, Dictionary<InputType, string>> INPUT_MAP = new()
    {
        {
            ControlScheme.P1, new Dictionary<InputType, string>
            {
                { InputType.LEFT, "p1_left" },
                { InputType.RIGHT, "p1_right" },
                { InputType.UP, "p1_up" },
                { InputType.DOWN, "p1_down" },
                { InputType.JUMP, "p1_jump" },
                { InputType.PAN_LEFT, "p1_pan_left" },
                { InputType.PAN_RIGHT, "p1_pan_right" },
                { InputType.PAN_UP, "p1_pan_up" },
                { InputType.PAN_DOWN, "p1_pan_down" },
                { InputType.ESCAPE, "ui_cancel" },
                { InputType.ATTACK, "p1_attack" },
                { InputType.DEFEND, "p1_defend" },
            }
        },
        {
            ControlScheme.P2, new Dictionary<InputType, string>
            {
                { InputType.LEFT, "p2_left" },
                { InputType.RIGHT, "p2_right" },
                { InputType.UP, "p2_up" },
                { InputType.DOWN, "p2_down" },
            }
        },
    };

    public static Vector2 GetInputVector(ControlScheme scheme)
    {
        Dictionary<InputType, string> map = INPUT_MAP[scheme];
        return Input.GetVector(map[InputType.LEFT], map[InputType.RIGHT], map[InputType.UP], map[InputType.DOWN]);
    }

    public static Vector2 GetPanVector(ControlScheme scheme)
    {
        Dictionary<InputType, string> map = INPUT_MAP[scheme];
        return Input.GetVector(map[InputType.PAN_LEFT], map[InputType.PAN_RIGHT], map[InputType.PAN_UP], map[InputType.PAN_DOWN]);
    }

    public static bool IsActionPressed(ControlScheme scheme, InputType action)
    {
        return Input.IsActionPressed(INPUT_MAP[scheme][action]);
    }

    public static bool IsActionJustPressed(ControlScheme scheme, InputType action)
    {
        return Input.IsActionJustPressed(INPUT_MAP[scheme][action]);
    }

    public static bool IsActionJustReleased(ControlScheme scheme, InputType action)
    {
        return Input.IsActionJustReleased(INPUT_MAP[scheme][action]);
    }

    public static float GetHorizontalAxis(ControlScheme scheme, InputType inputTypeLeft, InputType inputTypeRight)
    {
        Dictionary<InputType, string> map = INPUT_MAP[scheme];
        return Input.GetAxis(map[inputTypeLeft], map[inputTypeRight]);
    }
}
