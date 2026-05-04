using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class BossState : State
    {
        #region Variables

        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        Camera camera;

        private List<Component> _gameComponents;

        public bool changedState = false, phase1 = true, phase2 = false;

        public Boulder GaiaBoulder;
        public Boulder GaiaBoulder2;
        public Boulder GaiaBoulder3;

        public GaiaSpear GaiaSpear1;
        public GaiaSpear GaiaSpear2;
        public GaiaSpear GaiaSpear3;

        #endregion

        #region Methods

        public BossState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            #region GameAssets

            ReadyTimer = 45;
            GoTimer = 45;

            camera = new Camera(graphicsDevice.Viewport);
            spriteBatch = new SpriteBatch(graphicsDevice);

            #endregion

            #region SetValues

            Globals.FinalState = true;
            Globals.SuperSonic = true;
            Globals.RingCount = 50;
            Bossstate = true;

            BoostMeterRect.Width = 0;
            BossRect.Width = 582;

            GaiaBoulder = new Boulder(content, content.Load<Texture2D>("Boulder01"), new Rectangle());
            GaiaBoulder2 = new Boulder(content, content.Load<Texture2D>("Boulder02"), new Rectangle());
            GaiaBoulder3 = new Boulder(content, content.Load<Texture2D>("Boulder03"), new Rectangle());

            GaiaSpear1 = new GaiaSpear(content, content.Load<Texture2D>("GaiaSpear"), new Rectangle());
            GaiaSpear2 = new GaiaSpear(content, content.Load<Texture2D>("GaiaSpear"), new Rectangle());
            GaiaSpear3 = new GaiaSpear(content, content.Load<Texture2D>("GaiaSpear"), new Rectangle());

            background = content.Load<Texture2D>("DGBackground");

            #endregion

            #region AnimatedObjects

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
                {"SuperSprintCycleRight", new Animation(content.Load<Texture2D>("SuperFly01"), 6) },
                {"SuperSprintCycleLeft", new Animation(content.Load<Texture2D>("SuperFly02"), 6) },
                {"SuperBoostCycleLeft", new Animation(content.Load<Texture2D>("SuperBoostCycle02"), 6) },
                {"SuperBoostCycleRight", new Animation(content.Load<Texture2D>("SuperBoostCycle01"), 6) },
                {"SuperSonicJumpRight", new Animation(content.Load<Texture2D>("SuperJumpCycle01"), 16) },
                {"SuperSonicJumpLeft", new Animation(content.Load<Texture2D>("SuperJumpCycle02"), 16) },
                {"SuperSonicIdleLeft", new Animation(content.Load<Texture2D>("SuperIdle02"), 5) },
                {"SuperSonicIdleRight", new Animation(content.Load<Texture2D>("SuperIdle01"), 5) },
                {"SonicDead", new Animation(content.Load<Texture2D>("SonicDead"), 5) }
                })
                {
                   PlayerPosition =  new Vector2 (-1000, 500),
                }
            };

            Globals._collsprites = new List<Collectable>()
                {
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (250, -1200),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (750, -1200),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (1250, -1200),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (1500, -1200),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (2000, -1200),
                },
            };

            #endregion

            DarkGaiaRoar2.Play();
            bigfinish.Play();
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(MainMenuBackground, new Rectangle(0, 0, 1920, 1080), Color.White);

            spriteBatch.End();

            #region MainGame

            spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                null, null, null, null, camera.transform);

            int xcord = 0;
            int minusxcord = 0;

            for (int i = 0; i < 3; i++)
            {
                spriteBatch.Draw(background, new Rectangle(xcord + 7680, -750, 7680, 2160), Color.White);
                xcord = xcord + 7680;
                spriteBatch.Draw(background, new Rectangle(minusxcord - 7680, -750, 7680, 2160), Color.White);
                minusxcord = minusxcord - 7680;
            }

            spriteBatch.Draw(reticleTXTR, recticleRTGL, Color.White);

            spriteBatch.Draw(background, new Rectangle(0, -750, 7680, 2160), Color.White);

            if (phase1 == true)
            {
                spriteBatch.Draw(DarkGaia, new Rectangle(480, -1000, 3300, 2640), Color.White);
            }

            if (phase2 == true)
            {
                spriteBatch.Draw(PerfectDarkGaia, new Rectangle(480, -800, 3300, 2640), Color.White);
            }

            GaiaBoulder.Draw(spriteBatch);
            GaiaBoulder2.Draw(spriteBatch);
            GaiaBoulder3.Draw(spriteBatch);

            if (phase2 == true)
            {
                GaiaSpear1.Draw(spriteBatch);
                GaiaSpear2.Draw(spriteBatch);
                GaiaSpear3.Draw(spriteBatch);
            }

            foreach (var sonic in Globals._sprites)
            {
                if (sonic.Iframes < 180 && sonic.Iframes > 120 || sonic.Iframes < 90 && sonic.Iframes > 60 || sonic.Iframes < 30 && sonic.Iframes > 0 || sonic.Invincible == false)
                {
                    if (Globals.Boosting == true)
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

                    sonic.Draw(spriteBatch);
                }
            }

            foreach (var sprite in Globals._collsprites)
            {
                sprite.Draw(spriteBatch);
            }

            spriteBatch.End();

            #endregion

            #region HUD

            spriteBatch.Begin();

            if (Globals.Dead == false)
            {
                spriteBatch.Draw(Time, new Rectangle(-10, 200, 428, 107), Color.White);
                spriteBatch.Draw(ScoreHUD, new Rectangle(-10, 50, 428, 107), Color.White);
                spriteBatch.Draw(BoostGague, new Rectangle(10, 960, 728, 104), Color.White);
                spriteBatch.Draw(BoostMeter, BoostMeterPosition, BoostMeterRect, Color.White);

                spriteBatch.Draw(BossMeter, BossPos, BossRect, Color.White);
                spriteBatch.Draw(BossHealth, new Rectangle(1300, 50, BossHealth.Width, BossHealth.Height), Color.White);

                spriteBatch.DrawString(buttonFont, RingText, new Vector2(115, 1010),
                Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(buttonFont, TimerText, new Vector2(60, 247),
                Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(buttonFont, ScoreText, new Vector2(60, 100),
                Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
            }

            if (Globals.Dead == true)
            {
                spriteBatch.Draw(gameOver, new Rectangle(740, 499, 440, 82), Color.White);
            }

            spriteBatch.End();

            if (ReadyTimer > 0)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(Ready, new Rectangle(740, 499, 440, 82), Color.White);
                spriteBatch.End();
                if (Globals.Paused == false)
                {
                    ReadyTimer--;
                }
            }
            if (ReadyTimer == 0)
            {
                ReadyTimer = 0;
                if (Globals.Paused == false)
                {
                    GoTimer--;
                }
            }
            if (GoTimer > 0 && ReadyTimer == 0)
            {
                spriteBatch.Begin();
                spriteBatch.Draw(Go, new Rectangle(852, 499, 216, 82), Color.White);
                spriteBatch.End();
            }
            if (GoTimer == 0)
            {
                GoTimer = 0;
            }

            #endregion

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

        }

        public override void Update(GameTime gameTime, SpriteBatch spriteBatch)
        {
            #region Pause

            if (Globals.Dead == false)
            {
                if (Globals.Controller == true)
                {
                    if (GamePad.GetState(PlayerIndex.One).Buttons.Start == ButtonState.Pressed && Globals.Paused == false)
                    {
                        Globals.Paused = true;
                        superSonicAuraLoop.Pause();
                        if (phase1 == true)
                            bossthemeloop.Pause();
                        if (phase2 == true)
                            bossthemeloop2.Pause();
                    }
                    if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed && Globals.Paused == true)
                    {
                        Globals.Paused = false;
                        superSonicAuraLoop.Play();
                        if (phase1 == true)
                            bossthemeloop.Resume();
                        if (phase2 == true)
                            bossthemeloop2.Resume();
                    }
                }
                if (Globals.Controller == false)
                {
                    if (Keyboard.GetState().IsKeyDown(Keys.P) && Globals.Paused == false)
                    {
                        Globals.Paused = true;
                        superSonicAuraLoop.Pause();
                        if (phase1 == true)
                            bossthemeloop.Pause();
                        if (phase2 == true)
                            bossthemeloop2.Pause();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.O) && Globals.Paused == true)
                    {
                        Globals.Paused = false;
                        superSonicAuraLoop.Play();
                        if (phase1 == true)
                            bossthemeloop.Resume();
                        if (phase2 == true)
                            bossthemeloop2.Resume();
                    }
                }
            }

            #endregion

            if (Globals.Paused == false)
            {
                camera.Update(gameTime, _game);

                #region PhaseHandling

                if (BossRect.Width <= 0 && phase1 == true)
                {
                    phase1 = false;
                    phase2 = true;
                    BossRect.Width = 582;
                }
                if (BossRect.Width <= 0 && phase2 == true)
                {
                    Globals.RingCount = totalRings;
                    Globals.Time = elapsedSeconds;
                    _game.changeState(new ResultState(_game, _graphicsDevice, _content));
                    changedState = true;
                    superSonicAuraLoop.Stop();
                    bossthemeloop.Stop();
                    bossthemeloop2.Stop();
                    boostsfxloop.Stop();
                }

                if (Globals.RingCount <= 0)
                {
                    Globals.Dead = true;
                }

                #endregion

                #region UpdateRect

                foreach (var sonic in Globals._sprites)
                {
                    sonic.PlayerRectangle = new Rectangle((int)sonic.PlayerPosition.X + 14, (int)sonic.PlayerPosition.Y + 20, 82, 110);
                }
                foreach (var ring in Globals._collsprites)
                {
                    ring.CollectRTGL = new Rectangle((int)ring.CollectPosition.X + 22, (int)ring.CollectPosition.Y + 51, 50, 50);
                }

                GaiaBoulder.BoulderRect = new Rectangle((int)GaiaBoulder.BoulderPos.X + 50, (int)GaiaBoulder.BoulderPos.Y + 50, 250, 250);
                GaiaBoulder2.BoulderRect = new Rectangle((int)GaiaBoulder2.BoulderPos.X + 50, (int)GaiaBoulder2.BoulderPos.Y + 50, 250, 250);
                GaiaBoulder3.BoulderRect = new Rectangle((int)GaiaBoulder3.BoulderPos.X + 50, (int)GaiaBoulder3.BoulderPos.Y + 50, 250, 250);

                if (phase2 == true)
                {
                    GaiaSpear1.SpearRTGL = new Rectangle((int)GaiaSpear1.SpearPSTN.X + 85, (int)GaiaSpear1.SpearPSTN.Y + 8, 59, 113);
                    GaiaSpear2.SpearRTGL = new Rectangle((int)GaiaSpear2.SpearPSTN.X + 85, (int)GaiaSpear2.SpearPSTN.Y + 8, 59, 113);
                    GaiaSpear3.SpearRTGL = new Rectangle((int)GaiaSpear3.SpearPSTN.X + 85, (int)GaiaSpear3.SpearPSTN.Y + 8, 59, 113);
                }

                #endregion

                #region BoostAndRings

                if (Globals.Boosting == true)
                {
                    BoostMeterRect.Width -= 1;
                }
                if (BoostMeterRect.Width <= 0)
                {
                    Globals.BoostAvailable = false;
                    BoostMeterRect.Width = 0;
                }
                if (BoostMeterRect.Width > BoostMeter.Width)
                {
                    BoostMeterRect.Width = BoostMeter.Width;
                }

                #endregion

                #region HUD

                if (Globals.Dead == false)
                {
                    elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

                    TimerText = TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss\.ff");
                    Globals.TimeScore = elapsedSeconds * 100f;
                    ScoreText = Globals.score.ToString();
                    RingText = Globals.RingCount.ToString();
                }

                #endregion

                #region ObjectUpdates

                foreach (var sprite in Globals._sprites)
                {
                    sprite.Update(gameTime, spriteBatch, Globals._sprites, jumpsfx1, jumpsfx2, boostsfxloop, herewegoloop, spindashloop,
                    boostattackloop, homingdash, death, deathloop, homingdashloop, feelinggood,
                    feelinggoodloop, damagedloop, supersonicAura, superSonicAuraLoop, spinfx, spinchargeloop);
                }

                foreach (var sprite in Globals._collsprites)
                    sprite.Update(gameTime, Globals._collsprites);

                GaiaBoulder.Update(gameTime);
                GaiaBoulder2.Update(gameTime);
                GaiaBoulder3.Update(gameTime);

                if (phase2 == true)
                {
                    GaiaSpear1.Update(gameTime);
                    GaiaSpear2.Update(gameTime);
                    GaiaSpear3.Update(gameTime);
                }

                #endregion

                #region SoundHandling

                CountDownSoundEffect--;

                if ((CountDownSoundEffect == 0) && (WhichRoar == true))
                {
                    DarkGaiaRoar1.Play();
                    CountDownSoundEffect = 1000;
                    WhichRoar = false;
                }

                if ((CountDownSoundEffect == 0) && (WhichRoar == false))
                {
                    DarkGaiaRoar1.Play();
                    CountDownSoundEffect = 1000;
                    WhichRoar = true;
                }

                if (phase1 == true && bossthemeloop.State != SoundState.Playing)
                {
                    bossthemeloop.Play();
                    bossthemeloop2.Stop();
                }
                if (phase2 == true && bossthemeloop2.State != SoundState.Playing)
                {
                    bossthemeloop2.Play();
                    bossthemeloop.Stop();
                }

                if (superSonicAuraLoop.State != SoundState.Playing)
                {
                    superSonicAuraLoop.Play();
                }

                #endregion

                #region Collisions

                foreach (var sonic in Globals._sprites)
                {
                    if (Globals.Dead == false)
                    {
                        camera.Update(gameTime, _game);

                        #region Boundaries

                        if (Globals.Dead == false)
                        {
                            if (sonic.PlayerPosition.X < -1000)
                            {
                                sonic.PlayerPSTN.X = -1000;
                            }
                            if (sonic.PlayerPosition.X > 6000)
                            {
                                sonic.PlayerPSTN.X = 6000;
                            }
                            if (sonic.PlayerPosition.Y > 1100)
                            {
                                sonic.PlayerPSTN.Y = 1100;

                            }
                            if (sonic.PlayerPosition.Y < 20)
                            {
                                sonic.PlayerPSTN.Y = 20;
                            }
                        }

                        #endregion

                        #region BoulderCollisions
                        if (sonic.PlayerRectangle.Intersects(GaiaBoulder.BoulderRect))
                        {
                            if (Globals.Boosting == true)
                            {
                                Globals.score += 500;
                                BoostMeterRect.Width += 15;
                                Globals.RingCount += 5;
                                RingSFX.Play();
                                boulderexplosionloop.Play();
                                GaiaBoulder.BoulderPos.X = Random.Shared.Next(-1500, 6000);
                                GaiaBoulder.BoulderPos.Y = Random.Shared.Next(-500, 2000);
                            }
                            else
                            {
                                Globals.RingCount -= 5;
                                GaiaBoulder.BoulderPos.X = Random.Shared.Next(-1500, 6000);
                                GaiaBoulder.BoulderPos.Y = Random.Shared.Next(-500, 2000);
                                ringdroploop.Play();
                                boulderexplosionloop.Play();
                                finalbossdamageloop.Play();
                            }
                        }
                        if (sonic.PlayerRectangle.Intersects(GaiaBoulder2.BoulderRect))
                        {
                            if (Globals.Boosting == true)
                            {
                                Globals.score += 500;
                                BoostMeterRect.Width += 15;
                                Globals.RingCount += 5;
                                RingSFX.Play();
                                boulderexplosionloop.Play();
                                GaiaBoulder2.BoulderPos.X = Random.Shared.Next(-1500, 6000);
                                GaiaBoulder2.BoulderPos.Y = Random.Shared.Next(-500, 2000);
                            }
                            else
                            {
                                Globals.RingCount -= 5;
                                GaiaBoulder2.BoulderPos.X = Random.Shared.Next(-1500, 6000);
                                GaiaBoulder2.BoulderPos.Y = Random.Shared.Next(-500, 2000);
                                ringdroploop.Play();
                                boulderexplosionloop.Play();
                                finalbossdamageloop.Play();
                            }
                        }
                        if (sonic.PlayerRectangle.Intersects(GaiaBoulder3.BoulderRect))
                        {
                            if (Globals.Boosting == true)
                            {
                                Globals.score += 500;
                                BoostMeterRect.Width += 15;
                                Globals.RingCount += 5;
                                RingSFX.Play();
                                boulderexplosionloop.Play();
                                GaiaBoulder3.BoulderPos.X = Random.Shared.Next(-1500, 6000);
                                GaiaBoulder3.BoulderPos.Y = Random.Shared.Next(-500, 2000);
                            }
                            else
                            {
                                Globals.RingCount -= 5;
                                GaiaBoulder3.BoulderPos.X = Random.Shared.Next(-1500, 6000);
                                GaiaBoulder3.BoulderPos.Y = Random.Shared.Next(-500, 2000);
                                ringdroploop.Play();
                                boulderexplosionloop.Play();
                                finalbossdamageloop.Play();
                            }
                        }
                        #endregion

                        #region SpearCollisions
                        if (phase2 == true)
                        {
                            if (sonic.PlayerRectangle.Intersects(GaiaSpear1.SpearRTGL))
                            {
                                Globals.RingCount -= 20;
                                GaiaSpear1.SpearPSTN.X = -3000;
                                GaiaSpear1.SpearPSTN.Y = Random.Shared.Next(-500, 2000);
                                ringdroploop.Play();
                                boulderexplosionloop.Play();
                                finalbossdamageloop.Play();

                            }
                            if (GaiaSpear1.SpearPSTN.X == -1000)
                            {
                                GaiaSpear.Play();
                            }
                            if (sonic.PlayerRectangle.Intersects(GaiaSpear2.SpearRTGL))
                            {
                                Globals.RingCount -= 20;
                                GaiaSpear2.SpearPSTN.X = -3000;
                                GaiaSpear2.SpearPSTN.Y = Random.Shared.Next(-500, 2000);
                                ringdroploop.Play();
                                boulderexplosionloop.Play();
                                finalbossdamageloop.Play();

                            }
                            if (GaiaSpear2.SpearPSTN.X == -1000)
                            {
                                GaiaSpear.Play();
                            }
                            if (sonic.PlayerRectangle.Intersects(GaiaSpear3.SpearRTGL))
                            {
                                Globals.RingCount -= 20;
                                GaiaSpear3.SpearPSTN.X = -3000;
                                GaiaSpear3.SpearPSTN.Y = Random.Shared.Next(-500, 2000);
                                ringdroploop.Play();
                                boulderexplosionloop.Play();
                                finalbossdamageloop.Play();

                            }
                            if (GaiaSpear3.SpearPSTN.X == -1000)
                            {
                                GaiaSpear.Play();
                            }
                        }
                        #endregion

                        #region ObjectCollisions

                        if (sonic.PlayerRectangle.Intersects(recticleRTGL))
                        {
                            if (Globals.Boosting == true)
                            {
                                Globals.score += 1000;
                                BossRect.Width--;
                                darkgaiaroar3loop.Play();
                                superSonicTauntLoop.Play();

                                if (sonic.PlayerDirecton == "Right")
                                {
                                    sonic.PlayerVelocity.X -= (sonic.Momentum * 2);
                                }
                                if (sonic.PlayerDirecton == "Left")
                                {
                                    sonic.PlayerVelocity.X += (sonic.Momentum * 2);
                                }
                            }
                        }
                        foreach (var ring in Globals._collsprites)
                        {
                            if (sonic.PlayerRectangle.Intersects(ring.CollRect))
                            {
                                if (BoostMeterRect.Width <= BoostMeter.Width)
                                    BoostMeterRect.Width += 5;
                                else
                                    BoostMeterRect.Width = BoostMeter.Width;

                                if (Globals.RingCount < 1000)
                                    Globals.RingCount = Globals.RingCount + 1;
                                else
                                    Globals.RingCount = 999;

                                if (Globals.RingCount == 1000)
                                    Globals.RingCount = 999;

                                Globals.BoostAvailable = true;
                                Globals.score = Globals.score + 10;

                                ring.CollectPosition = new Vector2(Random.Shared.Next(-1000, 6000), Random.Shared.Next(-1000, 2000));
                                totalRings += 1;

                                RingSFX.Play();
                            }
                        }

                        #endregion
                    }

                }

                #endregion

                #region DeathHandling

                if (Globals.Dead == true)
                {
                    foreach (var sonic in Globals._sprites)
                    {
                        GameOverLoop.Play();
                        superSonicAuraLoop.Stop();
                        bossthemeloop.Stop();
                        bossthemeloop2.Stop();
                        boostsfxloop.Stop();

                        if (sonic.PlayerPSTN.Y < 10000)
                        {
                            deathloop.Play();
                            sonic.HasJumped = false;
                            sonic.PlayerPSTN.Y -= sonic.JumpForce;
                            sonic.JumpForce--;
                        }

                        if (sonic.PlayerPSTN.Y > 150000)
                        {
                            GameOverLoop.Stop();
                            Globals.RingCount = totalRings;
                            ResultTimeText = TimeScore.ToString();
                            _game.changeState(new ResultState(_game, _graphicsDevice, _content));
                            changedState = true;
                        }
                    }
                }

                #endregion
            }
        }

        #endregion
    }
}
