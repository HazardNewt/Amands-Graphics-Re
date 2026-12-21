using System.Reflection;
using SPT.Reflection.Patching;

namespace AmandsGraphics.Patches;

public sealed class AmandsGraphicsPrismEffectsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(PrismEffects).GetMethod(nameof(PrismEffects.OnEnable));
    }

    [PatchPostfix]
    public static void PatchPostFix(ref PrismEffects __instance)
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        string cameraName = __instance.gameObject.name;
        UnityEngine.Debug.Log($"[AmandsGraphics] PrismEffects.OnEnable on '{cameraName}' in scene '{sceneName}'.");
        // Icebreaker uses the fallback Cam2 camera, so it is not named FPS Camera.
        bool isIcebreaker = sceneName.StartsWith("Icebreaker");
        if (cameraName == "FPS Camera" || isIcebreaker)
        {
            AmandsGraphicsPlugin.AmandsGraphicsClass.GraphicsMode = false;
            OnEnableAsync(__instance);
        }
    }

    private static async void OnEnableAsync(PrismEffects instance)
    {
        await Task.Delay(100);
        try
        {
            AmandsGraphicsPlugin.AmandsGraphicsClass.ActivateAmandsGraphics(instance.gameObject, instance);
            UnityEngine.Debug.Log("[AmandsGraphics] ActivateAmandsGraphics finished.");
        }
        catch (System.Exception e)
        {
            UnityEngine.Debug.LogError($"[AmandsGraphics] ActivateAmandsGraphics failed: {e}");
        }
    }
}
