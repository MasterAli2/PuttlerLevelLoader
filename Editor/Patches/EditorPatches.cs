using System.Reflection;
using Il2Cpp;

public static class EditorPatches
{
    public static MethodInfo DisableFunctionWhileEditorActivePrefixMethod = typeof(EditorPatches).GetMethod(nameof(DisableFunctionWhileEditorActivePrefixMethodImpl))!;
    public static MethodInfo DisableFunctionWhileInEditorPrefixMethod = typeof(EditorPatches).GetMethod(nameof(DisableFunctionWhileInEditorMethodImpl))!;
    public static void Patch(HarmonyLib.Harmony harmonyInstance)
    {
        DisableFunctionWhileEditorActive(harmonyInstance, typeof(ToolController).GetMethod(nameof(ToolController.SpawnTool))!);
        DisableFunctionWhileEditorActive(harmonyInstance, typeof(ToolController).GetMethod(nameof(ToolController.DestroyTool))!);
        DisableFunctionWhileEditorActive(harmonyInstance, typeof(ToolController).GetMethod(nameof(ToolController.LiftTool))!);

        DisableFunctionWhileEditorActive(harmonyInstance, typeof(ToolController).GetMethod(nameof(ToolController.RotateRight))!);
        DisableFunctionWhileEditorActive(harmonyInstance, typeof(ToolController).GetMethod(nameof(ToolController.RotateLeft))!);

        DisableFunctionWhileInEditor(harmonyInstance, typeof(ToolController).GetMethod(nameof(ToolController.ScrollWheelRotate))!);
        DisableFunctionWhileInEditor(harmonyInstance, typeof(SceneReloader).GetMethod(nameof(SceneReloader.ReloadCurrentScene))!);
    }

    public static void DisableFunctionWhileEditorActive(HarmonyLib.Harmony harmonyInstance, MethodInfo target)
    {
        harmonyInstance.Patch(target, prefix: new(DisableFunctionWhileEditorActivePrefixMethod));
    }
    public static void DisableFunctionWhileInEditor(HarmonyLib.Harmony harmonyInstance, MethodInfo target)
    {
        harmonyInstance.Patch(target, prefix: new(DisableFunctionWhileInEditorPrefixMethod));
    }

    public static bool DisableFunctionWhileEditorActivePrefixMethodImpl()
    {
        return !EditorManager.isActiveStatic;
    }
    public static bool DisableFunctionWhileInEditorMethodImpl()
    {
        return !EditorManager.inEditorStatic;
    }
}
