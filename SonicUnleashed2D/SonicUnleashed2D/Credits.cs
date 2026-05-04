using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class Credits : State
    {
        private List<Component> _components;

        public bool changedState = false;

        public Credits(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            credits = content.Load<Texture2D>("Credits");
            buttonSelection = new Vector2(1500, 1000);

            var backGameButton = new Button(RedbuttonTexture, buttonFont)
            {
                Position = new Vector2(1500, 1000),
                rectangle = new Rectangle(1500, 1000, 350, 50),
                Text = "Go Back",
            };

            backGameButton.Click += backGameButton_Click;

            _components = new List<Component>()
            {
                backGameButton,
            };
        }
        private void backGameButton_Click(object sender, EventArgs e)
        {
            _game.changeState(new MenuState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(credits, new Rectangle(0, 0, 1920, 1080), Color.White);

            foreach (var component in _components)
                component.Draw(gameTime, spriteBatch);

            if (Globals.Controller == true)
            {
                spriteBatch.Draw(buttonSelectionTXTR, new Rectangle((int)buttonSelection.X, (int)buttonSelection.Y, 350, 50), Color.White);
            }

            spriteBatch.End();
        }

        public override void PostUpdate(GameTime gameTime)
        {

        }

        public override void Update(GameTime gameTime, SpriteBatch spriteBatch)
        {
            foreach (var component in _components)
                component.Update(gameTime);

            if (Globals.Controller == true)
            {
                if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed)
                {
                    _game.changeState(new MenuState(_game, _graphicsDevice, _content));
                    changedState = true;
                    buttonPressed.Play();
                }
            }

            if (EndlessPossibiltyLoop.State != SoundState.Playing)
            {
                EndlessPossibiltyLoop.Play();
            }

            if (changedState == true)
            {
                EndlessPossibiltyLoop.Stop();
            }
        }
    }
}