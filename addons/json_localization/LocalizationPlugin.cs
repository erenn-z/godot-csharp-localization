#if TOOLS

using Godot;

[Tool]
public partial class LocalizationPlugin : EditorPlugin
{
    private const string AutoloadName = "Localization";
    private const string AutoloadPath = "res://addons/json_localization/Localization.cs";

    public override void _EnterTree()
    {
        AddAutoloadSingleton(AutoloadName, AutoloadPath);
    }

    public override void _ExitTree()
    {
        RemoveAutoloadSingleton(AutoloadName);
    }
}
#endif