using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace PainterlyBuddy
{
    public class PainterlyEffect : IDisposable
    {
        #region Fields

        SpriteBatch SpriteBatch { get; set; }
        GraphicsDevice GraphicsDevice { get; set; }

        Effect painterlyEffect;

        RenderTargetBinding[] prevRenderTargets;

        //TODO: does it need all these render targets

        RenderTarget2D sceneRenderTarget;
        RenderTarget2D renderTarget1;
        RenderTarget2D renderTarget2;

        // Choose what display settings the bloom should use.
        public PainterlySettings Settings
        {
            get { return settings; }
            set { settings = value; }
        }

        PainterlySettings settings = PainterlySettings.Classic;

        #endregion

        #region Initialization

        public PainterlyEffect()
        {
        }

        /// <summary>
        /// Load your graphics content.
        /// </summary>
        public void LoadContent(SpriteBatch spriteBatch, ContentManager content, GraphicsDeviceManager device)
        {
            SpriteBatch = spriteBatch;
            GraphicsDevice = device.GraphicsDevice;

            //TODO: load effects?
            //painterlyEffect = content.Load<Effect>("PainterlyExtract");

            // Look up the resolution and format of our main backbuffer.
            PresentationParameters pp = GraphicsDevice.PresentationParameters;

            int width = pp.BackBufferWidth;
            int height = pp.BackBufferHeight;

            SurfaceFormat format = pp.BackBufferFormat;

            // Create a texture for rendering the main scene, prior to applying bloom.
            sceneRenderTarget = new RenderTarget2D(GraphicsDevice, width, height, false,
                                                   format, pp.DepthStencilFormat, pp.MultiSampleCount,
                                                   RenderTargetUsage.PreserveContents);

            // Create two rendertargets for the bloom processing. These are half the
            // size of the backbuffer, in order to minimize fillrate costs. Reducing
            // the resolution in this way doesn't hurt quality, because we are going
            // to be blurring the bloom images in any case.
            width /= 2;
            height /= 2;

            renderTarget1 = new RenderTarget2D(GraphicsDevice, width, height, false, format, DepthFormat.None);
            renderTarget2 = new RenderTarget2D(GraphicsDevice, width, height, false, format, DepthFormat.None);
        }

        /// <summary>
        /// Unload your graphics content.
        /// </summary>
        public void Dispose()
        {
            sceneRenderTarget.Dispose();
            renderTarget1.Dispose();
            renderTarget2.Dispose();

            sceneRenderTarget = null;
            renderTarget1 = null;
            renderTarget2 = null;
        }

        #endregion

        #region Draw

        /// <summary>
        /// This should be called at the very start of the scene rendering. The bloom
        /// component uses it to redirect drawing into its custom rendertarget, so it
        /// can capture the scene image in preparation for applying the bloom filter.
        /// </summary>
        public void BeginDraw()
        {
            prevRenderTargets = GraphicsDevice.GetRenderTargets();
            GraphicsDevice.SetRenderTarget(sceneRenderTarget);
        }

        /// <summary>
        /// This is where it all happens. Grabs a scene that has already been rendered,
        /// and uses postprocess magic to add a glowing bloom effect over the top of it.
        /// </summary>
        public void Draw(GameTime gameTime)
        {
            //TODO: do all this logic

            // GraphicsDevice.SamplerStates[1] = SamplerState.LinearClamp;

            // // Pass 1: draw the scene into rendertarget 1, using a
            // // shader that extracts only the brightest parts of the image.
            // bloomExtractEffect.Parameters["BloomThreshold"].SetValue(Settings.BloomThreshold);

            // DrawFullscreenQuad(sceneRenderTarget, renderTarget1, bloomExtractEffect);

            // // Pass 2: draw from rendertarget 1 into rendertarget 2,
            // // using a shader to apply a horizontal gaussian blur filter.
            // SetBlurEffectParameters(1.0f / (float)renderTarget1.Width, 0);

            // DrawFullscreenQuad(renderTarget1, renderTarget2, gaussianBlurEffect);

            // // Pass 3: draw from rendertarget 2 back into rendertarget 1,
            // // using a shader to apply a vertical gaussian blur filter.
            // SetBlurEffectParameters(0, 1.0f / (float)renderTarget1.Height);

            // DrawFullscreenQuad(renderTarget2, renderTarget1, gaussianBlurEffect);

            // // Pass 4: draw both rendertarget 1 and the original scene
            // // image back into the main backbuffer, using a shader that
            // // combines them to produce the final bloomed result.
            // GraphicsDevice.SetRenderTargets(prevRenderTargets);

            // EffectParameterCollection parameters = bloomCombineEffect.Parameters;

            // parameters["BloomIntensity"].SetValue(Settings.BloomIntensity);
            // parameters["BaseIntensity"].SetValue(Settings.BaseIntensity);
            // parameters["BloomSaturation"].SetValue(Settings.BloomSaturation);
            // parameters["BaseSaturation"].SetValue(Settings.BaseSaturation);
            // parameters["BaseTexture"].SetValue(sceneRenderTarget);
            // GraphicsDevice.Textures[1] = sceneRenderTarget;

            // Viewport viewport = GraphicsDevice.Viewport;

            // DrawFullscreenQuad(renderTarget1, viewport.Width, viewport.Height, bloomCombineEffect);
        }

        //TODO: do we need DrawFullscreenQuad methods

        /// <summary>
        /// Helper for drawing a texture into a rendertarget, using
        /// a custom shader to apply postprocessing effects.
        /// </summary>
        void DrawFullscreenQuad(Texture2D texture, RenderTarget2D renderTarget, Effect effect)
        {
            GraphicsDevice.SetRenderTarget(renderTarget);

            DrawFullscreenQuad(texture, renderTarget.Width, renderTarget.Height, effect);
        }

        /// <summary>
        /// Helper for drawing a texture into the current rendertarget,
        /// using a custom shader to apply postprocessing effects.
        /// </summary>
        void DrawFullscreenQuad(Texture2D texture, int width, int height, Effect effect)
        {
            SpriteBatch.Begin(0, BlendState.Opaque, null, null, null, effect);
            SpriteBatch.Draw(texture, new Rectangle(0, 0, width, height), Color.White);
            SpriteBatch.End();
        }

        #endregion
    }
}