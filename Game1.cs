using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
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

        List<Texture2D> shipTextures;

        Random generator;

        float titleFade;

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
            generator = new Random();
            Window.Title = "Content, Scaling and Text";
            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            shipRect = new Rectangle((generator.Next(725)), generator.Next(400), 75, 100);
            bgRect = window;
            titleFade = 0f;

            shipTextures = new List<Texture2D>();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            bgTexture = Content.Load<Texture2D>("Images/space_background");
            for (int i = 1; i <= 5; i++)
            {
                shipTextures.Add(Content.Load<Texture2D>($"Images/enterprise_{i}"));
            }
            shipTexture = shipTextures[generator.Next(shipTextures.Count)];
            titleFont = Content.Load<SpriteFont>("Fonts/TitleFont");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            titleFade += 0.005f;

            if (titleFade >= 1f)
            {
                titleFade = 1f;
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            _spriteBatch.Draw(bgTexture, bgRect, Color.White);
            _spriteBatch.Draw(shipTexture, shipRect, Color.White);
            _spriteBatch.Draw(shipTexture, shipRect, null, Color.White * 0.1f, 3.14f, new Vector2(0,0), SpriteEffects.None, 1f);
            _spriteBatch.DrawString(titleFont, "Space", new Vector2(300, 10), Color.Yellow * titleFade);
            _spriteBatch.DrawString(titleFont, "Live long and prosper", new Vector2(75, 300), Color.White);


            _spriteBatch.End();
            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
