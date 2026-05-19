using PainterlyBuddy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using ResolutionBuddy;

namespace PainterlyBuddyExample
{
    public class Game1 : Game
    {
        GraphicsDeviceManager _graphics;
        SpriteBatch _spriteBatch;
        PainterlyEffect _painterly;

        IResolution _resolution;

        static readonly PainterlySettings[] _presets =
        {
            PainterlySettings.Subtle,
            PainterlySettings.Classic,
            PainterlySettings.Expressive,
        };
        int _presetIndex = 0;

        List<Texture2D> BackgroundImages { get; set; } = new List<Texture2D>();
        int _backgroundIndex = 0;

        KeyboardState _prevKeys;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this)
            {
                GraphicsProfile = GraphicsProfile.HiDef
            };
            Content.RootDirectory = "Content";

            _resolution = new ResolutionComponent(this, _graphics, new Point(1280, 720), new Point(1920, 1080), false, false, true);

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _painterly = new PainterlyEffect(GraphicsDevice, Content);
            _painterly.Settings = _presets[_presetIndex];

            BackgroundImages.Add(Content.Load<Texture2D>("Braid_screenshot8"));
            BackgroundImages.Add(Content.Load<Texture2D>("kof"));
            BackgroundImages.Add(Content.Load<Texture2D>("sf2"));
        }

        protected override void Update(GameTime gameTime)
        {
            var keys = Keyboard.GetState();

            if (keys.IsKeyDown(Keys.Escape))
                Exit();

            if (keys.IsKeyDown(Keys.A) && !_prevKeys.IsKeyDown(Keys.A))
            {
                _presetIndex = (_presetIndex + 1) % _presets.Length;
                _painterly.Settings = _presets[_presetIndex];
            }
            if (keys.IsKeyDown(Keys.S) && !_prevKeys.IsKeyDown(Keys.S))
            {
                _backgroundIndex = (_backgroundIndex + 1) % BackgroundImages.Count;
            }

            _prevKeys = keys;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            _painterly.BeginCapture();

            _spriteBatch.Begin();
            _spriteBatch.Draw(BackgroundImages[_backgroundIndex],
                new Rectangle(0, 0,
                    GraphicsDevice.PresentationParameters.BackBufferWidth,
                    GraphicsDevice.PresentationParameters.BackBufferHeight),
                Color.White);
            _spriteBatch.End();

            _painterly.Apply();

            base.Draw(gameTime);
        }

        protected override void UnloadContent()
        {
            _painterly?.Dispose();
            base.UnloadContent();
        }
    }
}
