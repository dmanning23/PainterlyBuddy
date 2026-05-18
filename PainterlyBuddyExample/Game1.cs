using PainterlyBuddy;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace PainterlyBuddyExample
{
    public class Game1 : Game
    {
        GraphicsDeviceManager _graphics;
        SpriteBatch _spriteBatch;
        Texture2D _background;
        PainterlyEffect _painterly;

        static readonly PainterlySettings[] _presets =
        {
            PainterlySettings.Subtle,
            PainterlySettings.Classic,
            PainterlySettings.Expressive,
        };
        int _presetIndex = 0;
        KeyboardState _prevKeys;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this)
            {
                GraphicsProfile = GraphicsProfile.HiDef
            };
            Content.RootDirectory = "Content";
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _painterly   = new PainterlyEffect(GraphicsDevice, Content);
            _painterly.Settings = _presets[_presetIndex];
            _background  = Content.Load<Texture2D>("Braid_screenshot8");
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

            _prevKeys = keys;
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            _painterly.BeginCapture();

            _spriteBatch.Begin();
            _spriteBatch.Draw(_background,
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
