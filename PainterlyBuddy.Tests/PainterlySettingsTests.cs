using Microsoft.Xna.Framework;
using NUnit.Framework;
using PainterlyBuddy;

namespace PainterlyBuddy.Tests
{
    [TestFixture]
    public class PainterlySettingsTests
    {
        [Test]
        public void Subtle_HasExpectedValues()
        {
            var s = PainterlySettings.Subtle;
            Assert.That(s.KernelRadius, Is.EqualTo(2));
            Assert.That(s.Passes, Is.EqualTo(1));
            Assert.That(s.SaturationBoost, Is.EqualTo(1.1f).Within(0.001f));
            Assert.That(s.CanvasStrength, Is.EqualTo(0.15f).Within(0.001f));
            Assert.That(s.Anisotropic, Is.False);
        }

        [Test]
        public void Classic_HasExpectedValues()
        {
            var s = PainterlySettings.Classic;
            Assert.That(s.KernelRadius, Is.EqualTo(4));
            Assert.That(s.Passes, Is.EqualTo(1));
            Assert.That(s.SaturationBoost, Is.EqualTo(1.4f).Within(0.001f));
            Assert.That(s.CanvasStrength, Is.EqualTo(0.35f).Within(0.001f));
            Assert.That(s.Anisotropic, Is.False);
        }

        [Test]
        public void Expressive_HasExpectedValues()
        {
            var s = PainterlySettings.Expressive;
            Assert.That(s.KernelRadius, Is.EqualTo(6));
            Assert.That(s.Passes, Is.EqualTo(2));
            Assert.That(s.SaturationBoost, Is.EqualTo(1.8f).Within(0.001f));
            Assert.That(s.CanvasStrength, Is.EqualTo(0.55f).Within(0.001f));
            Assert.That(s.Anisotropic, Is.True);
        }

        [Test]
        public void Lerp_AtZero_ReturnsA()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0f);
            Assert.That(result.KernelRadius, Is.EqualTo(2));
            Assert.That(result.Passes, Is.EqualTo(1));
            Assert.That(result.SaturationBoost, Is.EqualTo(1.1f).Within(0.001f));
            Assert.That(result.CanvasStrength, Is.EqualTo(0.15f).Within(0.001f));
            Assert.That(result.Anisotropic, Is.False);
        }

        [Test]
        public void Lerp_AtOne_ReturnsB()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 1f);
            Assert.That(result.KernelRadius, Is.EqualTo(6));
            Assert.That(result.Passes, Is.EqualTo(2));
            Assert.That(result.SaturationBoost, Is.EqualTo(1.8f).Within(0.001f));
            Assert.That(result.CanvasStrength, Is.EqualTo(0.55f).Within(0.001f));
            Assert.That(result.Anisotropic, Is.True);
        }

        [Test]
        public void Lerp_AtHalf_InterpolatesContinuousValues()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.5f);
            Assert.That(result.SaturationBoost, Is.EqualTo(1.45f).Within(0.01f));
            Assert.That(result.CanvasStrength, Is.EqualTo(0.35f).Within(0.01f));
        }

        [Test]
        public void Lerp_KernelRadius_InterpolatesContinuously()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.5f);
            Assert.That(result.KernelRadius, Is.EqualTo(4));
        }

        [Test]
        public void Lerp_Passes_SnapsAtHalf()
        {
            var below = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.49f);
            var above = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.5f);
            Assert.That(below.Passes, Is.EqualTo(1));
            Assert.That(above.Passes, Is.EqualTo(2));
        }

        [Test]
        public void Lerp_Anisotropic_SnapsAtHalf()
        {
            var below = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.49f);
            var above = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 0.5f);
            Assert.That(below.Anisotropic, Is.False);
            Assert.That(above.Anisotropic, Is.True);
        }

        [Test]
        public void Lerp_ClampsT_BelowZero()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, -1f);
            Assert.That(result.SaturationBoost, Is.EqualTo(1.1f).Within(0.001f));
        }

        [Test]
        public void Lerp_ClampsT_AboveOne()
        {
            var result = PainterlySettings.Lerp(PainterlySettings.Subtle, PainterlySettings.Expressive, 2f);
            Assert.That(result.SaturationBoost, Is.EqualTo(1.8f).Within(0.001f));
        }
    }
}
