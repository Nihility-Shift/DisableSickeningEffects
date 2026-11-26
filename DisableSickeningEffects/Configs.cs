using BepInEx.Configuration;

namespace DisableSickeningEffects
{
    internal static class Configs
    {
        internal static void Load(ConfigFile config)
        {
            AllowMalfunctionSurgeVFX = config.Bind("General", "AllowMalfunctionSurgeVFX", false);
            AllowGlitchPostFX = config.Bind("General", "AllowGlitchPostFX", false);
            AllowBlackholeWarpFX = config.Bind("General", "AllowBlackholeWarpFX", false);
            AllowBlurPostFX = config.Bind("General", "AllowBlurPostFX", false);
        }

        internal static ConfigEntry<bool> AllowMalfunctionSurgeVFX;
        internal static ConfigEntry<bool> AllowGlitchPostFX;

        internal static ConfigEntry<bool> AllowBlackholeWarpFX;

        internal static ConfigEntry<bool> AllowBlurPostFX;
    }
}
