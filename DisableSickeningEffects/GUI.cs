using VoidManager.CustomGUI;
using VoidManager.Utilities;

namespace DisableSickeningEffects
{
    internal class GUI : ModSettingsMenu
    {
        public override string Name()
        {
            return MyPluginInfo.USERS_PLUGIN_NAME;
        }

        public override void Draw()
        {
            if (GUITools.DrawButtonSelected($"Malfunction Surge FX: {(Configs.AllowMalfunctionSurgeVFX.Value ? "Enabled" : "Disabled")}", Configs.AllowMalfunctionSurgeVFX.Value))
            {
                Configs.AllowMalfunctionSurgeVFX.Value = !Configs.AllowMalfunctionSurgeVFX.Value;
            }

            if (GUITools.DrawButtonSelected($"Glitch PostFX: {(Configs.AllowGlitchPostFX.Value ? "Enabled" : "Disabled")}", Configs.AllowGlitchPostFX.Value))
            {
                Configs.AllowGlitchPostFX.Value = !Configs.AllowGlitchPostFX.Value;
            }

            if (GUITools.DrawButtonSelected($"Blackhole Warp FX: {(Configs.AllowBlackholeWarpFX.Value ? "Enabled" : "Disabled")}", Configs.AllowBlackholeWarpFX.Value))
            {
                Configs.AllowBlackholeWarpFX.Value = !Configs.AllowBlackholeWarpFX.Value;
                if (Patches.lastBlackHoleFX != null) Patches.lastBlackHoleFX.enabled = Configs.AllowBlackholeWarpFX.Value;
            }

            if (GUITools.DrawButtonSelected($"Blur PostFX: {(Configs.AllowBlurPostFX.Value ? "Enabled" : "Disabled")}", Configs.AllowBlurPostFX.Value))
            {
                Configs.AllowBlurPostFX.Value = !Configs.AllowBlurPostFX.Value;
            }
        }
    }
}
