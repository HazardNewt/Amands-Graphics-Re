using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityStandardAssets.ImageEffects;
using UnityEngine.SceneManagement;
using EFT.Weather;
using HarmonyLib;
using UnityEngine.Rendering;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine.UI;
using AmandsGraphics.Enums;
using NightVision = BSG.CameraEffects.NightVision;

namespace AmandsGraphics;

[DefaultExecutionOrder(32000)]
public class AmandsGraphicsClass : MonoBehaviour
{
    public static Player Player;
    public static EAimingMode aimingMode;
    public static List<TacticalComboVisualController> tacticalComboVisualControllers = new List<TacticalComboVisualController>();
    public static Dictionary<Light, float> registeredLights = new Dictionary<Light, float>();
    public static Dictionary<VolumetricLight, float> registeredVolumetricLights = new Dictionary<VolumetricLight, float>();
    private static GameObject FPSCamera;
    private static Camera FPSCameraCamera;
    private static PostProcessVolume FPSCameraPostProcessVolume;
    private static PostProcessLayer FPSCameraPostProcessLayer;
    private static UnityEngine.Rendering.PostProcessing.MotionBlur FPSCameraMotionBlur;
    private static UnityEngine.Rendering.PostProcessing.DepthOfField FPSCameraDepthOfField;
    private static UnityStandardAssets.ImageEffects.DepthOfField FPSCameraWeaponDepthOfField;
    public static SightComponent sightComponent;
    public static Transform backLens;

    public static GameObject ActiveUIScreen;
    private static GameObject AmandsToggleTextUIGameObject;
    private static RectTransform AmandsToggleTextUITransform;
    private static VerticalLayoutGroup AmandsToggleTextUIVerticalLayoutGroup;
    private static GameObject AmandsToggleTextGameObject;
    private static AmandsToggleText amandsToggleText;

    private static bool SurroundDepthOfField = false;
    private static bool UIDepthOfField = false;

    private static bool SurroundDepthOfFieldEnabled = false;
    private static float SurroundDepthOfFieldAnimation = 0f;
    private static float SurroundDepthOfFieldFocusDistance = 0f;

    public static bool CameraClassBlur = false;
    private static float UIDepthOfFieldAnimation = 0f;

    private static EWeaponDepthOfFieldState weaponDepthOfFieldState;
    private static float WeaponDepthOfFieldFocalLength = 0f;
    private static float WeaponDepthOfFieldMaxBlurSize = 0f;

    private static GameObject OpticCamera;
    public static Camera OpticCameraCamera;
    private static PostProcessLayer OpticCameraPostProcessLayer;
    private static UnityEngine.Rendering.PostProcessing.DepthOfField OpticCameraDepthOfField;
    public static ThermalVision OpticCameraThermalVision;
    private static bool OpticDOFEnabled;
    private static float OpticDOFAnimation;
    private static float OpticDOFFocusDistance;
    private static float OpticDOFFocusDistanceAnimation;
    private static RaycastHit hit;
    private static RaycastHit foliageHit;
    private static LayerMask LowLayerMask;
    private static LayerMask HighLayerMask;
    private static LayerMask FoliageLayerMask;
    private static Transform TargetCollider;
    private static Vector3 TargetLocal;
    private static AnimationCurve ApertureAnimationCurve;
    public static bool HoldingBreath = false;

    public static AmandsHitEffectClass amandsHitEffectClass;
    public static FastBlur fastBlur;
    public static UnityEngine.Rendering.PostProcessing.ChromaticAberration FPSCameraChromaticAberration;
    public static float ChromaticAberrationAnimation = 0.0f;
    public static float ChromaticAberrationIntensity = 0.0f;

    private static WeatherController weatherController;
    private static ToDController toDController;
    private static TOD_Sky tOD_Sky;
    private static CC_Sharpen FPSCameraCC_Sharpen;
    private static Dictionary<BloomAndFlares, float> FPSCameraBloomAndFlares = new Dictionary<BloomAndFlares, float>();
    private static PrismEffects FPSCameraPrismEffects;
    private static CC_Vintage FPSCameraCC_Vintage;
    private static ColorCorrectionCurves FPSCameraColorCorrectionCurves;
    public static NightVision FPSCameraNightVision;
    public static float defaultNightVisionNoiseIntensity;
    private static HBAO FPSCameraHBAO;
    public static HBAO_Core.AOSettings FPSCameraHBAOAOSettings;
    public static HBAO_Core.ColorBleedingSettings FPSCameraHBAOColorBleedingSettings;
    public static string scene;
    private static LevelSettings levelSettings;
    private static Vector3 defaulttoneValues;
    private static Vector3 defaultsecondaryToneValues;
    private static bool defaultuseLut;
    private static float defaultrampOffsetR;
    private static float defaultrampOffsetG;
    private static float defaultrampOffsetB;
    private static bool defaultFPSCameraSharpen;
    private static bool defaultFPSCameraWeaponDepthOfField;
    private static float defaultFPSCameraWeaponDepthOfFieldAperture;
    private static float defaultFPSCameraWeaponDepthOfFieldFocalLength;
    private static float defaultFPSCameraWeaponDepthOfFieldFocalSize;
    private static float defaultFPSCameraWeaponDepthOfFieldMaxBlurSize;
    private static UnityStandardAssets.ImageEffects.DepthOfField.BlurSampleCount defaultFPSCameraWeaponDepthOfFieldBlurSampleCount;
    private static bool defaultFPSCameraCC_Vintage;
    private static bool defaultFPSCameraColorCorrectionCurves;
    private static Color defaultSkyColor;
    private static Color defaultEquatorColor;
    private static Color defaultGroundColor;
    private static Color defaultNightVisionSkyColor;
    private static Color defaultNightVisionEquatorColor;
    private static Color defaultNightVisionGroundColor;
    public static HBAO_Core.AOSettings defaultFPSCameraHBAOAOSettings;
    public static HBAO_Core.ColorBleedingSettings defaultFPSCameraHBAOColorBleedingSettings;
    private static GradientColorKey[] gradientColorKeys = { };
    private static GradientColorKey[] defaultGradientColorKeys = { };
    private static bool defaultLightsUseLinearIntensity;
    private static AnimationCurve defaultAmbientContrast;
    private static AnimationCurve NightAmbientContrast;
    private static AnimationCurve NVGAmbientContrast;
    private static AnimationCurve defaultAmbientBrightness;
    private static float defaultLightIntensity;
    private static float defaultSunMeshBrightness;
    private static float defaultScatteringBrightnessMultiplier;

    private static Dictionary<string, string> sceneLevelSettings = new Dictionary<string, string>();

    public static bool NVG = false;

    public bool GraphicsMode = false;

    public void Awake()
    {
        LowLayerMask = LayerMask.GetMask("Terrain", "LowPolyCollider", "HitCollider");
        HighLayerMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider");
        FoliageLayerMask = LayerMask.GetMask("Terrain", "HighPolyCollider", "HitCollider", "Foliage");
    }

