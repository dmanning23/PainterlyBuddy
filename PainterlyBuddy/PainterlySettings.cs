using Microsoft.Xna.Framework;

namespace PainterlyBuddy
{
    public struct PainterlySettings
    {
        public int KernelRadius;
        public int Passes;
        public float SaturationBoost;
        public float CanvasStrength;
        public bool Anisotropic;

        public static readonly PainterlySettings Subtle = new PainterlySettings
        {
            KernelRadius    = 2,
            Passes          = 1,
            SaturationBoost = 1.1f,
            CanvasStrength  = 0.15f,
            Anisotropic     = false,
        };

        public static readonly PainterlySettings Classic = new PainterlySettings
        {
            KernelRadius    = 4,
            Passes          = 1,
            SaturationBoost = 1.4f,
            CanvasStrength  = 0.35f,
            Anisotropic     = false,
        };

        public static readonly PainterlySettings Expressive = new PainterlySettings
        {
            KernelRadius    = 6,
            Passes          = 2,
            SaturationBoost = 1.8f,
            CanvasStrength  = 0.55f,
            Anisotropic     = true,
        };

        public static PainterlySettings Lerp(PainterlySettings a, PainterlySettings b, float t)
        {
            t = MathHelper.Clamp(t, 0f, 1f);
            return new PainterlySettings
            {
                KernelRadius    = (int)MathHelper.Lerp(a.KernelRadius, b.KernelRadius, t),
                Passes          = t < 0.5f ? a.Passes       : b.Passes,
                SaturationBoost = MathHelper.Lerp(a.SaturationBoost, b.SaturationBoost, t),
                CanvasStrength  = MathHelper.Lerp(a.CanvasStrength,  b.CanvasStrength,  t),
                Anisotropic     = t < 0.5f ? a.Anisotropic  : b.Anisotropic,
            };
        }
    }
}
