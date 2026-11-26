using HarmonyLib;
using Presentation.PlayerDamageEffects;
using UnityEngine.Rendering.HighDefinition;
using VFX.Calamities;

namespace DisableSickeningEffects
{
    [HarmonyPatch]
    internal class Patches
    {
        [HarmonyPatch(typeof(InterferenceObserver), "OnInterferenceActivated"), HarmonyPrefix]
        static bool InterferenceTwistBlocker()
        {
            BepinPlugin.Log.LogInfo("Blocking Surge Effect");
            return Configs.AllowMalfunctionSurgeVFX.Value;
        }

        [HarmonyPatch(typeof(PostEffectControllerGlitch), "ProfileUpdate"), HarmonyPrefix]
        static bool GlitchFXBlocker()
        {
            return Configs.AllowGlitchPostFX.Value;
        }

        internal static CustomPassVolume lastBlackHoleFX;

        [HarmonyPatch(typeof(BlackholeFXHandler), "Awake"), HarmonyPostfix]
        static void BlackholeCameraFX(BlackholeFXHandler __instance)
        {
            __instance._customPassVolume.enabled = Configs.AllowBlackholeWarpFX.Value;
            lastBlackHoleFX = __instance._customPassVolume;
        }

        [HarmonyPatch(typeof(PostEffectControllerBlur), "ProfileUpdate"), HarmonyPostfix]
        static void BlurFXBlocker(PostEffectControllerBlur __instance)
        {
            if (!Configs.AllowBlurPostFX.Value) __instance._blur.active = false;
        }
    }
}