    public void Start()
    {
        AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Class Start running.");
        sceneLevelSettings.Add("Sandbox_Scripts", "---Sandbox_ levelsettings ---");
        sceneLevelSettings.Add("City_Scripts", "---City_ levelsettings ---");
        sceneLevelSettings.Add("Laboratory_Scripts", "---Laboratory_levelsettings---");
        sceneLevelSettings.Add("custom_Scripts", "---Custom_levelsettings---");
        sceneLevelSettings.Add("Factory_Rework_Day_Scripts", "---FactoryDay_levelsettings---");
        sceneLevelSettings.Add("Factory_Rework_Night_Scripts", "---FactoryDay_levelsettings---");
        sceneLevelSettings.Add("Lighthouse_Scripts", "---Lighthouse_levelsettings---");
        sceneLevelSettings.Add("Shopping_Mall_Scripts", "---Interchange_levelsettings---");
        sceneLevelSettings.Add("woods_Scripts", "---Woods_levelsettings---");
        sceneLevelSettings.Add("Reserve_Base_Scripts", "---Reserve_levelsettings---");
        sceneLevelSettings.Add("shoreline_scripts", "---ShoreLine_levelsettings---");
        sceneLevelSettings.Add("Icebreaker_Scripts", "---Icebreaker_ levelsettings ---");
        sceneLevelSettings.Add("Terminal_Scripts", "---Terminal_levelsettings ---");
        sceneLevelSettings.Add("Labyrinth_Scripts", "---Labyrinth_levelsettings---");
        sceneLevelSettings.Add("default", "!settings");

        AmandsGraphicsPlugin.MotionBlur.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.MotionBlurSampleCount.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.MotionBlurShutterAngle.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HBAO.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HBAOIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HBAOSaturation.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HBAOAlbedoMultiplier.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsHBAOIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsHBAOSaturation.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsHBAOAlbedoMultiplier.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.SurroundDepthOfField.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.DOFKernelSize.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.UIDepthOfField.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WeaponDepthOfField.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WeaponDOFAperture.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WeaponDOFBlurSampleCount.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.OpticDepthOfField.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.OpticDOFAperture1x.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.OpticDOFAperture2x.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.OpticDOFAperture4x.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.OpticDOFAperture6x.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.OpticDOFKernelSize.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.Flashlight.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.NVG.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NVGTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NVGAmbientContrast.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeNVGAmbientContrast.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NVGNoiseIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeNVGNoiseIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NVGOriginalSkyColor.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeNVGOriginalSkyColor.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NVGOriginalColor.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NVGMoonLightIntensity.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.NightAmbientLight.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NightAmbientContrast.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeNightAmbientContrast.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.MysticalGlow.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.MysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.GroundZeroMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.StreetsMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.CustomsMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LighthouseMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WoodsMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ReserveMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.HealthEffectHit.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.SunMeshBrightness.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.SkyBrightness.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.Brightness.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.Tonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.UseBSGLUT.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.BloomIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.UseBSGCC_Vintage.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.UseBSGCC_Sharpen.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.UseBSGColorCorrectionCurves.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LightsUseLinearIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.SunColor.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.SkyColor.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.GroundZeroTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.StreetsTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.CustomsTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryNightTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LighthouseTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WoodsTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ReserveTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ShorelineTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HideoutTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.IcebreakerTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.IcebreakerOverrideAmbient.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.IcebreakerMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.TerminalTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.TerminalOverrideAmbient.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.TerminalMysticalGlowIntensity.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabyrinthTonemap.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.NightAmbientLift.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabyrinthMysticalGlowIntensity.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.GroundZeroACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.GroundZeroACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.StreetsACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.StreetsACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.CustomsACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.CustomsACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryNightACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryNightACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LighthouseACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LighthouseACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WoodsACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WoodsACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ReserveACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ReserveACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ShorelineACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ShorelineACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HideoutACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HideoutACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.IcebreakerACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.IcebreakerACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.TerminalACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.TerminalACESS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabyrinthACES.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabyrinthACESS.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.GroundZeroFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.GroundZeroFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.StreetsFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.StreetsFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabsFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.CustomsFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.CustomsFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryNightFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.FactoryNightFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LighthouseFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LighthouseFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.InterchangeFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WoodsFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.WoodsFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ReserveFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ReserveFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ShorelineFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.ShorelineFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HideoutFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.HideoutFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.IcebreakerFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.IcebreakerFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.TerminalFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.TerminalFilmicS.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabyrinthFilmic.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LabyrinthFilmicS.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.HideoutSkyColor.SettingChanged += SettingsUpdated;

        AmandsGraphicsPlugin.LightColorIndex0.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LightColorIndex1.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LightColorIndex2.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LightColorIndex3.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LightColorIndex4.SettingChanged += SettingsUpdated;
        AmandsGraphicsPlugin.LightColorIndex5.SettingChanged += SettingsUpdated;

        Camera.onPostRender += AmandsOnPostRender;
        Camera.onPreCull += AmandsOnPreCull;

        ApertureAnimationCurve = new AnimationCurve(
            new Keyframe(1f, AmandsGraphicsPlugin.OpticDOFAperture1x.Value),
            new Keyframe(2f, AmandsGraphicsPlugin.OpticDOFAperture2x.Value),
            new Keyframe(4f, AmandsGraphicsPlugin.OpticDOFAperture4x.Value),
            new Keyframe(6f, AmandsGraphicsPlugin.OpticDOFAperture6x.Value));

        NightAmbientContrast = new AnimationCurve(new Keyframe(-0.2522f, AmandsGraphicsPlugin.NightAmbientContrast.Value), new Keyframe(-0.1261f, 1.15f));
        NVGAmbientContrast = new AnimationCurve(new Keyframe(0f, AmandsGraphicsPlugin.NVGAmbientContrast.Value));
    }
    private float fallbackActivationTimer;
    private System.Collections.IEnumerator PrismStateProbe()
    {
        float[] delays = { 0.5f, 3f, 10f };
        foreach (float delay in delays)
        {
            yield return new WaitForSecondsRealtime(delay);
            LogPrismState();
        }
    }
    private static string ReadPrismField(PrismEffects prism, string fieldName)
    {
        System.Reflection.FieldInfo field = typeof(PrismEffects).GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
        return field == null ? "n/a" : System.Convert.ToString(field.GetValue(prism));
    }
    private void LogPrismState()
    {
        PrismEffects prism = FPSCameraPrismEffects;
        if (prism == null)
        {
            AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Prism probe: the PrismEffects reference is gone.");
            return;
        }
        System.Text.StringBuilder text = new System.Text.StringBuilder();
        text.Append("enabled=" + prism.enabled + " activeAndEnabled=" + prism.isActiveAndEnabled + " useTonemap=" + ReadPrismField(prism, "useTonemap") + " useExposure=" + ReadPrismField(prism, "useExposure") + " tonemapType=" + prism.tonemapType + " toneValues=" + prism.toneValues + " secondary=" + prism.secondaryToneValues + " brightnessSetting=" + AmandsGraphicsPlugin.Brightness.Value + ". ");
        foreach (string fieldName in new string[] { "m_Shader", "m_Material", "m_Shader2", "m_Material2", "m_Shader3", "m_Material3", "m_AOShader", "m_AOMaterial" })
        {
            System.Reflection.FieldInfo field = typeof(PrismEffects).GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            object value = field != null ? field.GetValue(prism) : null;
            string state = field == null ? "no such field" : (value == null ? "NULL" : "set");
            if (value is Shader shader) state += (shader.isSupported ? ", supported" : ", NOT supported");
            text.Append(fieldName + "=" + state + " ");
        }
        Camera camera = prism.GetComponent<Camera>();
        if (camera != null)
        {
            text.Append("| camera enabled=" + camera.enabled + " allowHDR=" + camera.allowHDR + " targetTexture=" + (camera.targetTexture != null) + " renderingPath=" + camera.actualRenderingPath + " ");
        }
        MonoBehaviour[] behaviours = prism.GetComponents<MonoBehaviour>();
        int index = System.Array.IndexOf(behaviours, prism);
        text.Append("| prism is component " + index + " of " + behaviours.Length);
        AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Prism probe: " + text);
    }
    private bool graphicsToggledOffByUser;
    private static bool ambientTouched = false;
    private static Color lastWrittenAmbient;
    private static bool skyScatterTouched = false;
    private static float skyScatterBaseline;
    private static float lastWrittenScatter;
    private static string lastTonemapLog = "";
    private float lateResolveTime = 0f;
    private static HashSet<string> failedSections = new HashSet<string>();
    private float fallbackStatusTimer;
    private bool updateLogged;
    private void TryFallbackActivation()
    {
        if (!updateLogged)
        {
            updateLogged = true;
            AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Update is running.");
        }
        if (FPSCamera != null) return;
        fallbackActivationTimer += Time.unscaledDeltaTime;
        if (fallbackActivationTimer < 1f) return;
        fallbackActivationTimer = 0f;
        // The PrismEffects OnEnable hook can miss custom maps, so look for the camera directly.
        GameObject cameraObject = GameObject.Find("FPS Camera");
        PrismEffects prismEffects = cameraObject != null ? cameraObject.GetComponent<PrismEffects>() : null;
        fallbackStatusTimer += 1f;
        if (fallbackStatusTimer >= 10f)
        {
            fallbackStatusTimer = 0f;
            AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Waiting for activation in scene '" + SceneManager.GetActiveScene().name + "', FPS Camera found: " + (cameraObject != null) + ", PrismEffects found: " + (prismEffects != null) + ".");
        }
        if (cameraObject == null || prismEffects == null) return;
        AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Fallback activation on the FPS Camera.");
        try
        {
            ActivateAmandsGraphics(cameraObject, prismEffects);
        }
        catch (System.Exception e)
        {
            AmandsGraphicsPlugin.Log.LogError("[AmandsGraphics] Fallback activation failed: " + e);
        }
    }
    public void Update()
    {
        // This component runs after the other scripts, so the sun and sky values are written after the game has written its own this frame.
        ReassertSunSky();
        TryFallbackActivation();
        LateResolveTick();
        if (Input.GetKeyDown(AmandsGraphicsPlugin.GraphicsToggle.Value.MainKey) && (!Input.GetKey(KeyCode.LeftShift)) && FPSCamera != null)
        {
            if (GraphicsMode)
            {
                GraphicsMode = false;
                graphicsToggledOffByUser = true;
                ResetGraphics();
            }
            else
            {
                GraphicsMode = true;
                graphicsToggledOffByUser = false;
                UpdateAmandsGraphics();
            }
            AmandsToggleText(GraphicsMode);
        }
        if (Input.GetKeyDown(AmandsGraphicsPlugin.GraphicsToggle.Value.MainKey) && Input.GetKey(KeyCode.LeftShift) && FPSCamera != null && GraphicsMode)
        {
            switch (AmandsGraphicsPlugin.DebugMode.Value)
            {
                case EDebugMode.Flashlight:
                    AmandsGraphicsPlugin.Flashlight.Value = AmandsGraphicsPlugin.Flashlight.Value == EEnabledFeature.On ? EEnabledFeature.Off : EEnabledFeature.On;
                    break;
                case EDebugMode.NVG:
                    AmandsGraphicsPlugin.NVG.Value = AmandsGraphicsPlugin.NVG.Value == EEnabledFeature.On ? EEnabledFeature.Off : EEnabledFeature.On;
                    break;
                case EDebugMode.NVGOriginalColor:
                    AmandsGraphicsPlugin.NVGOriginalColor.Value = !AmandsGraphicsPlugin.NVGOriginalColor.Value;
                    break;
                case EDebugMode.NightAmbientLight:
                    AmandsGraphicsPlugin.NightAmbientLight.Value = AmandsGraphicsPlugin.NightAmbientLight.Value == EEnabledFeature.On ? EEnabledFeature.Off : EEnabledFeature.On;
                    break;
                case EDebugMode.HBAO:
                    AmandsGraphicsPlugin.HBAO.Value = AmandsGraphicsPlugin.HBAO.Value == EEnabledFeature.On ? EEnabledFeature.Off : EEnabledFeature.On;
                    break;
                case EDebugMode.MysticalGlow:
                    AmandsGraphicsPlugin.MysticalGlow.Value = AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On ? EEnabledFeature.Off : EEnabledFeature.On;
                    break;
                case EDebugMode.DefaultToACES:
                    switch (AmandsGraphicsPlugin.Tonemap.Value)
                    {
                        case EGlobalTonemap.Default:
                            AmandsGraphicsPlugin.Tonemap.Value = EGlobalTonemap.ACES;
                            break;
                        case EGlobalTonemap.ACES:
                            AmandsGraphicsPlugin.Tonemap.Value = EGlobalTonemap.Default;
                            break;
                    }
                    UpdateAmandsGraphics();
                    break;
                case EDebugMode.DefaultToFilmic:
                    switch (AmandsGraphicsPlugin.Tonemap.Value)
                    {
                        case EGlobalTonemap.Default:
                            AmandsGraphicsPlugin.Tonemap.Value = EGlobalTonemap.Filmic;
                            break;
                        case EGlobalTonemap.Filmic:
                            AmandsGraphicsPlugin.Tonemap.Value = EGlobalTonemap.Default;
                            break;
                    }
                    UpdateAmandsGraphics();
                    break;
                case EDebugMode.ACESToFilmic:
                    switch (AmandsGraphicsPlugin.Tonemap.Value)
                    {
                        case EGlobalTonemap.ACES:
                            AmandsGraphicsPlugin.Tonemap.Value = EGlobalTonemap.Filmic;
                            break;
                        case EGlobalTonemap.Filmic:
                            AmandsGraphicsPlugin.Tonemap.Value = EGlobalTonemap.ACES;
                            break;
                    }
                    UpdateAmandsGraphics();
                    break;
                case EDebugMode.useLut:
                    AmandsGraphicsPlugin.UseBSGLUT.Value = !AmandsGraphicsPlugin.UseBSGLUT.Value;
                    break;
                case EDebugMode.CC_Vintage:
                    AmandsGraphicsPlugin.UseBSGCC_Vintage.Value = !AmandsGraphicsPlugin.UseBSGCC_Vintage.Value;
                    break;
                case EDebugMode.CC_Sharpen:
                    AmandsGraphicsPlugin.UseBSGCC_Sharpen.Value = !AmandsGraphicsPlugin.UseBSGCC_Sharpen.Value;
                    break;
                case EDebugMode.ColorCorrectionCurves:
                    AmandsGraphicsPlugin.UseBSGColorCorrectionCurves.Value = !AmandsGraphicsPlugin.UseBSGColorCorrectionCurves.Value;
                    break;
                case EDebugMode.LightsUseLinearIntensity:
                    AmandsGraphicsPlugin.LightsUseLinearIntensity.Value = !AmandsGraphicsPlugin.LightsUseLinearIntensity.Value;
                    break;
                case EDebugMode.SunColor:
                    AmandsGraphicsPlugin.SunColor.Value = !AmandsGraphicsPlugin.SunColor.Value;
                    break;
                case EDebugMode.SkyColor:
                    AmandsGraphicsPlugin.SkyColor.Value = !AmandsGraphicsPlugin.SkyColor.Value;
                    break;
            }
            //UpdateAmandsGraphics();
        }
        if ((AmandsGraphicsPlugin.SurroundDepthOfField.Value == EDepthOfField.HoldingBreathOnly || AmandsGraphicsPlugin.OpticDepthOfField.Value == EDepthOfField.HoldingBreathOnly) && Player != null)
        {
            HoldingBreath = Player.Physical.HoldingBreath;
        }
        if ((SurroundDepthOfField || UIDepthOfField) && FPSCameraDepthOfField != null)
        {
            SurroundDepthOfFieldEnabled = SurroundDepthOfField && (Player != null && Player.ProceduralWeaponAnimation != null && Player.ProceduralWeaponAnimation.IsAiming && OpticCamera != null && OpticCamera.activeSelf && Player.ProceduralWeaponAnimation.CurrentAimingMod != null &&
                Player.ProceduralWeaponAnimation.CurrentAimingMod.GetCurrentOpticZoom() > (AmandsGraphicsPlugin.SurroundDOFOpticZoom.Value - 0.1f) && sightComponent != null &&
                sightComponent == Player.ProceduralWeaponAnimation.CurrentAimingMod && Player.ProceduralWeaponAnimation.CurrentAimingMod.SelectedScopeIndex == 0 && (AmandsGraphicsPlugin.SurroundDepthOfField.Value == EDepthOfField.HoldingBreathOnly ? HoldingBreath : true));
            if (Player.IsLooking)
            {
                SurroundDepthOfFieldEnabled = false;
            }
            UIDepthOfFieldAnimation += (((UIDepthOfField && CameraClassBlur) ? 1f : 0f) - UIDepthOfFieldAnimation) * Time.deltaTime * AmandsGraphicsPlugin.UIDOFSpeed.Value;
            SurroundDepthOfFieldAnimation += ((SurroundDepthOfFieldEnabled ? 1f : 0f) - SurroundDepthOfFieldAnimation) * Time.deltaTime * AmandsGraphicsPlugin.SurroundDOFSpeed.Value;

            FPSCameraDepthOfField.aperture.value = Mathf.Lerp(Mathf.Lerp(AmandsGraphicsPlugin.SurroundDOFAperture.Value, AmandsGraphicsPlugin.UIDOFAperture.Value, UIDepthOfFieldAnimation), AmandsGraphicsPlugin.SurroundDOFAperture.Value, SurroundDepthOfFieldAnimation);
            FPSCameraDepthOfField.focusDistance.value = Mathf.Lerp(Mathf.Lerp(SurroundDepthOfFieldFocusDistance, AmandsGraphicsPlugin.UIDOFDistance.Value, UIDepthOfFieldAnimation), SurroundDepthOfFieldFocusDistance, SurroundDepthOfFieldAnimation);
            FPSCameraDepthOfField.focalLength.value = Mathf.Lerp(Mathf.Lerp(AmandsGraphicsPlugin.SurroundDOFFocalLengthOff.Value, AmandsGraphicsPlugin.UIDOFFocalLength.Value, UIDepthOfFieldAnimation), AmandsGraphicsPlugin.SurroundDOFFocalLength.Value, SurroundDepthOfFieldAnimation);
            FPSCameraDepthOfField.enabled.value = SurroundDepthOfFieldAnimation > 0.01f || UIDepthOfFieldAnimation > 0.01f;
        }
        if (AmandsGraphicsPlugin.OpticDepthOfField.Value != EDepthOfField.Off && OpticCameraDepthOfField != null)
        {
            switch (AmandsGraphicsPlugin.OpticDepthOfField.Value)
            {
                case EDepthOfField.On:
                    OpticDOFEnabled = (Player != null && Player.ProceduralWeaponAnimation != null && Player.ProceduralWeaponAnimation.CurrentAimingMod != null &&
                        Player.ProceduralWeaponAnimation.CurrentAimingMod.GetCurrentOpticZoom() > (AmandsGraphicsPlugin.OpticDOFOpticZoom.Value - 0.1f) && (OpticCameraThermalVision != null ? !OpticCameraThermalVision.enabled : true) && OpticCamera != null);
                    break;
                case EDepthOfField.HoldingBreathOnly:
                    OpticDOFEnabled = (Player != null && Player.ProceduralWeaponAnimation != null && Player.ProceduralWeaponAnimation.CurrentAimingMod != null &&
                        Player.ProceduralWeaponAnimation.CurrentAimingMod.GetCurrentOpticZoom() > (AmandsGraphicsPlugin.OpticDOFOpticZoom.Value - 0.1f) && (OpticCameraThermalVision != null ? !OpticCameraThermalVision.enabled : true) && OpticCamera != null && HoldingBreath);
                    break;
            }

            if (OpticDOFEnabled)
            {
                switch (AmandsGraphicsPlugin.OpticDOFRaycastQuality.Value)
                {
                    case ERaycastQuality.Low:
                        if (Physics.Raycast(OpticCamera.transform.position, OpticCamera.transform.forward, out hit, AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value, LowLayerMask, QueryTriggerInteraction.Ignore))
                        {
                            OpticDOFFocusDistance = hit.distance;
                        }
                        break;
                    case ERaycastQuality.High:
                        if (Physics.Raycast(OpticCamera.transform.position, OpticCamera.transform.forward, out hit, AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value, HighLayerMask, QueryTriggerInteraction.Ignore))
                        {
                            OpticDOFFocusDistance = hit.distance;
                            if (hit.distance > 2f && hit.collider.gameObject.layer == LayerMask.NameToLayer("HitCollider"))
                            {
                                TargetCollider = hit.collider.transform;
                                TargetLocal = TargetCollider.InverseTransformPoint(hit.point);
                            }
                        }
                        if (TargetCollider != null)
                        {
                            OpticDOFFocusDistance = Vector3.Distance(TargetCollider.TransformPoint(TargetLocal), OpticCamera.transform.position);
                            if ((Mathf.Abs(Mathf.Tan(Vector3.Angle(TargetCollider.TransformPoint(TargetLocal) - OpticCamera.transform.position, OpticCamera.transform.forward) * Mathf.Deg2Rad) * Vector3.Distance(TargetCollider.TransformPoint(TargetLocal), OpticCamera.transform.position)) > AmandsGraphicsPlugin.OpticDOFTargetDistance.Value / 100f) || Vector3.Distance(TargetCollider.TransformPoint(TargetLocal), OpticCamera.transform.position) < 1f)
                            {
                                TargetCollider = null;
                            }
                        }
                        break;
                    case ERaycastQuality.Foliage:
                        if (Physics.Raycast(OpticCamera.transform.position, OpticCamera.transform.forward, out hit, AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value, FoliageLayerMask, QueryTriggerInteraction.Collide))
                        {
                            OpticDOFFocusDistance = hit.distance;
                            if (hit.distance > 2f)
                            {
                                switch (LayerMask.LayerToName(hit.collider.gameObject.layer))
                                {
                                    case "HitCollider":
                                        TargetCollider = hit.collider.transform;
                                        TargetLocal = TargetCollider.InverseTransformPoint(hit.point);
                                        break;
                                    case "Foliage":
                                        if (Physics.Raycast(hit.point, OpticCamera.transform.forward, out foliageHit, AmandsGraphicsPlugin.OpticDOFRaycastDistance.Value - hit.distance, HighLayerMask, QueryTriggerInteraction.Ignore))
                                        {
                                            if (foliageHit.collider.gameObject.layer == LayerMask.NameToLayer("HitCollider"))
                                            {
                                                TargetCollider = foliageHit.collider.transform;
                                                TargetLocal = TargetCollider.InverseTransformPoint(foliageHit.point);
                                            }
                                        }
                                        break;
                                }
                            }
                        }
                        if (TargetCollider != null)
                        {
                            OpticDOFFocusDistance = Vector3.Distance(TargetCollider.TransformPoint(TargetLocal), OpticCamera.transform.position);
                            if ((Mathf.Abs(Mathf.Tan(Vector3.Angle(TargetCollider.TransformPoint(TargetLocal) - OpticCamera.transform.position, OpticCamera.transform.forward) * Mathf.Deg2Rad) * Vector3.Distance(TargetCollider.TransformPoint(TargetLocal), OpticCamera.transform.position)) > AmandsGraphicsPlugin.OpticDOFTargetDistance.Value / 100f) || Vector3.Distance(TargetCollider.TransformPoint(TargetLocal), OpticCamera.transform.position) < 1f)
                            {
                                TargetCollider = null;
                            }
                        }
                        break;
                }
                OpticCameraDepthOfField.aperture.value = ApertureAnimationCurve.Evaluate(Player.ProceduralWeaponAnimation.CurrentAimingMod.GetCurrentOpticZoom());
            }

            OpticDOFAnimation += ((OpticDOFEnabled ? 1f : 0f) - OpticDOFAnimation) * Time.deltaTime * AmandsGraphicsPlugin.OpticDOFSpeed.Value;
            OpticDOFFocusDistanceAnimation += (OpticDOFFocusDistance - OpticDOFFocusDistanceAnimation) * Time.deltaTime * AmandsGraphicsPlugin.OpticDOFDistanceSpeed.Value;

            OpticCameraDepthOfField.focusDistance.value = OpticDOFFocusDistanceAnimation; //Mathf.Max(OpticCameraDepthOfField.focusDistance.value + ((OpticDepthOfFieldFocusDistance - OpticCameraDepthOfField.focusDistance.value) * Time.deltaTime * AmandsGraphicsPlugin.OpticDepthOfFieldSpeed.Value), 0.01f);
            switch (AmandsGraphicsPlugin.OpticDOFFocalLengthMode.Value)
            {
                case EOpticDOFFocalLengthMode.Math:
                    OpticCameraDepthOfField.focalLength.value = Mathf.Lerp(0f, Mathf.Sqrt(OpticDOFFocusDistance + 10f) * AmandsGraphicsPlugin.OpticDOFFocalLength.Value, OpticDOFAnimation);
                    break;
                case EOpticDOFFocalLengthMode.FixedValue:
                    OpticCameraDepthOfField.focalLength.value = AmandsGraphicsPlugin.OpticDOFFocalLength.Value;
                    break;
            }
            OpticCameraDepthOfField.enabled.value = OpticDOFAnimation > 0.01f;
        }
        if (AmandsGraphicsPlugin.WeaponDepthOfField.Value != EWeaponDepthOfField.Off && FPSCameraWeaponDepthOfField != null && GraphicsMode)
        {
            if (NVG)
            {
                if (SurroundDepthOfFieldEnabled || (UIDepthOfField && CameraClassBlur))
                {
                    weaponDepthOfFieldState = EWeaponDepthOfFieldState.Off;
                }
                else
                {
                    weaponDepthOfFieldState = EWeaponDepthOfFieldState.NVG;
                }
            }
            else
            {
                weaponDepthOfFieldState = EWeaponDepthOfFieldState.Weapon;
                if (Player != null && Player.ProceduralWeaponAnimation != null && Player.ProceduralWeaponAnimation.IsAiming && !(SurroundDepthOfFieldEnabled || (UIDepthOfField && CameraClassBlur)))
                {
                    if (aimingMode == EAimingMode.IronSight)
                    {
                        weaponDepthOfFieldState = EWeaponDepthOfFieldState.IronSight;
                    }
                    else
                    {
                        weaponDepthOfFieldState = EWeaponDepthOfFieldState.Sight;
                    }
                }
                else if (SurroundDepthOfFieldEnabled || (UIDepthOfField && CameraClassBlur))
                {
                    weaponDepthOfFieldState = EWeaponDepthOfFieldState.Off;
                }
            }
            switch (weaponDepthOfFieldState)
            {
                case EWeaponDepthOfFieldState.Off:
                    WeaponDepthOfFieldFocalLength += (0.0001f - WeaponDepthOfFieldFocalLength) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value * 2f;
                    WeaponDepthOfFieldMaxBlurSize += (0.001f - WeaponDepthOfFieldMaxBlurSize) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value * 2f;
                    break;
                case EWeaponDepthOfFieldState.Weapon:
                    WeaponDepthOfFieldFocalLength += ((AmandsGraphicsPlugin.WeaponDOFWeaponFocalLength.Value / 100f) - WeaponDepthOfFieldFocalLength) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    WeaponDepthOfFieldMaxBlurSize += ((AmandsGraphicsPlugin.WeaponDOFWeaponMaxBlurSize.Value / 10f) - WeaponDepthOfFieldMaxBlurSize) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    break;
                case EWeaponDepthOfFieldState.IronSight:
                    WeaponDepthOfFieldFocalLength += ((AmandsGraphicsPlugin.WeaponDOFIronSightFocalLength.Value / 100f) - WeaponDepthOfFieldFocalLength) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    WeaponDepthOfFieldMaxBlurSize += ((AmandsGraphicsPlugin.WeaponDOFIronSightMaxBlurSize.Value / 10f) - WeaponDepthOfFieldMaxBlurSize) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    break;
                case EWeaponDepthOfFieldState.Sight:
                    WeaponDepthOfFieldFocalLength += ((AmandsGraphicsPlugin.WeaponDOFSightFocalLength.Value / 100f) - WeaponDepthOfFieldFocalLength) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    WeaponDepthOfFieldMaxBlurSize += ((AmandsGraphicsPlugin.WeaponDOFSightMaxBlurSize.Value / 10f) - WeaponDepthOfFieldMaxBlurSize) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    break;
                case EWeaponDepthOfFieldState.NVG:
                    WeaponDepthOfFieldFocalLength += ((AmandsGraphicsPlugin.WeaponDOFNVGFocalLength.Value / 100f) - WeaponDepthOfFieldFocalLength) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    WeaponDepthOfFieldMaxBlurSize += ((AmandsGraphicsPlugin.WeaponDOFNVGMaxBlurSize.Value / 10f) - WeaponDepthOfFieldMaxBlurSize) * Time.deltaTime * AmandsGraphicsPlugin.WeaponDOFSpeed.Value;
                    break;
            }
            FPSCameraWeaponDepthOfField.focalLength = WeaponDepthOfFieldFocalLength * 100f;
            FPSCameraWeaponDepthOfField.maxBlurSize = WeaponDepthOfFieldMaxBlurSize * 10f;
        }
    }
    private static void LogSectionFailure(string section, System.Exception e)
    {
        // Only the first failure per section is logged, so a broken section cannot flood the log on every setting change.
        if (failedSections.Add(section))
        {
            AmandsGraphicsPlugin.Log.LogError("[AmandsGraphics] Section '" + section + "' failed and was skipped: " + e);
        }
    }
    private static void PruneDeadLights()
    {
        List<Light> deadLights = new List<Light>();
        foreach (Light light in registeredLights.Keys)
        {
            if (light == null)
            {
                deadLights.Add(light);
            }
        }
        foreach (Light light in deadLights)
        {
            registeredLights.Remove(light);
        }
        List<VolumetricLight> deadVolumetricLights = new List<VolumetricLight>();
        foreach (VolumetricLight volumetricLight in registeredVolumetricLights.Keys)
        {
            if (volumetricLight == null)
            {
                deadVolumetricLights.Add(volumetricLight);
            }
        }
        foreach (VolumetricLight volumetricLight in deadVolumetricLights)
        {
            registeredVolumetricLights.Remove(volumetricLight);
        }
    }
    private void LogReferenceStatus(string reason)
    {
        AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] References (" + reason + ") scene '" + scene + "': weatherController=" + (weatherController != null) + " timeOfDay=" + (toDController != null) + " todSky=" + (tOD_Sky != null) + " levelSettings=" + (levelSettings != null) + " nightVision=" + (FPSCameraNightVision != null) + " prism=" + (FPSCameraPrismEffects != null) + " hbao=" + (FPSCameraHBAO != null) + " bloomAndFlares=" + FPSCameraBloomAndFlares.Count + " sunGradientKeys=" + defaultGradientColorKeys.Length + " registeredLights=" + registeredLights.Count + " volumetricLights=" + registeredVolumetricLights.Count + ".");
    }
    private void LateResolveTick()
    {
        if (FPSCamera == null || !GraphicsMode || Time.unscaledTime < lateResolveTime)
        {
            return;
        }
        lateResolveTime = Time.unscaledTime + 1f;
        bool changed = false;
        WeatherController currentWeatherController = WeatherController.Instance;
        if (currentWeatherController != null && currentWeatherController != weatherController)
        {
            // A map mod can rebuild the weather controller after the first lookup, so follow the new one and read its defaults again.
            weatherController = currentWeatherController;
            toDController = null;
            defaultGradientColorKeys = new GradientColorKey[0];
            changed = true;
        }
        // Custom maps build their weather, sky and level settings after the camera enables, so look for them again until they exist.
        if (weatherController == null)
        {
            weatherController = WeatherController.Instance;
            changed = changed || weatherController != null;
        }
        if (weatherController != null && weatherController.TimeOfDayController != null)
        {
            if (defaultGradientColorKeys.Length == 0)
            {
                defaultGradientColorKeys = weatherController.TimeOfDayController.LightColor.colorKeys;
                changed = changed || defaultGradientColorKeys.Length > 0;
            }
            if (toDController == null)
            {
                toDController = weatherController.TimeOfDayController;
                defaultAmbientBrightness = toDController.AmbientBrightness;
                defaultAmbientContrast = toDController.AmbientContrast;
                defaultScatteringBrightnessMultiplier = toDController.ScatteringBrightnessMultiplier;
                changed = true;
            }
        }
        if (tOD_Sky == null)
        {
            tOD_Sky = TOD_Sky.Instance;
            if (tOD_Sky == null)
            {
                tOD_Sky = UnityEngine.Object.FindObjectOfType<TOD_Sky>();
            }
            if (tOD_Sky != null)
            {
                defaultSunMeshBrightness = tOD_Sky.Sun.MeshBrightness;
                defaultLightIntensity = tOD_Sky.Night.LightIntensity;
                changed = true;
            }
        }
        if (levelSettings == null)
        {
            levelSettings = FindLevelSettings();
            if (levelSettings != null)
            {
                defaultSkyColor = levelSettings.SkyColor;
                defaultEquatorColor = levelSettings.EquatorColor;
                defaultGroundColor = levelSettings.GroundColor;
                defaultNightVisionSkyColor = levelSettings.NightVisionSkyColor;
                defaultNightVisionEquatorColor = levelSettings.NightVisionEquatorColor;
                defaultNightVisionGroundColor = levelSettings.NightVisionGroundColor;
                changed = true;
            }
        }
        if (FPSCameraNightVision == null)
        {
            FPSCameraNightVision = FPSCamera.GetComponent<NightVision>();
            if (FPSCameraNightVision != null)
            {
                NVG = FPSCameraNightVision.On;
                changed = true;
            }
        }
        if (FPSCameraBloomAndFlares.Count == 0)
        {
            foreach (BloomAndFlares bloomAndFlares in FPSCamera.GetComponents<BloomAndFlares>())
            {
                FPSCameraBloomAndFlares.Add(bloomAndFlares, bloomAndFlares.bloomIntensity);
                changed = true;
            }
        }
        if (AmandsGraphicsPlugin.SunColor.Value && SunGradientUsable())
        {
            // The map can reset the sun gradient after it was written, so check it is still ours.
            GradientColorKey[] currentKeys = weatherController.TimeOfDayController.LightColor.colorKeys;
            Color wantedSunColor = AmandsGraphicsPlugin.LightColorIndex0.Value;
            if (currentKeys.Length > 0 && (Mathf.Abs(currentKeys[0].color.r - wantedSunColor.r) > 0.002f || Mathf.Abs(currentKeys[0].color.g - wantedSunColor.g) > 0.002f || Mathf.Abs(currentKeys[0].color.b - wantedSunColor.b) > 0.002f))
            {
                // Only the gradient is written again, a full update every time would make the whole image flicker.
                if (reassertLogs < 10)
                {
                    reassertLogs++;
                    AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Sun gradient was changed by something else (first key is now " + currentKeys[0].color + ", keys " + currentKeys.Length + "), writing it again.");
                }
                ApplySunColor();
            }
        }
        if (ambientTouched && levelSettings != null && levelSettings.SkyColor != lastWrittenAmbient)
        {
            ApplySkyColor();
        }
        if (skyScatterTouched && tOD_Sky != null && tOD_Sky.Atmosphere != null && Mathf.Abs(tOD_Sky.Atmosphere.ScatteringBrightness - lastWrittenScatter) > 0.0001f)
        {
            ApplySkyScatter();
        }
        if (changed)
        {
            LogReferenceStatus("found late");
            UpdateAmandsGraphics();
        }
    }
    private static LevelSettings FindLevelSettings()
    {
        LevelSettings found = null;
        if (sceneLevelSettings.ContainsKey(scene))
        {
            GameObject levelSettingsObject = GameObject.Find(sceneLevelSettings[scene]);
            if (levelSettingsObject != null)
            {
                found = levelSettingsObject.GetComponent<LevelSettings>();
            }
        }
        if (found == null)
        {
            // The object name can differ between map builds, so fall back to searching for the component.
            found = UnityEngine.Object.FindObjectOfType<LevelSettings>();
        }
        return found;
    }
    private static float MapMysticalGlowIntensity()
    {
        switch (scene)
        {
            case "Icebreaker_Scripts":
                return AmandsGraphicsPlugin.IcebreakerMysticalGlowIntensity.Value;
            case "Terminal_Scripts":
                return AmandsGraphicsPlugin.TerminalMysticalGlowIntensity.Value;
            case "Labyrinth_Scripts":
                return AmandsGraphicsPlugin.LabyrinthMysticalGlowIntensity.Value;
        }
        return 1f;
    }
    private static bool IsAdditiveMap()
    {
        return scene == "Icebreaker_Scripts" || scene == "Terminal_Scripts";
    }
    private void RestoreAmbient()
    {
        // Only give the old ambient back if nobody else has changed it since, otherwise the newer value from the map would be lost.
        if (ambientTouched && levelSettings != null && levelSettings.SkyColor == lastWrittenAmbient)
        {
            levelSettings.SkyColor = defaultSkyColor;
            levelSettings.EquatorColor = defaultEquatorColor;
            levelSettings.GroundColor = defaultGroundColor;
        }
        ambientTouched = false;
    }
    private void RestoreSkyScatter()
    {
        if (skyScatterTouched && tOD_Sky != null && tOD_Sky.Atmosphere != null && Mathf.Abs(tOD_Sky.Atmosphere.ScatteringBrightness - lastWrittenScatter) < 0.0001f)
        {
            tOD_Sky.Atmosphere.ScatteringBrightness = skyScatterBaseline;
        }
        skyScatterTouched = false;
    }
    private static bool MapOwnsAmbient()
    {
        switch (scene)
        {
            case "Icebreaker_Scripts":
                return !AmandsGraphicsPlugin.IcebreakerOverrideAmbient.Value;
            case "Terminal_Scripts":
                return !AmandsGraphicsPlugin.TerminalOverrideAmbient.Value;
        }
        return false;
    }
    private static bool sunGradientNoticeLogged = false;
    private bool SunGradientUsable()
    {
        if (weatherController == null || weatherController.TimeOfDayController == null || weatherController.TimeOfDayController.LightColor == null || defaultGradientColorKeys.Length == 0)
        {
            return false;
        }
        int liveKeyCount = weatherController.TimeOfDayController.LightColor.colorKeys.Length;
        if (liveKeyCount != defaultGradientColorKeys.Length)
        {
            // The sun gradient was replaced by something with another layout, so it is controlled elsewhere and writing to it would only make the lighting flicker.
            if (!sunGradientNoticeLogged)
            {
                sunGradientNoticeLogged = true;
                AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] The sun gradient now has " + liveKeyCount + " keys instead of " + defaultGradientColorKeys.Length + ", so something else controls it and Sun Color is left alone.");
            }
            return false;
        }
        return true;
    }
    private void ApplySunColor()
    {
        try
        {
            if (SunGradientUsable())
            {
                if (AmandsGraphicsPlugin.SunColor.Value)
                {
                    gradientColorKeys = weatherController.TimeOfDayController.LightColor.colorKeys;
                    Color[] lightColors = { AmandsGraphicsPlugin.LightColorIndex0.Value, AmandsGraphicsPlugin.LightColorIndex1.Value, AmandsGraphicsPlugin.LightColorIndex2.Value, AmandsGraphicsPlugin.LightColorIndex3.Value, AmandsGraphicsPlugin.LightColorIndex4.Value, AmandsGraphicsPlugin.LightColorIndex5.Value };
                    // The key times belong to the game build and the map, so only the colours are replaced.
                    for (int keyindex = 0; keyindex < gradientColorKeys.Length && keyindex < lightColors.Length; keyindex++)
                    {
                        gradientColorKeys[keyindex] = new GradientColorKey(lightColors[keyindex], gradientColorKeys[keyindex].time);
                    }
                    if (gradientColorKeys.Length > 0)
                    {
                        weatherController.TimeOfDayController.LightColor.colorKeys = gradientColorKeys;
                    }
                }
                else
                {
                    weatherController.TimeOfDayController.LightColor.colorKeys = defaultGradientColorKeys;
                }
            }
        }
        catch (System.Exception e)
        {
            LogSectionFailure("sun color", e);
        }
    }
    private void ApplySkyColor()
    {
        try
        {
            if (levelSettings != null)
            {
                if (MapOwnsAmbient())
                {
                    // Override Ambient was switched off, so give the map back the ambient it had before AmandsGraphics touched it.
                    RestoreAmbient();
                }
                if (AmandsGraphicsPlugin.SkyColor.Value)
                {
                    switch (MapOwnsAmbient() ? "ambient_owned_by_map" : scene)
                    {
                        case "Sandbox_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.GroundZeroMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "City_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.StreetsMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "Laboratory_Scripts":
                            break;
                        case "custom_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.CustomsMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "Lighthouse_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.LighthouseMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "Shopping_Mall_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.InterchangeMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "woods_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.WoodsMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "Reserve_Base_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.ReserveMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "shoreline_scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "Factory_Rework_Day_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "Factory_Rework_Night_Scripts":
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.ShorelineMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "Icebreaker_Scripts":
                        case "Terminal_Scripts":
                            // These maps set their own ambient, so the extra light is added on top of it and removed again when switched off.
                            if (ambientTouched && levelSettings.SkyColor != lastWrittenAmbient)
                            {
                                // The map changed its ambient since the last pass, so take its new value as the base.
                                ambientTouched = false;
                            }
                            if (!ambientTouched)
                            {
                                defaultSkyColor = levelSettings.SkyColor;
                                defaultEquatorColor = levelSettings.EquatorColor;
                                defaultGroundColor = levelSettings.GroundColor;
                                ambientTouched = true;
                            }
                            Color ambientLift = Color.black;
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                ambientLift += Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * MapMysticalGlowIntensity();
                            }
                            if (AmandsGraphicsPlugin.NightAmbientLight.Value == EEnabledFeature.On)
                            {
                                ambientLift += Color.white * AmandsGraphicsPlugin.NightAmbientLift.Value;
                            }
                            levelSettings.SkyColor = defaultSkyColor + ambientLift;
                            levelSettings.EquatorColor = defaultEquatorColor + ambientLift;
                            levelSettings.GroundColor = defaultGroundColor + ambientLift;
                            lastWrittenAmbient = levelSettings.SkyColor;
                            break;
                        case "Labyrinth_Scripts":
                            // Labyrinth is a retail map, so it behaves like the other retail maps.
                            if (AmandsGraphicsPlugin.MysticalGlow.Value == EEnabledFeature.On)
                            {
                                levelSettings.SkyColor = Color.white * AmandsGraphicsPlugin.MysticalGlowIntensity.Value * AmandsGraphicsPlugin.LabyrinthMysticalGlowIntensity.Value;
                            }
                            else
                            {
                                levelSettings.SkyColor = defaultSkyColor;
                            }
                            break;
                        case "ambient_owned_by_map":
                            // The map mod drives its own ambient through these LevelSettings fields and Override Ambient is off, so leave them alone.
                            break;
                        default:
                            levelSettings.SkyColor = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10;
                            levelSettings.EquatorColor = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10;
                            levelSettings.GroundColor = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10;
                            levelSettings.NightVisionSkyColor = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10;
                            levelSettings.NightVisionEquatorColor = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10;
                            levelSettings.NightVisionGroundColor = AmandsGraphicsPlugin.HideoutSkyColor.Value / 10;
                            break;
                    }
                }
                else
                {
                    if (IsAdditiveMap())
                    {
                        RestoreAmbient();
                    }
                    else
                    {
                        levelSettings.SkyColor = defaultSkyColor;
                        levelSettings.EquatorColor = defaultEquatorColor;
                        levelSettings.GroundColor = defaultGroundColor;
                    }
                    levelSettings.NightVisionSkyColor = defaultNightVisionSkyColor;
                    levelSettings.NightVisionEquatorColor = defaultNightVisionEquatorColor;
                    levelSettings.NightVisionGroundColor = defaultNightVisionGroundColor;
                }
            }
        }
        catch (System.Exception e)
        {
            LogSectionFailure("sky color", e);
        }
    }
    private void ApplySkyScatter()
    {
        if (IsAdditiveMap() && tOD_Sky != null && tOD_Sky.Atmosphere != null)
        {
            // These maps have no working time-of-day controller, so scale the sky scattering directly and follow any change the map makes.
            float currentScatter = tOD_Sky.Atmosphere.ScatteringBrightness;
            if (!skyScatterTouched || Mathf.Abs(currentScatter - lastWrittenScatter) > 0.0001f)
            {
                skyScatterBaseline = currentScatter;
            }
            tOD_Sky.Atmosphere.ScatteringBrightness = skyScatterBaseline * AmandsGraphicsPlugin.SkyBrightness.Value;
            lastWrittenScatter = tOD_Sky.Atmosphere.ScatteringBrightness;
            skyScatterTouched = true;
        }
    }
    private static int reassertLogs = 0;
    private void ReassertSunSky()
    {
        if (!GraphicsMode || NVG)
        {
            return;
        }
        if (tOD_Sky != null && tOD_Sky.Sun != null)
        {
            float wantedMesh = AmandsGraphicsPlugin.SunMeshBrightness.Value;
            if (Mathf.Abs(tOD_Sky.Sun.MeshBrightness - wantedMesh) > 0.001f)
            {
                if (reassertLogs < 10)
                {
                    reassertLogs++;
                    AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Sun mesh brightness was changed to " + tOD_Sky.Sun.MeshBrightness + " by something else, writing " + wantedMesh + " again.");
                }
                tOD_Sky.Sun.MeshBrightness = wantedMesh;
            }
        }
        if (toDController != null && !IsAdditiveMap())
        {
            float wantedScatter = defaultScatteringBrightnessMultiplier * AmandsGraphicsPlugin.SkyBrightness.Value;
            if (Mathf.Abs(toDController.ScatteringBrightnessMultiplier - wantedScatter) > 0.001f)
            {
                if (reassertLogs < 10)
                {
                    reassertLogs++;
                    AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Sky brightness multiplier was changed to " + toDController.ScatteringBrightnessMultiplier + " by something else, writing " + wantedScatter + " again.");
                }
                toDController.ScatteringBrightnessMultiplier = wantedScatter;
            }
        }
    }
    private Camera fpsCameraComponent;
    public void AmandsOnPreCull(Camera cam)
    {
        // Runs right before rendering, after the game has finished its own per-frame writes.
        if (fpsCameraComponent == null && FPSCamera != null)
        {
            fpsCameraComponent = FPSCamera.GetComponent<Camera>();
        }
        if (cam != null && cam == fpsCameraComponent)
        {
            ReassertSunSky();
        }
    }
    public void AmandsOnPostRender(Camera cam)
    {
        if (SurroundDepthOfField && backLens != null)
        {
            SurroundDepthOfFieldFocusDistance = Mathf.Clamp(Vector3.Distance(Camera.current.transform.position, backLens.position), 0.001f, 1f);
        }
        else
        {
            SurroundDepthOfFieldFocusDistance = 0.1f;
        }
    }
    public void ActivateAmandsGraphics(GameObject fpscamera, PrismEffects prismeffects)
    {
        AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] ActivateAmandsGraphics called on '" + (fpscamera != null ? fpscamera.name : "null") + "' in scene '" + SceneManager.GetActiveScene().name + "', already active: " + (FPSCamera != null) + ".");
        if (FPSCamera == null)
        {
            FPSCamera = fpscamera;
            if (FPSCamera != null)
            {
                registeredLights.Clear();
                registeredVolumetricLights.Clear();
                defaultLightsUseLinearIntensity = GraphicsSettings.lightsUseLinearIntensity;
                if (FPSCameraCamera == null)
                {
                    FPSCameraCamera = FPSCamera.GetComponent<Camera>();
                }
                FPSCameraPostProcessVolume = FPSCamera.GetComponent<PostProcessVolume>();
                if (FPSCameraPostProcessVolume != null)
                {
                    FPSCameraPostProcessVolume.profile.TryGetSettings(out FPSCameraMotionBlur);
                    if (FPSCameraMotionBlur == null)
                    {
                        FPSCameraPostProcessVolume.profile.AddSettings<UnityEngine.Rendering.PostProcessing.MotionBlur>();
                        FPSCameraPostProcessVolume.profile.TryGetSettings(out FPSCameraMotionBlur);
                    }
                }
                FPSCameraPostProcessLayer = FPSCamera.GetComponent<PostProcessLayer>();
                if (FPSCameraPostProcessLayer != null)
                {
                    FPSCameraDepthOfField = Traverse.Create(FPSCameraPostProcessLayer).Field("m_Bundles").GetValue<Dictionary<Type, PostProcessBundle>>()[typeof(UnityEngine.Rendering.PostProcessing.DepthOfField)].settings as UnityEngine.Rendering.PostProcessing.DepthOfField;
                    FPSCameraDepthOfField.enabled.value = false;
                }
                FPSCameraWeaponDepthOfField = FPSCamera.GetComponent<UnityStandardAssets.ImageEffects.DepthOfField>();
                if (FPSCameraWeaponDepthOfField != null)
                {
                    defaultFPSCameraWeaponDepthOfField = FPSCameraWeaponDepthOfField.enabled;
                    defaultFPSCameraWeaponDepthOfFieldAperture = FPSCameraWeaponDepthOfField.aperture;
                    defaultFPSCameraWeaponDepthOfFieldFocalLength = FPSCameraWeaponDepthOfField.focalLength;
                    defaultFPSCameraWeaponDepthOfFieldFocalSize = FPSCameraWeaponDepthOfField.focalSize;
                    defaultFPSCameraWeaponDepthOfFieldMaxBlurSize = FPSCameraWeaponDepthOfField.maxBlurSize;
                    defaultFPSCameraWeaponDepthOfFieldBlurSampleCount = FPSCameraWeaponDepthOfField.blurSampleCount;
                }
                FPSCameraCC_Sharpen = FPSCamera.GetComponent<CC_Sharpen>();
                if (FPSCameraCC_Sharpen != null)
                {
                    defaultFPSCameraSharpen = FPSCameraCC_Sharpen.enabled;
                    defaultrampOffsetR = FPSCameraCC_Sharpen.rampOffsetR;
                    defaultrampOffsetG = FPSCameraCC_Sharpen.rampOffsetG;
                    defaultrampOffsetB = FPSCameraCC_Sharpen.rampOffsetB;
                }
                if (prismeffects != null)
                {
                    FPSCameraPrismEffects = prismeffects;
                }
                if (FPSCameraPrismEffects != null)
                {
                    defaulttoneValues = FPSCameraPrismEffects.toneValues;
                    defaultsecondaryToneValues = FPSCameraPrismEffects.secondaryToneValues;
                    defaultuseLut = FPSCameraPrismEffects.useLut;
                }
                FPSCameraBloomAndFlares.Clear();
                foreach (BloomAndFlares bloomAndFlares in FPSCamera.GetComponents<BloomAndFlares>())
                {
                    FPSCameraBloomAndFlares.Add(bloomAndFlares, bloomAndFlares.bloomIntensity);
                }
                scene = SceneManager.GetActiveScene().name;
                if (scene.StartsWith("Terminal", System.StringComparison.OrdinalIgnoreCase))
                {
                    scene = "Terminal_Scripts";
                }
                else if (scene.IndexOf("Labyrinth", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    scene = "Labyrinth_Scripts";
                }
                if (!sceneLevelSettings.ContainsKey(scene))
                {
                    scene = "default";
                }
                levelSettings = FindLevelSettings();
                if (levelSettings != null)
                {
                    defaultSkyColor = levelSettings.SkyColor;
                    defaultEquatorColor = levelSettings.EquatorColor;
                    defaultGroundColor = levelSettings.GroundColor;
                    defaultNightVisionSkyColor = levelSettings.NightVisionSkyColor;
                    defaultNightVisionEquatorColor = levelSettings.NightVisionEquatorColor;
                    defaultNightVisionGroundColor = levelSettings.NightVisionGroundColor;
                }
                FPSCameraCC_Vintage = FPSCamera.GetComponent<CC_Vintage>();
                if (FPSCameraCC_Vintage != null)
                {
                    defaultFPSCameraCC_Vintage = FPSCameraCC_Vintage.enabled;
                }
                FPSCameraColorCorrectionCurves = FPSCamera.GetComponent<ColorCorrectionCurves>();
                if (FPSCameraColorCorrectionCurves != null)
                {
                    defaultFPSCameraColorCorrectionCurves = FPSCameraColorCorrectionCurves.enabled;
                }
                weatherController = WeatherController.Instance;
                if (weatherController != null)
                {
                    if (weatherController.TimeOfDayController != null)
                    {
                        defaultGradientColorKeys = weatherController.TimeOfDayController.LightColor.colorKeys;
                    }
                    toDController = weatherController.TimeOfDayController;
                    if (toDController != null)
                    {
                        defaultAmbientBrightness = toDController.AmbientBrightness;
                        defaultAmbientContrast = toDController.AmbientContrast;
                        defaultScatteringBrightnessMultiplier = toDController.ScatteringBrightnessMultiplier;
                    }
                }
                tOD_Sky = TOD_Sky.Instance;
                if (tOD_Sky == null)
                {
                    tOD_Sky = UnityEngine.Object.FindObjectOfType<TOD_Sky>();
                }
                if (tOD_Sky != null)
                {
                    defaultSunMeshBrightness = tOD_Sky.Sun.MeshBrightness;
                    defaultLightIntensity = tOD_Sky.Night.LightIntensity;
                }
                FPSCameraNightVision = FPSCamera.GetComponent<NightVision>();
                if (FPSCameraNightVision != null)
                {
                    NVG = FPSCameraNightVision.On;
                }
                FPSCameraHBAO = FPSCamera.GetComponent<HBAO>();
                if (FPSCameraHBAO != null)
                {
                    defaultFPSCameraHBAOAOSettings = FPSCameraHBAO.aoSettings;
                    defaultFPSCameraHBAOColorBleedingSettings = FPSCameraHBAO.colorBleedingSettings;
                    FPSCameraHBAOAOSettings = FPSCameraHBAO.aoSettings;
                    FPSCameraHBAOColorBleedingSettings = FPSCameraHBAO.colorBleedingSettings;
                }
                ambientTouched = false;
                skyScatterTouched = false;
                GraphicsMode = true;
                LogReferenceStatus("activation");
                UpdateAmandsGraphics();
                AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Activation finished, GraphicsMode is on.");
                StartCoroutine(PrismStateProbe());
                if ((AmandsGraphicsPlugin.SurroundDepthOfField.Value != EDepthOfField.Off || AmandsGraphicsPlugin.UIDepthOfField.Value != EUIDepthOfField.Off || AmandsGraphicsPlugin.OpticDepthOfField.Value != EDepthOfField.Off) && Graphics.activeTier == GraphicsTier.Tier2)
                {
                    PreloaderUI.Instance.CloseErrorScreen();
                    PreloaderUI.Instance.ShowErrorScreen("High-Quality Color is Off", "Enable High-Quality Color on Graphics Settings for SurroundDOF, UIDOF and OpticDOF to work as intended");
                }
                // Needs bug detection
                /*if (false)
                {
                    NotificationManagerClass.DisplayMessageNotification("Motion Blur needs anti-aliasing set to TAA", EFT.Communications.ENotificationDurationType.Long, EFT.Communications.ENotificationIconType.Alert, Color.red);
                }*/
            }
        }
        else if (!graphicsToggledOffByUser)
        {
            // The OnEnable hook clears GraphicsMode on every enable, so turn it back on when the camera is re-enabled.
            GraphicsMode = true;
            UpdateAmandsGraphics();
            AmandsGraphicsPlugin.Log.LogInfo("[AmandsGraphics] Re-applied after PrismEffects was enabled again, GraphicsMode is on.");
        }
    }
    public void ActivateAmandsOpticDepthOfField(GameObject baseopticcamera)
    {
        if (OpticCamera == null)
        {
            OpticCamera = baseopticcamera;
            if (OpticCamera != null)
            {
                OpticCameraPostProcessLayer = OpticCamera.GetComponent<PostProcessLayer>();
                if (OpticCameraPostProcessLayer != null)
                {
                    OpticCameraDepthOfField = Traverse.Create(OpticCameraPostProcessLayer).Field("m_Bundles").GetValue<Dictionary<Type, PostProcessBundle>>()[typeof(UnityEngine.Rendering.PostProcessing.DepthOfField)].settings as UnityEngine.Rendering.PostProcessing.DepthOfField;
                    if (OpticCameraDepthOfField != null)
                    {
                        OpticCameraDepthOfField.enabled.value = AmandsGraphicsPlugin.OpticDepthOfField.Value != EDepthOfField.Off;
                        OpticCameraDepthOfField.kernelSize.value = AmandsGraphicsPlugin.OpticDOFKernelSize.Value;
                    }
                }
            }
        }
    }
    public void AmandsGraphicsHitEffect(float power)
    {
        if (FPSCameraChromaticAberration != null)
        {
            ChromaticAberrationAnimation = 1f;
            ChromaticAberrationIntensity = (power / AmandsGraphicsPlugin.HitCAPower.Value) * AmandsGraphicsPlugin.HitCAIntensity.Value;
            FPSCameraChromaticAberration.intensity.value = ChromaticAberrationIntensity;
            FPSCameraChromaticAberration.enabled.value = true;
        }
    }
    public void UpdateAmandsGraphics()
    {
        if (AmandsGraphicsPlugin.HealthEffectHit.Value == EEnabledFeature.On)
        {
            if (amandsHitEffectClass == null)
            {
                amandsHitEffectClass = gameObject.AddComponent<AmandsHitEffectClass>();
            }
        }
        else
        {
            if (amandsHitEffectClass != null)
            {
                Destroy(amandsHitEffectClass);
                ChromaticAberrationAnimation = 0f;
                if (FPSCameraChromaticAberration != null)
                {
                    FPSCameraChromaticAberration.intensity.value = 0f;
                    FPSCameraChromaticAberration.enabled.value = false;
                }
            }
        }
        try
        {
            PruneDeadLights();
            if (AmandsGraphicsPlugin.Flashlight.Value == EEnabledFeature.On)
            {
                foreach (KeyValuePair<Light, float> registeredLight in registeredLights)
                {
                    registeredLight.Key.range = registeredLight.Value * AmandsGraphicsPlugin.FlashlightRange.Value;
                }
                foreach (KeyValuePair<VolumetricLight, float> registeredVolumetricLight in registeredVolumetricLights)
                {
                    registeredVolumetricLight.Key.ExtinctionCoef = AmandsGraphicsPlugin.FlashlightExtinctionCoef.Value;
                    if (registeredVolumetricLight.Key.VolumetricMaterial != null)
                    {
                        registeredVolumetricLight.Key.VolumetricMaterial.SetVector("_VolumetricLight", new Vector4(registeredVolumetricLight.Key.ScatteringCoef, registeredVolumetricLight.Key.ExtinctionCoef, AmandsGraphicsPlugin.FlashlightRange.Value, 1f - registeredVolumetricLight.Key.SkyboxExtinctionCoef));
                    }
                }
            }
            else
            {
                foreach (KeyValuePair<Light, float> changedLight in registeredLights)
                {
                    changedLight.Key.range = changedLight.Value;
                }
                foreach (KeyValuePair<VolumetricLight, float> changedVolumetricLight in registeredVolumetricLights)
                {
                    changedVolumetricLight.Key.ExtinctionCoef = changedVolumetricLight.Value;
                    if (changedVolumetricLight.Key.VolumetricMaterial != null)
                    {
                        changedVolumetricLight.Key.VolumetricMaterial.SetVector("_VolumetricLight", new Vector4(changedVolumetricLight.Key.ScatteringCoef, changedVolumetricLight.Key.ExtinctionCoef, AmandsGraphicsPlugin.FlashlightRange.Value, 1f - changedVolumetricLight.Key.SkyboxExtinctionCoef));
                    }
                }
            }
        }
        catch (System.Exception e)
        {
            LogSectionFailure("flashlight", e);
        }
        GraphicsSettings.lightsUseLinearIntensity = AmandsGraphicsPlugin.LightsUseLinearIntensity.Value;
        if (FPSCameraMotionBlur != null)
        {
            FPSCameraMotionBlur.enabled.Override(AmandsGraphicsPlugin.MotionBlur.Value == EEnabledFeature.On);
            FPSCameraMotionBlur.sampleCount.Override(AmandsGraphicsPlugin.MotionBlurSampleCount.Value);
            FPSCameraMotionBlur.shutterAngle.Override(AmandsGraphicsPlugin.MotionBlurShutterAngle.Value);
        }
        HoldingBreath = false;
        if (FPSCameraDepthOfField != null)
        {
            SurroundDepthOfField = AmandsGraphicsPlugin.SurroundDepthOfField.Value != EDepthOfField.Off;
            UIDepthOfField = AmandsGraphicsPlugin.UIDepthOfField.Value != EUIDepthOfField.Off;
            FPSCameraDepthOfField.enabled.value = false;
            FPSCameraDepthOfField.kernelSize.value = AmandsGraphicsPlugin.DOFKernelSize.Value;
        }
        if (FPSCameraWeaponDepthOfField != null)
        {
            FPSCameraWeaponDepthOfField.enabled = AmandsGraphicsPlugin.WeaponDepthOfField.Value != EWeaponDepthOfField.Off;
            FPSCameraWeaponDepthOfField.aperture = AmandsGraphicsPlugin.WeaponDOFAperture.Value;
            FPSCameraWeaponDepthOfField.focalSize = 100f;
            FPSCameraWeaponDepthOfField.blurSampleCount = AmandsGraphicsPlugin.WeaponDOFBlurSampleCount.Value;
        }
        ApertureAnimationCurve = new AnimationCurve(
            new Keyframe(1f, AmandsGraphicsPlugin.OpticDOFAperture1x.Value),
            new Keyframe(2f, AmandsGraphicsPlugin.OpticDOFAperture2x.Value),
            new Keyframe(4f, AmandsGraphicsPlugin.OpticDOFAperture4x.Value),
            new Keyframe(6f, AmandsGraphicsPlugin.OpticDOFAperture6x.Value));
        if (OpticCameraDepthOfField != null)
        {
            OpticCameraDepthOfField.enabled.value = AmandsGraphicsPlugin.OpticDepthOfField.Value != EDepthOfField.Off;
            OpticCameraDepthOfField.kernelSize.value = AmandsGraphicsPlugin.OpticDOFKernelSize.Value;
        }
        try
        {
            if (AmandsGraphicsPlugin.NightAmbientLight.Value == EEnabledFeature.On)
            {
                if (toDController != null)
                {
                    if (scene == "Shopping_Mall_Scripts")
                    {
                        NightAmbientContrast = new AnimationCurve(new Keyframe(-0.2522f, AmandsGraphicsPlugin.InterchangeNightAmbientContrast.Value), new Keyframe(-0.1261f, 1.15f));
                    }
                    else
                    {
                        NightAmbientContrast = new AnimationCurve(new Keyframe(-0.2522f, AmandsGraphicsPlugin.NightAmbientContrast.Value), new Keyframe(-0.1261f, 1.15f));
                    }
                    toDController.AmbientContrast = NightAmbientContrast;
                    toDController.ScatteringBrightnessMultiplier = defaultScatteringBrightnessMultiplier * AmandsGraphicsPlugin.SkyBrightness.Value;
                }
            }
            else
            {
                if (toDController != null)
                {
                    toDController.AmbientContrast = defaultAmbientContrast;
                    toDController.ScatteringBrightnessMultiplier = defaultScatteringBrightnessMultiplier * AmandsGraphicsPlugin.SkyBrightness.Value;
                }
            }
            if (tOD_Sky != null)
            {
                tOD_Sky.Sun.MeshBrightness = AmandsGraphicsPlugin.SunMeshBrightness.Value;
                tOD_Sky.Moon.MeshBrightness = 3f;
                tOD_Sky.Moon.MeshContrast = 0.5f;
                tOD_Sky.Night.LightIntensity = defaultLightIntensity;
            }
            ApplySkyScatter();
        }
        catch (System.Exception e)
        {
            LogSectionFailure("night ambient and sky", e);
        }
        try
        {
            if (AmandsGraphicsPlugin.NVG.Value == EEnabledFeature.On && NVG)
            {
                if (toDController != null)
                {
                    if (scene != "Laboratory_Scripts")
                    {
                        NVGAmbientContrast.RemoveKey(0);
                    }

                    switch (scene)
                    {
                        case "Shopping_Mall_Scripts":
                            NVGAmbientContrast.AddKey(0f, AmandsGraphicsPlugin.InterchangeNVGAmbientContrast.Value);
                            break;
                        case "Laboratory_Scripts":
                            toDController.AmbientContrast = defaultAmbientContrast;
                            break;
                        default:
                            NVGAmbientContrast.AddKey(0f, AmandsGraphicsPlugin.NVGAmbientContrast.Value);
                            break;
                    }
                    if (scene != "Laboratory_Scripts")
                    {
                        toDController.AmbientContrast = NVGAmbientContrast;
                    }
                }
                if (levelSettings != null)
                {
                    switch (scene)
                    {
                        case "Shopping_Mall_Scripts":
                            levelSettings.NightVisionSkyColor = Color.Lerp(Color.black, defaultNightVisionSkyColor, AmandsGraphicsPlugin.InterchangeNVGOriginalSkyColor.Value);
                            levelSettings.NightVisionEquatorColor = Color.Lerp(Color.black, defaultNightVisionEquatorColor, AmandsGraphicsPlugin.InterchangeNVGOriginalSkyColor.Value);
                            levelSettings.NightVisionGroundColor = Color.Lerp(Color.black, defaultNightVisionGroundColor, AmandsGraphicsPlugin.InterchangeNVGOriginalSkyColor.Value);
                            break;
                        default:
                            levelSettings.NightVisionSkyColor = Color.Lerp(Color.black, defaultNightVisionSkyColor, AmandsGraphicsPlugin.NVGOriginalSkyColor.Value);
                            levelSettings.NightVisionEquatorColor = Color.Lerp(Color.black, defaultNightVisionEquatorColor, AmandsGraphicsPlugin.NVGOriginalSkyColor.Value);
                            levelSettings.NightVisionGroundColor = Color.Lerp(Color.black, defaultNightVisionGroundColor, AmandsGraphicsPlugin.NVGOriginalSkyColor.Value);
                            break;
                    }
                }
                if (tOD_Sky != null && tOD_Sky.Night != null)
                {
                    tOD_Sky.Night.LightIntensity = defaultLightIntensity * AmandsGraphicsPlugin.NVGMoonLightIntensity.Value;
                }
                if (FPSCameraNightVision != null)
                {
                    switch (scene)
                    {
                        case "Shopping_Mall_Scripts":
                            FPSCameraNightVision.NoiseIntensity = defaultNightVisionNoiseIntensity * AmandsGraphicsPlugin.InterchangeNVGNoiseIntensity.Value;
                            break;
                        default:
                            FPSCameraNightVision.NoiseIntensity = defaultNightVisionNoiseIntensity * AmandsGraphicsPlugin.NVGNoiseIntensity.Value;
                            break;
                    }
                    FPSCameraNightVision.ApplySettings();
                }
            }
            else if (NVG)
            {
                ResetGraphics();
                if (FPSCameraWeaponDepthOfField != null)
                {
                    FPSCameraWeaponDepthOfField.enabled = AmandsGraphicsPlugin.WeaponDepthOfField.Value != EWeaponDepthOfField.Off;
                    FPSCameraWeaponDepthOfField.aperture = AmandsGraphicsPlugin.WeaponDOFAperture.Value;
                    FPSCameraWeaponDepthOfField.focalSize = 100f;
                    FPSCameraWeaponDepthOfField.blurSampleCount = AmandsGraphicsPlugin.WeaponDOFBlurSampleCount.Value;
                }
                return;
            }

        }
        catch (System.Exception e)
        {
            LogSectionFailure("nvg", e);
        }
        try
        {
            if (FPSCameraHBAO != null)
            {
                if (AmandsGraphicsPlugin.HBAO.Value == EEnabledFeature.On)
                {
                    switch (scene)
                    {
                        case "Laboratory_Scripts":
                            FPSCameraHBAOAOSettings.intensity = AmandsGraphicsPlugin.LabsHBAOIntensity.Value;
                            FPSCameraHBAOColorBleedingSettings.saturation = AmandsGraphicsPlugin.LabsHBAOSaturation.Value;
                            FPSCameraHBAOColorBleedingSettings.albedoMultiplier = AmandsGraphicsPlugin.LabsHBAOAlbedoMultiplier.Value;
                            break;
                        default:
                            FPSCameraHBAOAOSettings.intensity = AmandsGraphicsPlugin.HBAOIntensity.Value;
                            FPSCameraHBAOColorBleedingSettings.saturation = AmandsGraphicsPlugin.HBAOSaturation.Value;
                            FPSCameraHBAOColorBleedingSettings.albedoMultiplier = AmandsGraphicsPlugin.HBAOAlbedoMultiplier.Value;
                            break;
                    }
                    FPSCameraHBAO.aoSettings = FPSCameraHBAOAOSettings;
                    FPSCameraHBAO.colorBleedingSettings = FPSCameraHBAOColorBleedingSettings;
                }
                else
                {
                    FPSCameraHBAO.aoSettings = defaultFPSCameraHBAOAOSettings;
                    FPSCameraHBAO.colorBleedingSettings = defaultFPSCameraHBAOColorBleedingSettings;
                }
            }
        }
        catch (System.Exception e)
        {
            LogSectionFailure("hbao", e);
        }
        try
        {
            if (FPSCameraPrismEffects != null)
            {
                if (NVG)
                {
                    switch (AmandsGraphicsPlugin.NVGTonemap.Value)
                    {
                        case ETonemap.Default:
                            DefaultTonemap();
                            break;
                        case ETonemap.ACES:
                            ACESTonemap();
                            break;
                        case ETonemap.Filmic:
                            FilmicTonemap();
                            break;
                    }
                }
                else
                {
                    switch (AmandsGraphicsPlugin.Tonemap.Value)
                    {
                        case EGlobalTonemap.Default:
                            DefaultTonemap();
                            break;
                        case EGlobalTonemap.ACES:
                            ACESTonemap();
                            break;
                        case EGlobalTonemap.Filmic:
                            FilmicTonemap();
                            break;
                        case EGlobalTonemap.PerMap:
                            PerMapTonemap();
                            break;
                    }
                }
                FPSCameraPrismEffects.useLut = AmandsGraphicsPlugin.UseBSGLUT.Value ? defaultuseLut : false;
                string tonemapLog = "[AmandsGraphics] Tonemap mode " + AmandsGraphicsPlugin.Tonemap.Value + ", scene key '" + scene + "', type " + FPSCameraPrismEffects.tonemapType + ", toneValues " + FPSCameraPrismEffects.toneValues + ", secondary " + FPSCameraPrismEffects.secondaryToneValues + ".";
                if (tonemapLog != lastTonemapLog)
                {
                    lastTonemapLog = tonemapLog;
                    AmandsGraphicsPlugin.Log.LogInfo(tonemapLog);
                }
            }
        }
        catch (System.Exception e)
        {
            LogSectionFailure("tonemap", e);
        }
        try
        {
            foreach (var BloomAndFlares in FPSCameraBloomAndFlares)
            {
                BloomAndFlares.Key.bloomIntensity = BloomAndFlares.Value * AmandsGraphicsPlugin.BloomIntensity.Value;
            }
        }
        catch (System.Exception e)
        {
            LogSectionFailure("bloom", e);
        }
        ApplySunColor();
        ApplySkyColor();
        try
        {
            if (FPSCameraCC_Vintage != null)
            {
                FPSCameraCC_Vintage.enabled = AmandsGraphicsPlugin.UseBSGCC_Vintage.Value;
            }
            if (FPSCameraCC_Sharpen != null)
            {
                if (AmandsGraphicsPlugin.UseBSGCC_Sharpen.Value)
                {
                    FPSCameraCC_Sharpen.enabled = defaultFPSCameraSharpen;
                    FPSCameraCC_Sharpen.rampOffsetR = defaultrampOffsetR;
                    FPSCameraCC_Sharpen.rampOffsetG = defaultrampOffsetG;
                    FPSCameraCC_Sharpen.rampOffsetB = defaultrampOffsetB;
                }
                else
                {
                    FPSCameraCC_Sharpen.enabled = true;
                    FPSCameraCC_Sharpen.rampOffsetR = 0f;
                    FPSCameraCC_Sharpen.rampOffsetG = 0f;
                    FPSCameraCC_Sharpen.rampOffsetB = 0f;
                }
            }
            if (FPSCameraColorCorrectionCurves != null)
            {
                FPSCameraColorCorrectionCurves.enabled = AmandsGraphicsPlugin.UseBSGColorCorrectionCurves.Value;
            }
            // NVG FIX
            if (NVG && AmandsGraphicsPlugin.NVGOriginalColor.Value)
            {
                if (FPSCameraPrismEffects != null)
                {
                    FPSCameraPrismEffects.useLut = defaultuseLut;
                }
                if (FPSCameraCC_Vintage != null)
                {
                    FPSCameraCC_Vintage.enabled = defaultFPSCameraCC_Vintage;
                }
                if (FPSCameraCC_Sharpen != null)
                {
                    FPSCameraCC_Sharpen.enabled = defaultFPSCameraSharpen;
                    FPSCameraCC_Sharpen.rampOffsetR = defaultrampOffsetR;
                    FPSCameraCC_Sharpen.rampOffsetG = defaultrampOffsetG;
                    FPSCameraCC_Sharpen.rampOffsetB = defaultrampOffsetB;
                }
                if (FPSCameraColorCorrectionCurves != null)
                {
                    FPSCameraColorCorrectionCurves.enabled = defaultFPSCameraColorCorrectionCurves;
                }
            }
        }
        catch (System.Exception e)
        {
            LogSectionFailure("color correction", e);
        }
    }
    private void ResetGraphics()
    {
        PruneDeadLights();
        foreach (KeyValuePair<Light, float> changedLight in registeredLights)
        {
            changedLight.Key.range = changedLight.Value;
        }
        foreach (KeyValuePair<VolumetricLight, float> changedVolumetricLight in registeredVolumetricLights)
        {
            changedVolumetricLight.Key.ExtinctionCoef = changedVolumetricLight.Value;
            if (changedVolumetricLight.Key.VolumetricMaterial != null)
            {
                changedVolumetricLight.Key.VolumetricMaterial.SetVector("_VolumetricLight", new Vector4(changedVolumetricLight.Key.ScatteringCoef, changedVolumetricLight.Key.ExtinctionCoef, AmandsGraphicsPlugin.FlashlightRange.Value, 1f - changedVolumetricLight.Key.SkyboxExtinctionCoef));
            }
        }
        GraphicsSettings.lightsUseLinearIntensity = defaultLightsUseLinearIntensity;
        if (FPSCameraHBAO != null)
        {
            FPSCameraHBAO.aoSettings = defaultFPSCameraHBAOAOSettings;
            FPSCameraHBAO.colorBleedingSettings = defaultFPSCameraHBAOColorBleedingSettings;
        }
        if (FPSCameraWeaponDepthOfField != null)
        {
            FPSCameraWeaponDepthOfField.enabled = defaultFPSCameraWeaponDepthOfField;
            FPSCameraWeaponDepthOfField.aperture = defaultFPSCameraWeaponDepthOfFieldAperture;
            FPSCameraWeaponDepthOfField.focalLength = defaultFPSCameraWeaponDepthOfFieldFocalLength;
            FPSCameraWeaponDepthOfField.focalSize = defaultFPSCameraWeaponDepthOfFieldFocalSize;
            FPSCameraWeaponDepthOfField.maxBlurSize = defaultFPSCameraWeaponDepthOfFieldMaxBlurSize;
            FPSCameraWeaponDepthOfField.blurSampleCount = defaultFPSCameraWeaponDepthOfFieldBlurSampleCount;
        }
        if (FPSCameraPrismEffects != null)
        {
            FPSCameraPrismEffects.tonemapType = Prism.Utils.TonemapType.Filmic;
            FPSCameraPrismEffects.toneValues = defaulttoneValues;
            FPSCameraPrismEffects.secondaryToneValues = defaultsecondaryToneValues;
            FPSCameraPrismEffects.useLut = defaultuseLut;
        }
        if (levelSettings != null)
        {
            if (IsAdditiveMap())
            {
                RestoreAmbient();
            }
            else
            {
                levelSettings.SkyColor = defaultSkyColor;
                levelSettings.EquatorColor = defaultEquatorColor;
                levelSettings.GroundColor = defaultGroundColor;
            }
            levelSettings.NightVisionSkyColor = defaultNightVisionSkyColor;
            levelSettings.NightVisionEquatorColor = defaultNightVisionEquatorColor;
            levelSettings.NightVisionGroundColor = defaultNightVisionGroundColor;
        }
        foreach (var BloomAndFlares in FPSCameraBloomAndFlares)
        {
            BloomAndFlares.Key.bloomIntensity = BloomAndFlares.Value;
        }
        if (SunGradientUsable())
        {
            weatherController.TimeOfDayController.LightColor.colorKeys = defaultGradientColorKeys;
        }
        if (toDController != null)
        {
            toDController.AmbientContrast = defaultAmbientContrast;
            toDController.ScatteringBrightnessMultiplier = defaultScatteringBrightnessMultiplier;
        }
        RestoreSkyScatter();
        if (tOD_Sky != null)
        {
            tOD_Sky.Sun.MeshBrightness = defaultSunMeshBrightness;
            tOD_Sky.Moon.MeshBrightness = 0.8f;
            tOD_Sky.Moon.MeshContrast = 1f;
            tOD_Sky.Night.LightIntensity = defaultLightIntensity;
        }
        if (FPSCameraNightVision)
        {
            try
            {
                FPSCameraNightVision.NoiseIntensity = defaultNightVisionNoiseIntensity;
                FPSCameraNightVision.ApplySettings();
            }
            catch (System.Exception e)
            {
                LogSectionFailure("nvg reset", e);
            }
        }
        if (FPSCameraCC_Vintage != null)
        {
            FPSCameraCC_Vintage.enabled = defaultFPSCameraCC_Vintage;
        }
        if (FPSCameraCC_Sharpen != null)
        {
            FPSCameraCC_Sharpen.enabled = defaultFPSCameraSharpen;
            FPSCameraCC_Sharpen.rampOffsetR = defaultrampOffsetR;
            FPSCameraCC_Sharpen.rampOffsetG = defaultrampOffsetG;
            FPSCameraCC_Sharpen.rampOffsetB = defaultrampOffsetB;
        }
        if (FPSCameraColorCorrectionCurves != null)
        {
            FPSCameraColorCorrectionCurves.enabled = defaultFPSCameraColorCorrectionCurves;
        }
    }
    private void DefaultTonemap()
    {
        if (FPSCameraPrismEffects != null)
        {
            FPSCameraPrismEffects.tonemapType = Prism.Utils.TonemapType.Filmic;
            FPSCameraPrismEffects.toneValues = defaulttoneValues;
            FPSCameraPrismEffects.secondaryToneValues = defaultsecondaryToneValues;
            FPSCameraPrismEffects.toneValues += new Vector3(0f, (AmandsGraphicsPlugin.Brightness.Value - 0.5f), 0f);
        }
    }
    private void ACESTonemap()
    {
        if (FPSCameraPrismEffects != null)
        {
            FPSCameraPrismEffects.tonemapType = Prism.Utils.TonemapType.ACES;
            switch (scene)
            {
                case "Sandbox_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.GroundZeroACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.GroundZeroACESS.Value;
                    break;
                case "City_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.StreetsACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.StreetsACESS.Value;
                    break;
                case "Laboratory_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.LabsACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.LabsACESS.Value;
                    break;
                case "custom_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.CustomsACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.CustomsACESS.Value;
                    break;
                case "Factory_Rework_Day_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.FactoryACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.FactoryACESS.Value;
                    break;
                case "Factory_Rework_Night_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.FactoryNightACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.FactoryNightACESS.Value;
                    break;
                case "Lighthouse_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.LighthouseACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.LighthouseACESS.Value;
                    break;
                case "Shopping_Mall_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.InterchangeACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.InterchangeACESS.Value;
                    break;
                case "woods_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.WoodsACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.WoodsACESS.Value;
                    break;
                case "Reserve_Base_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.ReserveACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.ReserveACESS.Value;
                    break;
                case "shoreline_scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.ShorelineACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.ShorelineACESS.Value;
                    break;
                case "Icebreaker_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.IcebreakerACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.IcebreakerACESS.Value;
                    break;
                case "Terminal_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.TerminalACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.TerminalACESS.Value;
                    break;
                case "Labyrinth_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.LabyrinthACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.LabyrinthACESS.Value;
                    break;
                default:
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.HideoutACES.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.HideoutACESS.Value;
                    break;
            }
            FPSCameraPrismEffects.toneValues += new Vector3(0f, (AmandsGraphicsPlugin.Brightness.Value - 0.5f) * 4f, 0f);
        }
    }
    private void FilmicTonemap()
    {
        if (FPSCameraPrismEffects != null)
        {
            FPSCameraPrismEffects.tonemapType = Prism.Utils.TonemapType.Filmic;
            switch (scene)
            {
                case "Sandbox_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.GroundZeroFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.GroundZeroFilmicS.Value;
                    break;
                case "City_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.StreetsFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.StreetsFilmicS.Value;
                    break;
                case "Laboratory_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.LabsFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.LabsFilmicS.Value;
                    break;
                case "custom_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.CustomsFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.CustomsFilmicS.Value;
                    break;
                case "Factory_Rework_Day_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.FactoryFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.FactoryFilmicS.Value;
                    break;
                case "Factory_Rework_Night_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.FactoryNightFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.FactoryNightFilmicS.Value;
                    break;
                case "Lighthouse_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.LighthouseFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.LighthouseFilmicS.Value;
                    break;
                case "Shopping_Mall_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.InterchangeFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.InterchangeFilmicS.Value;
                    break;
                case "woods_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.WoodsFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.WoodsFilmicS.Value;
                    break;
                case "Reserve_Base_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.ReserveFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.ReserveFilmicS.Value;
                    break;
                case "shoreline_scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.ShorelineFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.ShorelineFilmicS.Value;
                    break;
                case "Icebreaker_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.IcebreakerFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.IcebreakerFilmicS.Value;
                    break;
                case "Terminal_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.TerminalFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.TerminalFilmicS.Value;
                    break;
                case "Labyrinth_Scripts":
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.LabyrinthFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.LabyrinthFilmicS.Value;
                    break;
                default:
                    FPSCameraPrismEffects.toneValues = AmandsGraphicsPlugin.HideoutFilmic.Value;
                    FPSCameraPrismEffects.secondaryToneValues = AmandsGraphicsPlugin.HideoutFilmicS.Value;
                    break;
            }
            FPSCameraPrismEffects.toneValues += new Vector3(0f, (AmandsGraphicsPlugin.Brightness.Value - 0.5f), 0f);
        }
    }
    private void PerMapTonemap()
    {
        if (FPSCameraPrismEffects != null)
        {
            ETonemap tonemap = ETonemap.ACES;
            switch (scene)
            {
                case "Sandbox_Scripts":
                    tonemap = AmandsGraphicsPlugin.GroundZeroTonemap.Value;
                    break;
                case "City_Scripts":
                    tonemap = AmandsGraphicsPlugin.StreetsTonemap.Value;
                    break;
                case "Laboratory_Scripts":
                    tonemap = AmandsGraphicsPlugin.LabsTonemap.Value;
                    break;
                case "custom_Scripts":
                    tonemap = AmandsGraphicsPlugin.CustomsTonemap.Value;
                    break;
                case "Factory_Rework_Day_Scripts":
                    tonemap = AmandsGraphicsPlugin.FactoryTonemap.Value;
                    break;
                case "Factory_Rework_Night_Scripts":
                    tonemap = AmandsGraphicsPlugin.FactoryNightTonemap.Value;
                    break;
                case "Lighthouse_Scripts":
                    tonemap = AmandsGraphicsPlugin.LighthouseTonemap.Value;
                    break;
                case "Shopping_Mall_Scripts":
                    tonemap = AmandsGraphicsPlugin.InterchangeTonemap.Value;
                    break;
                case "woods_Scripts":
                    tonemap = AmandsGraphicsPlugin.WoodsTonemap.Value;
                    break;
                case "Reserve_Base_Scripts":
                    tonemap = AmandsGraphicsPlugin.ReserveTonemap.Value;
                    break;
                case "shoreline_scripts":
                    tonemap = AmandsGraphicsPlugin.ShorelineTonemap.Value;
                    break;
                case "Icebreaker_Scripts":
                    tonemap = AmandsGraphicsPlugin.IcebreakerTonemap.Value;
                    break;
                case "Terminal_Scripts":
                    tonemap = AmandsGraphicsPlugin.TerminalTonemap.Value;
                    break;
                case "Labyrinth_Scripts":
                    tonemap = AmandsGraphicsPlugin.LabyrinthTonemap.Value;
                    break;
                default:
                    tonemap = AmandsGraphicsPlugin.HideoutTonemap.Value;
                    break;
            }
            switch (tonemap)
            {
                case ETonemap.Default:
                    DefaultTonemap();
                    break;
                case ETonemap.ACES:
                    ACESTonemap();
                    break;
                case ETonemap.Filmic:
                    FilmicTonemap();
                    break;
            }
        }
    }
    private void SettingsUpdated(object sender, EventArgs e)
    {
        if ((AmandsGraphicsPlugin.SurroundDepthOfField.Value != EDepthOfField.Off || AmandsGraphicsPlugin.UIDepthOfField.Value != EUIDepthOfField.Off || AmandsGraphicsPlugin.OpticDepthOfField.Value != EDepthOfField.Off) && Graphics.activeTier == GraphicsTier.Tier2)
        {
            PreloaderUI.Instance.CloseErrorScreen();
            PreloaderUI.Instance.ShowErrorScreen("High-Quality Color is Off", "Enable High-Quality Color on Graphics Settings for SurroundDOF, UIDOF and OpticDOF to work as intended");
        }
        if (GraphicsMode)
        {
            UpdateAmandsGraphics();
        }
    }
    public void AmandsToggleText(bool Enabled)
    {
        if (AmandsToggleTextUIGameObject == null)
        {
            return;
        }

        if (amandsToggleText == null)
        {
            AmandsToggleTextGameObject = new GameObject("AmandsToggleTextGameObject");
            AmandsToggleTextGameObject.transform.SetParent(AmandsToggleTextUIGameObject.transform);
            amandsToggleText = AmandsToggleTextGameObject.AddComponent<AmandsToggleText>();
            amandsToggleText.text = "AMANDS " + (Enabled ? "<b>ON</b>" : "<b>OFF</b>");
        }
        else
        {
            amandsToggleText.UpdateText("AMANDS " + (Enabled ? "<b>ON</b>" : "<b>OFF</b>"));
        }
    }
    public static void CreateGameObjects(Transform parent)
    {
        AmandsToggleTextUIGameObject = new GameObject("AmandsToggleText");
        AmandsToggleTextUITransform = AmandsToggleTextUIGameObject.AddComponent<RectTransform>();
        AmandsToggleTextUIGameObject.transform.SetParent(parent);
        AmandsToggleTextUITransform.anchorMin = Vector2.zero;
        AmandsToggleTextUITransform.anchorMax = Vector2.zero;
        AmandsToggleTextUITransform.sizeDelta = new Vector2(0f, 0f);
        AmandsToggleTextUIVerticalLayoutGroup = AmandsToggleTextUIGameObject.AddComponent<VerticalLayoutGroup>();
        AmandsToggleTextUIVerticalLayoutGroup.childControlHeight = false;
        ContentSizeFitter contentSizeFitter = AmandsToggleTextUIGameObject.AddComponent<ContentSizeFitter>();
        contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        AmandsToggleTextUITransform.localPosition = new Vector2((Screen.width / 2) - 100, -420.0f);
        AmandsToggleTextUITransform.pivot = new Vector2(1f, 0f);
    }
    public static void DestroyGameObjects()
    {
        if (AmandsToggleTextUIGameObject != null)
        {
            Destroy(AmandsToggleTextUIGameObject);
        }
    }
}
