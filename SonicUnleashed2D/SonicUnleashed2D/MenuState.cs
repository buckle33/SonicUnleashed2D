using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class MenuState : State
    {
        private List<Component> _components;

        public bool changedState = false;

        public MenuState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            ReadyTimer = 45;
            GoTimer = 45;
            Globals.SuperSonic = false;
            Globals.RingCount = 0;
            Globals.score = 0;
            Globals.FinalState = false;
            Results = false;
            Bossstate = false;

            MainThemeBadLoop.Stop();

            #region Buttons

            var newGameButton = new Button(GreenbuttonTexture, buttonFont)
            {
                Position = new Vector2(785, 600),
                rectangle = new Rectangle(785, 600, 350, 50),
                Text = "Play Game",
            };

            var controlsButton = new Button(GreenbuttonTexture, buttonFont)
            {
                Position = new Vector2(785, 660),
                rectangle = new Rectangle(785, 660, 350, 50),
                Text = "Controls",
            };

            var creditButton = new Button(GreenbuttonTexture, buttonFont)
            {
                Position = new Vector2(785, 780),
                rectangle = new Rectangle(785, 780, 350, 50),
                Text = "View Credits"
            };

            var howtoplay = new Button(GreenbuttonTexture, buttonFont)
            {
                Position = new Vector2(785, 720),
                rectangle = new Rectangle(785, 720, 350, 50),
                Text = "How to Play"
            };


            var quitGameButton = new Button(RedbuttonTexture, buttonFont)
            {
                Position = new Vector2(785, 1000),
                rectangle = new Rectangle(785, 1000, 350, 50),
                Text = "Exit Game",

            };

            newGameButton.Click += newGameButton_Click;
            controlsButton.Click += ControlsButton_Click;
            quitGameButton.Click += quitGameButton_Click;
            creditButton.Click += CreditButton_Click;
            howtoplay.Click += HowToPlay_Click;

            _components = new List<Component>()
            {
                newGameButton,
                controlsButton,
                quitGameButton,
                creditButton,
                howtoplay,
            };

            #endregion
        }

        #region ButtonFunctions

        private void newGameButton_Click(object sender, EventArgs e)
        {
            _game.changeState(new LevelSelectState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();

        }
        private void ControlsButton_Click(object sender, EventArgs e)
        {
            _game.changeState(new ControlState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }
        private void HowToPlay_Click(object sender, EventArgs e)
        {
            _game.changeState(new HowToPlayScreen(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();

        }
        private void CreditButton_Click(object sender, EventArgs e)
        {
            _game.changeState(new Credits(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();

        }
        private void quitGameButton_Click(object sender, EventArgs e)
        {
            _game.Exit();
            buttonPressed.Play();
        }

        #endregion

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(MainMenuBackground, new Rectangle(0, 0, 1920, 1080), Color.White);

            spriteBatch.Draw(Logo, new Rectangle(480, 150, 992, 372), Color.White);

            if (Globals.Controller == true)
            {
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
                    if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y < 0f)
                    {
                        InputOK = false;
                        if (whichButton < 5)
                        {
                            whichButton++;
                        }
                    }
                    if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y > 0f)
                    {
                        InputOK = false;
                        if (whichButton > 1)
                        {
                            whichButton--;
                        }
                    }

                    if (whichButton == 1)
                    {
                        buttonSelection.Y = 600;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed)
                        {
                            _game.changeState(new LevelSelectState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 2)
                    {
                        buttonSelection.Y = 660;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed)
                        {
                            _game.changeState(new ControlState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 3)
                    {
                        buttonSelection.Y = 720;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed)
                        {
                            _game.changeState(new HowToPlayScreen(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 4)
                    {
                        buttonSelection.Y = 780;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed)
                        {
                            _game.changeState(new Credits(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 5)
                    {
                        buttonSelection.Y = 1000;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            _game.Exit();
                            buttonPressed.Play();
                        }
                    }
                }

                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y == 0f)
                {
                    InputOK = true;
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
