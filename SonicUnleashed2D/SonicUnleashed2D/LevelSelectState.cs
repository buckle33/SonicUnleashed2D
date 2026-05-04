using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class LevelSelectState : State
    {
        #region Variables
        private List<Component> _components;

        public bool changedState = false;

        #endregion

        #region Methods

        public LevelSelectState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            _game.IsMouseVisible = true;
            buttonSelection = new Vector2(450, 500);

            if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
            {
                InputOK = false;
            }
            if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed)
            {
                InputOK = false;
            }

            #region Buttons

            var windmillIsleGameButton = new Button(ApotosFlag, buttonFont)
            {
                Position = new Vector2(450, 500),
                rectangle = new Rectangle(450, 500, 120, 90)
            };

            windmillIsleGameButton.Click += WindmillIsleGameButton_Click;

            var savannahCitadelGameButton = new Button(Mazuriflag, buttonFont)
            {
                Position = new Vector2(1200, 450),
                rectangle = new Rectangle(1200, 450, 120, 90)
            };

            savannahCitadelGameButton.Click += SavannahCitadelGameButton_Click;

            var dragonRoadGameButton = new Button(ChunNanFlag, buttonFont)
            {
                Position = new Vector2(1100, 640),
                rectangle = new Rectangle(1100, 640, 120, 90)
            };

            dragonRoadGameButton.Click += DragonRoadGameButton_Click;

            var coolEdgeGameButton = new Button(HolaksaFlag, buttonFont)
            {
                Position = new Vector2(1000, 100),
                rectangle = new Rectangle(1000, 100, 120, 90)
            };

            coolEdgeGameButton.Click += CoolEdgeGameButton_Click;

            var rooftoprunButton = new Button(SpagoniaFlag, buttonFont)
            {
                Position = new Vector2(785, 580),
                rectangle = new Rectangle(785, 580, 120, 90)
            };

            rooftoprunButton.Click += RooftopRunGameButton_Click;

            var aridSandsGameButton = new Button(ShamarFlag, buttonFont)
            {
                Position = new Vector2(1200, 760),
                rectangle = new Rectangle(1200, 760, 120, 90)
            };

            aridSandsGameButton.Click += AridSandsGameButton_Click;

            var jungleJoyrideGameButton = new Button(AdabatFlag, buttonFont)
            {
                Position = new Vector2(700, 880),
                rectangle = new Rectangle(700, 880, 120, 90)
            };

            jungleJoyrideGameButton.Click += JungleJoyrideGameButton_Click;

            var skyscraperScamperGameButton = new Button(EmpireCityFlag, buttonFont)
            {
                Position = new Vector2(550, 220),
                rectangle = new Rectangle(550, 220, 120, 90)
            };

            skyscraperScamperGameButton.Click += SkyscraperScamperGameButton_Click;

            var darkGaiaGameButton = new Button(DarkGaiaFlag, buttonFont)
            {
                Position = new Vector2(800, 400),
                rectangle = new Rectangle(800, 400, 120, 90)
            };

            darkGaiaGameButton.Click += DarkGaiaGameButton_Click;

            var eggdragoondamebutton = new Button(EggmanlandFlag, buttonFont)
            {
                Position = new Vector2(1000, 350),
                rectangle = new Rectangle(1000, 350, 120, 90)
            };

            eggdragoondamebutton.Click += EggDragoonGameButton_Click;

            var backGameButton = new Button(RedbuttonTexture, buttonFont)
            {
                Position = new Vector2(785, 1000),
                rectangle = new Rectangle(785, 1000, 350, 50),
                Text = "Go Back",

            };

            backGameButton.Click += backGameButton_Click;

            _components = new List<Component>()
            {
                windmillIsleGameButton,
                savannahCitadelGameButton,
                dragonRoadGameButton,
                coolEdgeGameButton,
                aridSandsGameButton,
                jungleJoyrideGameButton,
                skyscraperScamperGameButton,
                rooftoprunButton,
                darkGaiaGameButton,
                eggdragoondamebutton,
                backGameButton,
            };

            #endregion
        }

        #region ButtonFunctions

        private void backGameButton_Click(object sender, EventArgs e)
        {
            _game.changeState(new MenuState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void CoolEdgeGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 4;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void AridSandsGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 6;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void JungleJoyrideGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 7;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }
        private void SkyscraperScamperGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 8;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void DragonRoadGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 3;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void RooftopRunGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 5;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void WindmillIsleGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 1;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void SavannahCitadelGameButton_Click(object sender, EventArgs e)
        {
            Globals.WhichState = 2;
            _game.changeState(new HubState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        private void DarkGaiaGameButton_Click(Object sender, EventArgs e)
        {
            _game.changeState(new BossState(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
            Bossstate = true;
        }

        private void EggDragoonGameButton_Click(Object sender, EventArgs e)
        {
            _game.changeState(new BossState2(_game, _graphicsDevice, _content));
            changedState = true;
            buttonPressed.Play();
        }

        #endregion

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            #region MainGame

            spriteBatch.Begin();

            spriteBatch.Draw(WorldMap, new Rectangle(0, 0, 1920, 1080), Color.White);

            foreach (var component in _components)
                component.Draw(gameTime, spriteBatch);

            if (Globals.Controller == true)
            {
                spriteBatch.Draw(buttonSelectionTXTR, new Rectangle((int)buttonSelection.X, (int)buttonSelection.Y, 120, 90), Color.White);
            }

            spriteBatch.End();

            #endregion
        }

        public override void PostUpdate(GameTime gameTime)
        {

        }

        public override void Update(GameTime gameTime, SpriteBatch spriteBatch)
        {
            foreach (var component in _components)
                component.Update(gameTime);

            #region ControllerButtons

            if (Globals.Controller == true)
            {
                if (InputOK)
                {
                    if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X > 0f)
                    {
                        InputOK = false;
                        if (whichButton < 10)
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
                        buttonSelection.X = 450;
                        buttonSelection.Y = 500;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 1;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 2)
                    {
                        buttonSelection.X = 1200;
                        buttonSelection.Y = 450;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 2;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 3)
                    {
                        buttonSelection.X = 1100;
                        buttonSelection.Y = 640;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 3;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 4)
                    {
                        buttonSelection.X = 1000;
                        buttonSelection.Y = 100;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 4;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 5)
                    {
                        buttonSelection.X = 785;
                        buttonSelection.Y = 580;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 5;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 6)
                    {
                        buttonSelection.X = 1200;
                        buttonSelection.Y = 760;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 6;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 7)
                    {
                        buttonSelection.X = 700;
                        buttonSelection.Y = 880;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 7;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 8)
                    {
                        buttonSelection.X = 550;
                        buttonSelection.Y = 220;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            Globals.WhichState = 8;
                            _game.changeState(new HubState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 9)
                    {
                        buttonSelection.X = 1000;
                        buttonSelection.Y = 350;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            _game.changeState(new BossState2(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                        }
                    }
                    if (whichButton == 10)
                    {
                        buttonSelection.X = 800;
                        buttonSelection.Y = 400;

                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed)
                        {
                            _game.changeState(new BossState(_game, _graphicsDevice, _content));
                            changedState = true;
                            buttonPressed.Play();
                            Bossstate = true;
                        }
                    }

                    if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed)
                    {
                        _game.changeState(new MenuState(_game, _graphicsDevice, _content));
                        changedState = true;
                        buttonPressed.Play();
                    }
                }

                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                {
                    InputOK = true;
                }
            }

            #endregion

            #region Music

            if (MainLoop.State != SoundState.Playing)
            {
                MainLoop.Play();
            }

            if (changedState == true)
            {
                MainLoop.Stop();
            }

            #endregion
        }

        #endregion
    }
}
