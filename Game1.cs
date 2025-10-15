using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.ComponentModel.Design.Serialization;

namespace MonoGame_Topic_1___Recap
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Texture2D bgTexture;
        Rectangle bgRect;

        Texture2D shipTexture;
        Rectangle shipRect;

        Rectangle window;
        SpriteFont titleFont;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            Window.Title = "Content, Scaling and Text";
            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            shipRect = new Rectangle(10, 10, 75, 100);
            bgRect = window;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            bgTexture = Content.Load<Texture2D>("Images/space_background");
            shipTexture = Content.Load<Texture2D>("Images/enterprise_1");
            titleFont = Content.Load<SpriteFont>("Fonts/TitleFont");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            _spriteBatch.Draw(bgTexture, bgRect, Color.White);
            _spriteBatch.Draw(shipTexture, shipRect, Color.White);
            _spriteBatch.DrawString(titleFont, "Space", new Vector2(300, 10), Color.Yellow);
            _spriteBatch.DrawString(titleFont, "Live long and prosper", new Vector2(100, 300), Color.White);


            _spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
