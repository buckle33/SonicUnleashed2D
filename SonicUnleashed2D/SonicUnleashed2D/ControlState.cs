using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SonicUnleashed2D;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class ControlState : State
    {
        private List<Component> _components;

        public bool changedState = false;

        public ControlState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            background = _content.Load<Texture2D>("ControlScreenC");
            MainMenuBackground = _content.Load<Texture2D>("ControlScreen");
            buttonSelection = new Vector2(1500, 1000);

            var backGameButton = new Button(RedbuttonTexture, buttonFont)
            {
                Position = new Vector2(1500, 1000),
                rectangle = new Rectangle(1500, 1000, 350, 50),
                Text = "Go Back",

            };

            var KBMButton = new Button(GreenbuttonTexture, buttonFont)
            {
                Position = new Vector2(50, 1000),
                rectangle = new Rectangle(50, 1000, 350, 50),
                Text = "Enable KBM",

            };

            var ControllerButton = new Button(GreenbuttonTexture, buttonFont)
            {
                Position = new Vector2(400, 1000),
                rectangle = new Rectangle(400, 1000, 350, 50),
                Text = "Enable Controller",

            };

            backGameButton.Click += backGameButton_Click;
            KBMButton.Click += KBMButton_Click;
            ControllerButton.Click += ControllerButton_Click;

            _components = new List<Component>()
            {
                backGameButton,
                KBMButton,
                ControllerButton,
            };
        }
        private void backGameButton_Click(object sender, EventArgs e)
        {
            _game.changeState(new MenuState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }
        private void KBMButton_Click(object sender, EventArgs e)
        {
            Globals.Controller = false;
            buttonPressed.Play();
        }
        private void ControllerButton_Click(object sender, EventArgs e)
        {
            Globals.Controller = true;
            buttonPressed.Play();
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {

            spriteBatch.Begin();

            if (Globals.Controller == false)
            {
                spriteBatch.Draw(MainMenuBackground, new Rectangle(0, 0, 1920, 1080), Color.White);
            }

            if (Globals.Controller == true)
            {
                spriteBatch.Draw(background, new Rectangle(0, 0, 1920, 1080), Color.White);

                spriteBatch.Draw(buttonSelectionTXTR, new Rectangle((int)buttonSelection.X, (int)buttonSelection.Y, 350, 50), Color.White);
            }



            foreach (var component in _components)
                component.Draw(gameTime, spriteBatch);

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
                if (InputOK)
                {
                    if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X > 0f)
                    {
                        InputOK = false;
                        if (whichButton < 2)
                        {
                            whichButton++;
                        }
                    }
                    if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X < 0f)
                    {
                        InputOK = false;
                        if (whichButton > 1)
                        {
                            whichButton--;
                        }
                    }

                    if (whichButton == 1)
                    {
                        buttonSelection.X = 50;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.Controller = false;
                        }
                    }
                    if (whichButton == 2)
                    {
                        buttonSelection.X = 400;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.Controller = true;
                        }
                    }
                }

                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                {
                    InputOK = true;
                }

                if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed)
                {
                    _game.changeState(new MenuState(_game, _graphicsDevice, _content));
                    changedState = true;
                    buttonPressed.Play();
                }
            }

            if (MainLoop.State != SoundState.Playing)
            {
                MainLoop.Play();
            }

            if (changedState == true)
            {
                MainLoop.Stop();
            }
        }
    }
}