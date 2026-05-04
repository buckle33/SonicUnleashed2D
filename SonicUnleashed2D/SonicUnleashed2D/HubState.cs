using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonicUnleashed2D
{
    public class HubState : State
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        private List<Component> _gameComponents;

        public bool changedState = false;

        public HubState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            spriteBatch = new SpriteBatch(graphicsDevice);

            Globals.BoostAvailable = true;

            buttonSelection = new Vector2(1550, 30);

            Globals._sprites = new List<Player>()
            {
                new Player(new Dictionary<string, Animation>()
                {
                {"SprintCycleRight", new Animation(content.Load<Texture2D>("SprintCycle01"), 8) },
                {"SprintCycleLeft", new Animation(content.Load<Texture2D>("SprintCycle02"), 8) },
                {"BoostCycleLeft", new Animation(content.Load<Texture2D>("BoostCycle02"), 9) },
                {"BoostCycleRight", new Animation(content.Load<Texture2D>("BoostCycle01"), 9) },
                {"SonicJumpRight", new Animation(content.Load<Texture2D>("JumpCycle01"), 16) },
                {"SonicJumpLeft", new Animation(content.Load<Texture2D>("JumpCycle02"), 16) },
                {"SonicRollRight", new Animation(content.Load<Texture2D>("JumpCycle01"), 16) },
                {"SonicRollLeft", new Animation(content.Load<Texture2D>("JumpCycle02"), 16) },
                {"SonicIdleLeft", new Animation(content.Load<Texture2D>("SonicIdle02"), 1) },
                {"SonicIdleRight", new Animation(content.Load<Texture2D>("SonicIdle01"), 1) },
                {"SonicDamagedRight", new Animation(content.Load<Texture2D>("SonicDamaged02"), 1) },
                {"SonicDamagedLeft", new Animation(content.Load<Texture2D>("SonicDamaged01"), 1) },
                {"SonicDead", new Animation(content.Load<Texture2D>("SonicDead"), 5) },
                {"SonicGrindRight", new Animation(content.Load<Texture2D>("Grind01"), 2) },
                {"SonicGrindLeft", new Animation(content.Load<Texture2D>("Grind02"), 2) },
                {"SuperSprintCycleRight", new Animation(content.Load<Texture2D>("SuperFly01"), 6) },
                {"SuperSprintCycleLeft", new Animation(content.Load<Texture2D>("SuperFly02"), 6) },
                {"SuperBoostCycleLeft", new Animation(content.Load<Texture2D>("SuperBoostCycle02"), 6) },
                {"SuperBoostCycleRight", new Animation(content.Load<Texture2D>("SuperBoostCycle01"), 6) },
                {"SuperSonicJumpRight", new Animation(content.Load<Texture2D>("SuperJumpCycle01"), 16) },
                {"SuperSonicJumpLeft", new Animation(content.Load<Texture2D>("SuperJumpCycle02"), 16) },
                {"SuperSonicIdleLeft", new Animation(content.Load<Texture2D>("SuperIdle02"), 5) },
                {"SuperSonicIdleRight", new Animation(content.Load<Texture2D>("SuperIdle01"), 5) }
                })
                {
                   PlayerPosition =  new Vector2 (200,900),
                }
            };

            if (Globals.WhichState == 1)
            {
                background = content.Load<Texture2D>("WindmillIsleBG");
                Globals.Local = "WI";
                songloop = WIHUBL;
            }
            if (Globals.WhichState == 2)
            {
                background = content.Load<Texture2D>("SavannahCitadelBG");
                Globals.Local = "SS";
                songloop = SSHUBL;
            }
            if (Globals.WhichState == 3)
            {
                background = content.Load<Texture2D>("DragonRoadBG");
                Globals.Local = "DR";
                songloop = DRHUBL;
            }
            if (Globals.WhichState == 4)
            {
                background = content.Load<Texture2D>("CoolEdgeBG");
                Globals.Local = "CE";
                songloop = CEHUBL;
            }
            if (Globals.WhichState == 5)
            {
                background = content.Load<Texture2D>("RooftopRunBG");
                Globals.Local = "RR";
                songloop = RRHUBL;
            }
            if (Globals.WhichState == 6)
            {
                background = content.Load<Texture2D>("AridSandsBG");
                Globals.Local = "AS";
                songloop = ASHUBL;
            }
            if (Globals.WhichState == 7)
            {
                background = content.Load<Texture2D>("JungleJoyrideBG");
                Globals.Local = "JJ";
                songloop = JJHUBL;
            }
            if (Globals.WhichState == 8)
            {
                background = content.Load<Texture2D>("SkyscraperScamperBG");
                Globals.Local = "SKS";
                songloop = SKSHUBL;
            }


            #region Buttons

            var backGameButton = new Button(RedbuttonTexture, buttonFont)
            {
                Position = new Vector2(1550, 30),
                rectangle = new Rectangle(1550, 30, 350, 50),
                Text = "Go Back",
            };

            backGameButton.Click += backGameButton_Click;

            _gameComponents = new List<Component>()
            {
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

        #endregion

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(background, new Rectangle(0, -950, 7680, 2160), Color.White);

            spriteBatch.Draw(LevelSelectTXTR, LevelSelectRTGL, Color.White);

            foreach (var sonic in Globals._sprites)
            {
                if (sonic.Iframes < 180 && sonic.Iframes > 120 || sonic.Iframes < 90 && sonic.Iframes > 60 || sonic.Iframes < 30 && sonic.Iframes > 0 || sonic.Invincible == false)
                {
                    if (Globals.Boosting == true || sonic.Grinding == true)
                    {
                        if (Globals.SuperSonic == false)
                        {
                            if (sonic.PlayerDirecton == "Right")
                            {
                                spriteBatch.Draw(BoostParticle, new Rectangle((int)sonic.PlayerPSTN.X - 200, (int)sonic.PlayerPSTN.Y + 50, 250, 70), Color.White);
                            }
                            if (sonic.PlayerDirecton == "Left")
                            {
                                spriteBatch.Draw(BoostParticle2, new Rectangle((int)sonic.PlayerPSTN.X + 70, (int)sonic.PlayerPSTN.Y + 50, 250, 70), Color.White);
                            }
                        }
                        if (Globals.SuperSonic == true)
                        {
                            if (sonic.PlayerDirecton == "Right")
                            {
                                spriteBatch.Draw(BoostParticle, new Rectangle((int)sonic.PlayerPSTN.X - 200, (int)sonic.PlayerPSTN.Y + 30, 250, 70), Color.White);
                            }
                            if (sonic.PlayerDirecton == "Left")
                            {
                                spriteBatch.Draw(BoostParticle2, new Rectangle((int)sonic.PlayerPSTN.X + 50, (int)sonic.PlayerPSTN.Y + 30, 250, 70), Color.White);
                            }
                        }

                    }

                    sonic.Draw(spriteBatch);
                }
            }

            foreach (var component in _gameComponents)
                component.Draw(gameTime, spriteBatch);

            if (Globals.Controller == true)
            {
                spriteBatch.Draw(buttonSelectionTXTR, new Rectangle((int)buttonSelection.X, (int)buttonSelection.Y, 350, 50), Color.White);
            }

            spriteBatch.End();

            #region PauseMenu

            if (Globals.Paused == true)
            {
                spriteBatch.Begin();

                spriteBatch.Draw(Paused, new Rectangle(0, 0, 1920, 1080), Color.White);

                spriteBatch.End();
            }

            #endregion
        }

        public override void PostUpdate(GameTime gameTime)
        {
            if (changedState == true)
            {
                spriteBatch.Dispose();
                superSonicAuraLoop.Stop();
                songloop.Stop();
            }
        }

        public override void Update(GameTime gameTime, SpriteBatch spritebatch)
        {
            #region Pause

            if (Globals.Dead == false)
            {
                if (Globals.Controller == true)
                {
                    if (GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed && Globals.Paused == false)
                    {
                        Globals.Paused = true;
                        songloop.Pause();
                        SuperSonicThemeLoop.Pause();
                        superSonicAuraLoop.Pause();
                    }
                    if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed && Globals.Paused == true)
                    {
                        Globals.Paused = false;
                        songloop.Play();
                        SuperSonicThemeLoop.Resume();
                        superSonicAuraLoop.Resume();
                    }
                }
                if (Globals.Controller == false)
                {
                    if (Keyboard.GetState().IsKeyDown(Keys.P) && Globals.Paused == false)
                    {
                        Globals.Paused = true;
                        songloop.Pause();
                        SuperSonicThemeLoop.Pause();
                        superSonicAuraLoop.Pause();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.O) && Globals.Paused == true)
                    {
                        Globals.Paused = false;
                        songloop.Play();
                        SuperSonicThemeLoop.Resume();
                        superSonicAuraLoop.Resume();
                    }
                }
            }

            #endregion

            foreach (var component in _gameComponents)
                component.Update(gameTime);

            if (Globals.Paused == false)
            {
                foreach (var sonic in Globals._sprites)
                {
                    sonic.PlayerRectangle = new Rectangle((int)sonic.PlayerPosition.X + 14, (int)sonic.PlayerPosition.Y + 20, 82, 110);

                    if (sonic.Damaged == true)
                    {
                        if (Globals.RingCount > 0)
                        {
                            damage.Play();
                            Globals.RingCount = Globals.RingCount - 20;
                        }
                    }
                }

                if (Globals.Controller == true)
                {
                    if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
                    {
                        _game.changeState(new LevelSelectState(_game, _graphicsDevice, _content));
                        changedState = true;
                        buttonPressed.Play();
                    }
                }

                if (Globals.SuperSonic == true)
                {
                    songloop.Stop();

                    if (SuperSonicThemeLoop.State != SoundState.Playing)
                    {
                        SuperSonicThemeLoop.Play();
                    }
                }

                if (Globals.SuperSonic == false)
                {
                    SuperSonicThemeLoop.Stop();
                    if (songloop.State != SoundState.Playing)
                    {
                        songloop.Play();
                    }
                }

                foreach (var sprite in Globals._sprites)
                {
                    sprite.Update(gameTime, spriteBatch, Globals._sprites, jumpsfx1, jumpsfx2, boostsfxloop, herewegoloop, spindashloop,
                    boostattackloop, homingdash, death, deathloop, homingdashloop, feelinggood,
                    feelinggoodloop, damagedloop, supersonicAura, superSonicAuraLoop, spinfx, spinchargeloop);

                    if (sprite.PlayerPosition.X < 0)
                    {
                        sprite.PlayerPSTN.X = 0;
                    }
                    if (sprite.PlayerPosition.X > 1800)
                    {
                        sprite.PlayerPSTN.X = 1800;
                    }

                    if (sprite.PlayerRectangle.Intersects(LevelSelectRTGL))
                    {
                        if (Globals.Controller == false)
                        {
                            if (Keyboard.GetState().IsKeyDown(Keys.W))
                            {
                                _game.changeState(new GameState(_game, _graphicsDevice, _content));
                                changedState = true;
                                buttonPressed.Play();
                            }
                        }

                        if (Globals.Controller == true)
                        {
                            if (GamePad.GetState(PlayerIndex.One).Buttons.Y == ButtonState.Pressed)
                            {
                                _game.changeState(new GameState(_game, _graphicsDevice, _content));
                                changedState = true;
                                buttonPressed.Play();
                            }
                        }
                    }

                    if (sprite.PlayerRTGL.Y + sprite.PlayerPosition.Y >= 900)
                    {
                        sprite.HomingAttack = false;
                        sprite.HasJumped = false;
                        sprite.DoubleJump = false;
                        sprite.Damaged = false;
                        sprite.Up = false;
                        sprite.AirTime = 50;
                        sprite.PlayerVelocity.Y = 0f;
                        sprite.PlayerPSTN.Y = 900;
                        if (Globals.SuperSonic == false)
                        {
                            sprite.JumpForce = 25;
                        }
                        if (Globals.SuperSonic == true)
                        {
                            sprite.JumpForce = 30;
                        }
                    }
                }
            }
        }
    }
}
