using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace PainterlyBuddy
{
    public class PainterlyEffect : IDisposable
    {
        private GraphicsDevice _graphics;
        private SpriteBatch _spriteBatch;
        private Effect _shader;
        private RenderTarget2D _capture;
        private RenderTarget2D _pingPong;
        private bool _disposed;

        public PainterlySettings Settings { get; set; }
        public float CanvasPixelPeriod { get; set; } = 2.5f;

        public PainterlyEffect(GraphicsDevice graphics, ContentManager content)
        {
            _graphics    = graphics;
            Settings     = PainterlySettings.Classic;
            _shader      = content.Load<Effect>("PainterlyShader");
            _spriteBatch = new SpriteBatch(graphics);
            CreateRenderTargets();
        }

        private void CreateRenderTargets()
        {
            _capture?.Dispose();
            _pingPong?.Dispose();
            var w = _graphics.Viewport.Width;
            var h = _graphics.Viewport.Height;
            _capture  = new RenderTarget2D(_graphics, w, h);
            _pingPong = new RenderTarget2D(_graphics, w, h);
        }

        /// <summary>
        /// Redirects rendering into an internal capture target. Call before your scene draw calls.
        /// After <see cref="Apply"/>, output goes to the backbuffer — HUD draws placed after
        /// <see cref="Apply"/> are unaffected by the filter.
        /// </summary>
        public void BeginCapture()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            if (_capture.Width  != _graphics.Viewport.Width ||
                _capture.Height != _graphics.Viewport.Height)
            {
                CreateRenderTargets();
            }

            _graphics.SetRenderTarget(_capture);
            _graphics.Clear(Color.Transparent);
        }

        /// <summary>
        /// Applies the Kuwahara shader and draws the result to the backbuffer.
        /// When <see cref="PainterlySettings.Passes"/> is 2, the full filter runs twice
        /// for a compounded effect.
        /// </summary>
        public void Apply()
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            var settings = GetEffectiveSettings();

            // Two-pass: Kuwahara runs twice; saturation+canvas only on the final pass.
            if (settings.Passes == 2)
            {
                _graphics.SetRenderTarget(_pingPong);
                _graphics.Clear(Color.Transparent);
                ApplyPass(_capture, settings, finalPass: false);

                _graphics.SetRenderTarget(null);
                ApplyPass(_pingPong, settings, finalPass: true);
            }
            else
            {
                _graphics.SetRenderTarget(null);
                ApplyPass(_capture, settings, finalPass: true);
            }
        }

        private PainterlySettings GetEffectiveSettings()
        {
            var s = Settings;
            if (_graphics.GraphicsProfile == GraphicsProfile.Reach)
            {
                s.KernelRadius = Math.Min(s.KernelRadius, 4);
                s.Anisotropic  = false;
            }
            s.KernelRadius = Math.Clamp(s.KernelRadius, 1, 8);
            return s;
        }

        private void ApplyPass(RenderTarget2D source, PainterlySettings settings, bool finalPass)
        {
            _shader.Parameters["TexelSize"].SetValue(
                new Vector2(1f / source.Width, 1f / source.Height));
            _shader.Parameters["KernelRadius"].SetValue(settings.KernelRadius);
            _shader.Parameters["SaturationBoost"].SetValue(settings.SaturationBoost);
            _shader.Parameters["CanvasStrength"].SetValue(settings.CanvasStrength);
            _shader.Parameters["CanvasFrequency"].SetValue(new Vector2(
                2f * source.Width  / CanvasPixelPeriod,
                2f * source.Height / CanvasPixelPeriod));
            _shader.Parameters["FinalPass"].SetValue(finalPass);
            _shader.Parameters["Anisotropic"]?.SetValue(settings.Anisotropic);

            var vp = _graphics.Viewport;
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque,
                               null, null, null, _shader);
            _spriteBatch.Draw(source, new Rectangle(0, 0, vp.Width, vp.Height), Color.White);
            _spriteBatch.End();
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _capture?.Dispose();
            _pingPong?.Dispose();
            _spriteBatch?.Dispose();
            _shader?.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
