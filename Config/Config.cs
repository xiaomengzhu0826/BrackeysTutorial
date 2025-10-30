using Godot;
using System;

public partial class Config : Node
{
    public override void _Ready()
    {
        // 修改窗口大小
        ProjectSettings.SetSetting("display/window/size/viewport_width", 1280);
        ProjectSettings.SetSetting("display/window/size/viewport_height", 720);

        // 像素风游戏用viewport
        // UI 自适应需求较多时，不是像素风的 2D 游戏用Canvas_item
        ProjectSettings.SetSetting("display/window/stretch/mode", "viewport"); 
        ProjectSettings.SetSetting("display/window/stretch/aspect", "keep");   

        ProjectSettings.SetSetting("editor/naming/node_name_casing", "PascalCase");  
        ProjectSettings.SetSetting("editor/naming/scene_name_casing", "PascalCase");  
        ProjectSettings.SetSetting("editor/naming/script_name_casing", "PascalCase");  

        ProjectSettings.SetSetting("rendering/textures/canvas_textures/default_texture_filter", "Nearest");  

        // 保存到 project.godot，永久生效
        ProjectSettings.Save();

        GD.Print("✅ 已永久修改项目设置（保存到 project.godot）");
    }
}
