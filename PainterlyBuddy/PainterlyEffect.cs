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

        public PainterlySettings Settings { get; set; }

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

        public void BeginCapture()
        {
            if (_capture.Width  != _graphics.Viewport.Width ||
                _capture.Height != _graphics.Viewport.Height)
            {
                CreateRenderTargets();
            }

            _graphics.SetRenderTarget(_capture);
            _graphics.Clear(Color.Transparent);
        }

        public void Apply()
        {
            var settings = GetEffectiveSettings();

            if (settings.Passes == 2)
            {
                _graphics.SetRenderTarget(_pingPong);
                _graphics.Clear(Color.Transparent);
                ApplyPass(_capture, settings);

                _graphics.SetRenderTarget(null);
                ApplyPass(_pingPong, settings);
            }
            else
            {
                _graphics.SetRenderTarget(null);
                ApplyPass(_capture, settings);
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

        private void ApplyPass(RenderTarget2D source, PainterlySettings settings)
        {
            _shader.Parameters["TexelSize"].SetValue(
                new Vector2(1f / source.Width, 1f / source.Height));
            _shader.Parameters["KernelRadius"].SetValue(settings.KernelRadius);
            _shader.Parameters["SaturationBoost"].SetValue(settings.SaturationBoost);
            _shader.Parameters["CanvasStrength"].SetValue(settings.CanvasStrength);
            _shader.Parameters["Anisotropic"].SetValue(settings.Anisotropic);

            var vp = _graphics.Viewport;
            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque,
                               null, null, null, _shader);
            _spriteBatch.Draw(source, new Rectangle(0, 0, vp.Width, vp.Height), Color.White);
            _spriteBatch.End();
        }

        public void Dispose()
        {
            _capture?.Dispose();
            _pingPong?.Dispose();
            _spriteBatch?.Dispose();
            _shader?.Dispose();
        }
    }
}
