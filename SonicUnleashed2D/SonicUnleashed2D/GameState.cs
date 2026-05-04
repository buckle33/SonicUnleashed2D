using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class GameState : State
    {
        #region Variables

        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        Camera camera;

        private List<Component> _gameComponents;

        public bool changedState = false;

        #endregion

        #region Methods
        public GameState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            #region GameAssets

            ReadyTimer = 45;
            GoTimer = 45;

            ActiveGame = true;
            BoostMeterRect.Width = 0;

            spriteBatch = new SpriteBatch(graphicsDevice);
            camera = new Camera(graphicsDevice.Viewport);

            Globals._goalringsprites = new List<GoalRing>()
            {
                new GoalRing(new Dictionary<string, Animation>()
                {
                    {"GoalRing", new Animation(content.Load<Texture2D>("GoalRing"), 8) },
                })
                {
                    CollectPosition = new Vector2 (2000000, 900),
                }
            };

            #endregion

            #region Backgrounds

            if (Globals.WhichState == 1)
            {
                background = content.Load<Texture2D>("WindmillIsleBG");
                Globals.Local = "WI";
                songloop = windmillisleloop;
            }
            if (Globals.WhichState == 2)
            {
                background = content.Load<Texture2D>("SavannahCitadelBG");
                Globals.Local = "SS";
                songloop = savannahcitadelloop;
            }
            if (Globals.WhichState == 3)
            {
                background = content.Load<Texture2D>("DragonRoadBG");
                Globals.Local = "DR";
                songloop = dragonroadloop;
            }
            if (Globals.WhichState == 4)
            {
                background = content.Load<Texture2D>("CoolEdgeBG");
                Globals.Local = "CE";
                songloop = cooledgeloop;
            }
            if (Globals.WhichState == 5)
            {
                background = content.Load<Texture2D>("RooftopRunBG");
                Globals.Local = "RR";
                songloop = rooftoprunloop;
            }
            if (Globals.WhichState == 6)
            {
                background = content.Load<Texture2D>("AridSandsBG");
                Globals.Local = "AS";
                songloop = aridsandsloop;
            }
            if (Globals.WhichState == 7)
            {
                background = content.Load<Texture2D>("JungleJoyrideBG");
                Globals.Local = "JJ";
                songloop = junglejoyrideloop;
            }
            if (Globals.WhichState == 8)
            {
                background = content.Load<Texture2D>("SkyscraperScamperBG");
                Globals.Local = "SKS";
                songloop = skyscraperscamperloop;
            }

            #endregion

            gosfx.Play();
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(MainMenuBackground, new Rectangle(0, 0, 1920, 1080), Color.White);

            spriteBatch.End();

            #region MainGame

            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, null, null, null, null, camera.transform);

            int xcord = 0;

            for (int i = 0; i < 1000; i++)
            {
                spriteBatch.Draw(background, new Rectangle(xcord + 7680, -750, 7680, 2160), Color.White);
                xcord = xcord + 7680;
            }

            spriteBatch.Draw(background, new Rectangle(-7680, -750, 7680, 2160), Color.White);
            spriteBatch.Draw(background, new Rectangle(0, -750, 7680, 2160), Color.White);

            foreach (var sprite in Globals._collsprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._enemysprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._flyenemysprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._chaseremysprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._dashpanelsprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._dashringsprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._dashpanelsprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._springsprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._railsprites)
            {
                sprite.Draw(spriteBatch);
            }
            foreach (var sprite in Globals._goalringsprites)
            {
                sprite.Draw(spriteBatch);
            }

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

                spriteBatch.DrawString(buttonFont, RingText, new Vector2(115, 1010),
                Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(buttonFont, TimerText, new Vector2(60, 247),
                Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
                spriteBatch.DrawString(buttonFont, ScoreText, new Vector2(60, 100),
                Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);

                foreach (var sprite in Globals._ranksprites)
                {
                    sprite.Draw(spriteBatch);
                }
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

            if (Globals.Paused == false)
            {
                camera.Update(gameTime, _game);

                #region HUDElements

                if (Globals.Dead == false)
                {
                    elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

                    TimerText = TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss\.ff");
                    ScoreText = Globals.score.ToString();
                    RingText = Globals.RingCount.ToString();

                    Globals.TimeScore = elapsedSeconds * 100f;
                }

                #endregion

                #region UpdateRect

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

                foreach (var eggpawn in Globals._enemysprites)
                {
                    eggpawn.EnemyRect = new Rectangle((int)eggpawn.EnemyPos.X + 5, (int)eggpawn.EnemyPos.Y + 4, 85, 104);
                }
                foreach (var flyenemy in Globals._flyenemysprites)
                {
                    flyenemy.EnemyRect = new Rectangle((int)flyenemy.EnemyPos.X + 84, (int)flyenemy.EnemyPos.Y + 29, 10, 74);
                }
                foreach (var chaser in Globals._chaseremysprites)
                {
                    chaser.EnemyRect = new Rectangle((int)chaser.EnemyPos.X, (int)chaser.EnemyPos.Y + 29, 103, 47);
                }
                foreach (var ring in Globals._collsprites)
                {
                    ring.CollRect = new Rectangle((int)ring.CollectPosition.X + 22, (int)ring.CollectPosition.Y + 51, 50, 50);
                }
                foreach (var dashpanel in Globals._dashpanelsprites)
                {
                    dashpanel.DashRect = new Rectangle((int)dashpanel.DashPosition.X, (int)dashpanel.DashPosition.Y + 64, 220, 20);
                }
                foreach (var dashring in Globals._dashringsprites)
                {
                    dashring.DashRect = new Rectangle((int)dashring.DashPos.X + 21, (int)dashring.DashPos.Y, 69, 150);
                }
                foreach (var spring in Globals._springsprites)
                {
                    spring.SpringRect = new Rectangle((int)spring.SpringPos.X + 24, (int)spring.SpringPos.Y + 65, 62, 65);
                }
                foreach (var rail in Globals._railsprites)
                {
                    rail.RailRect = new Rectangle((int)rail.RailPos.X, (int)rail.RailPos.Y - 120, 1500, 25);
                }
                foreach (var goalRing in Globals._goalringsprites)
                {
                    goalRing.CollRect = new Rectangle((int)goalRing.CollectPosition.X, (int)goalRing.CollectPosition.Y, 110, 110);
                }

                #endregion

                #region SoundTrack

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

                if (Globals.RingCount < 0)
                {
                    Globals.RingCount = 0;
                }
                if (BoostMeterRect.Width > 0)
                    Globals.BoostAvailable = true;

                if (BoostMeterRect.Width > BoostMeter.Width)
                {
                    BoostMeterRect.Width = BoostMeter.Width;
                }

                if (Globals.RingCount > 999)
                {
                    Globals.RingCount = 999;
                }

                #endregion

                #region IframesHandling

                foreach (var sonic in Globals._sprites)
                {
                    if (sonic.Invincible == true && sonic.Iframes > 0)
                    {
                        sonic.Iframes--;
                    }
                    if (sonic.Iframes == 0)
                    {
                        sonic.Invincible = false;
                        sonic.Iframes = 0;
                    }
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

                foreach (var sprite in Globals._dashringsprites)
                    sprite.Update(gameTime, Globals._dashringsprites);

                foreach (var sprite in Globals._dashpanelsprites)
                    sprite.Update(gameTime, Globals._dashpanelsprites);

                foreach (var sprite in Globals._enemysprites)
                    sprite.Update(gameTime, Globals._enemysprites);

                foreach (var sprite in Globals._flyenemysprites)
                    sprite.Update(gameTime, Globals._flyenemysprites);

                foreach (var sprite in Globals._chaseremysprites)
                    sprite.Update(gameTime, Globals._chaseremysprites);

                foreach (var sprite in Globals._ranksprites)
                    sprite.Update(gameTime, Globals._ranksprites);

                foreach (var sprite in Globals._springsprites)
                    sprite.Update(gameTime, Globals._springsprites);

                foreach (var sprite in Globals._goalringsprites)
                    sprite.Update(gameTime, Globals._goalringsprites, GoalRingLoop, GoalRingAmbienceLoop);

                foreach (var sprite in Globals._railsprites)
                {
                    sprite.Update(gameTime, Globals._railsprites);

                    if (Globals.WhichState == 1)
                    {
                        sprite.WhichState = 1;
                    }
                    if (Globals.WhichState == 2)
                    {
                        sprite.WhichState = 2;
                    }
                    if (Globals.WhichState == 3)
                    {
                        sprite.WhichState = 3;
                    }
                    if (Globals.WhichState == 4)
                    {
                        sprite.WhichState = 4;
                    }
                    if (Globals.WhichState == 5)
                    {
                        sprite.WhichState = 5;
                    }
                    if (Globals.WhichState == 6)
                    {
                        sprite.WhichState = 6;
                    }
                    if (Globals.WhichState == 7)
                    {
                        sprite.WhichState = 7;
                    }
                    if (Globals.WhichState == 8)
                    {
                        sprite.WhichState = 8;
                    }
                }

                #endregion

                #region Collisions

                foreach (var sonic in Globals._sprites)
                {
                    if (Globals.Dead == false)
                    {
                        #region EnemyCollsions

                        if (sonic.Damaged == false && sonic.Invincible == false)
                        {
                            foreach (var eggpawn in Globals._enemysprites)
                            {
                                if (sonic.PlayerRectangle.Intersects(eggpawn.EnemyRect))
                                {
                                    if (Globals.Boosting == true || sonic.SpinCharge == true || sonic.Rolling == true || Globals.SuperSonic == true || sonic.Up == true || sonic.HomingAttack == true && sonic.Damaged == false)
                                    {
                                        Globals.score += 1000;
                                        BoostMeterRect.Width += 10;
                                        enemygoboom.Play();
                                        eggpawn.EnemyPosition.X += Random.Shared.Next(2000, 6500);
                                        sonic.HomingAttack = false;
                                        if (sonic.Up == true)
                                        {
                                            sonic.HasJumped = false;
                                            sonic.JumpForce = 20;
                                        }
                                    }
                                    else
                                    {
                                        if (Globals.RingCount > 0)
                                        {
                                            if (sonic.PlayerDirecton == "Right")
                                            {
                                                sonic.HasJumped = false;
                                                sonic.PlayerPSTN.Y -= sonic.JumpForce;
                                                sonic.JumpForce--;
                                                sonic.PlayerVelocity.X -= 15;
                                            }
                                            if (sonic.PlayerDirecton == "Left")
                                            {
                                                sonic.HasJumped = false;
                                                sonic.PlayerPSTN.Y -= sonic.JumpForce;
                                                sonic.JumpForce--;
                                                sonic.PlayerVelocity.X += 15;
                                            }
                                            sonic.JumpForce = 20;
                                            ringdrop.Play();
                                            sonic.Damaged = true;
                                            sonic.Invincible = true;
                                            sonic.Iframes = 180;
                                            sonic.Momentum = 0;
                                        }

                                        if (Globals.RingCount <= 0)
                                        {
                                            Globals.Dead = true;
                                            sonic.JumpForce = 25;
                                        }
                                    }
                                }
                            }
                            foreach (var fly in Globals._flyenemysprites)
                            {
                                if (sonic.PlayerRectangle.Intersects(fly.EnemyRect) && sonic.Damaged == false)
                                {
                                    if (Globals.Boosting == true || sonic.SpinCharge == true || sonic.Rolling == true || Globals.SuperSonic == true || sonic.Up == true && sonic.Damaged == false)
                                    {
                                        Globals.score += 1000;
                                        BoostMeterRect.Width += 10;
                                        enemygoboom.Play();
                                        fly.EnemyPosition.X += Random.Shared.Next(2000, 6500);
                                        if (sonic.Up == true)
                                        {
                                            sonic.HasJumped = false;
                                            sonic.JumpForce = 25;
                                        }
                                    }
                                    else
                                    {
                                        if (Globals.RingCount > 0)
                                        {
                                            if (sonic.PlayerDirecton == "Right")
                                            {
                                                sonic.HasJumped = false;
                                                sonic.PlayerPSTN.Y -= sonic.JumpForce;
                                                sonic.JumpForce--;
                                                sonic.PlayerVelocity.X -= 15;
                                            }
                                            if (sonic.PlayerDirecton == "Left")
                                            {
                                                sonic.HasJumped = false;
                                                sonic.PlayerPSTN.Y -= sonic.JumpForce;
                                                sonic.JumpForce--;
                                                sonic.PlayerVelocity.X += 15;
                                            }
                                            sonic.JumpForce = 20;
                                            ringdrop.Play();
                                            sonic.Damaged = true;
                                            sonic.Invincible = true;
                                            sonic.Iframes = 180;
                                            sonic.Momentum = 0;
                                        }

                                        if (Globals.RingCount <= 0)
                                        {
                                            Globals.Dead = true;
                                            sonic.JumpForce = 25;
                                        }
                                    }
                                }
                            }
                            foreach (var chaser in Globals._chaseremysprites)
                            {
                                if (chaser.EnemyPos.X > sonic.PlayerPosition.X - 4000 && chaser.EnemyPos.X < sonic.PlayerPosition.X)
                                {
                                    ChaserMusicLoop.Play();
                                    SuperSonicThemeLoop.Pause();
                                    songloop.Pause();
                                }
                                if (chaser.EnemyPos.X >= sonic.PlayerPosition.X && chaser.EnemyPos.X < sonic.PlayerPosition.X + 100)
                                {
                                    ChaserResLoop.Play();
                                    ChaserMusicLoop.Stop();
                                    SuperSonicThemeLoop.Resume();
                                    songloop.Resume();
                                }
                                if (sonic.PlayerRectangle.Intersects(chaser.EnemyRect) && sonic.Damaged == false)
                                {
                                    ChaserMusicLoop.Stop();
                                    if (Globals.Boosting == true || sonic.SpinCharge == true || sonic.Rolling == true || Globals.SuperSonic == true || sonic.Up == true && sonic.Damaged == false)
                                    {
                                        Globals.score += 1000;
                                        BoostMeterRect.Width += 10;
                                        enemygoboom.Play();
                                        chaser.EnemyPosition.X += 10000;
                                        if (sonic.Up == true)
                                        {
                                            sonic.HasJumped = false;
                                            sonic.JumpForce = 20;
                                        }
                                    }
                                    else
                                    {
                                        if (Globals.RingCount > 0)
                                        {
                                            if (sonic.PlayerDirecton == "Right")
                                            {
                                                sonic.HasJumped = false;
                                                sonic.PlayerPSTN.Y -= sonic.JumpForce;
                                                sonic.JumpForce--;
                                                sonic.PlayerVelocity.X -= 15;
                                            }
                                            if (sonic.PlayerDirecton == "Left")
                                            {
                                                sonic.HasJumped = false;
                                                sonic.PlayerPSTN.Y -= sonic.JumpForce;
                                                sonic.JumpForce--;
                                                sonic.PlayerVelocity.X += 15;
                                            }
                                            sonic.JumpForce = 20;
                                            ringdrop.Play();
                                            sonic.Damaged = true;
                                            sonic.Invincible = true;
                                            sonic.Iframes = 180;
                                            sonic.Momentum = 0;
                                        }

                                        if (Globals.RingCount <= 0)
                                        {
                                            Globals.Dead = true;
                                            sonic.JumpForce = 25;
                                        }
                                    }
                                }
                            }
                        }

                        #endregion

                        #region ObjectCollisions

                        foreach (var ring in Globals._collsprites)
                        {
                            if (sonic.PlayerRectangle.Intersects(ring.CollectRTGL))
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

                                ring.CollectPosition.X += 10000;
                                totalRings += 1;

                                RingSFX.Play();
                            }
                        }
                        foreach (var dashring in Globals._dashringsprites)
                        {
                            if (sonic.PlayerRectangle.Intersects(dashring.DashRect))
                            {
                                sonic.PlayerVelocity.X += 250;
                                Globals.score += 200;
                                RainbowRingSFX.Play();
                                feelinggoodloop.Play();
                            }
                        }
                        foreach (var dashpanel in Globals._dashpanelsprites)
                        {
                            if (sonic.PlayerRectangle.Intersects(dashpanel.DashRect))
                            {
                                sonic.PlayerDirecton = "Right";
                                sonic.PlayerVelocity.X += 40;
                                DashPanelSFX.Play();
                                if (dashpanel.DashPosition.X <= sonic.PlayerPosition.X - 5000)
                                {
                                    dashpanel.DashPosition.X = sonic.PlayerPosition.X + 5000;
                                }
                            }
                        }
                        foreach (var rail in Globals._railsprites)
                        {
                            if (sonic.PlayerRectangle.Intersects(rail.RailRect))
                            {
                                sonic.PlayerPSTN.Y = rail.RailRTGL.Y;
                                sonic.Grinding = true;

                                RailAttachLoop.Play();

                                RailGrindLoop.Play();
                                sonic.HasJumped = false;
                                sonic.Up = false;
                                if (sonic.Grinding == true)
                                {
                                    if (sonic.PlayerDirecton == "Right")
                                    {
                                        sonic.PlayerVelocity.X += 30;
                                    }
                                    if (sonic.PlayerDirecton == "Left")
                                    {
                                        sonic.PlayerVelocity.X -= 30;
                                    }
                                }

                                if (rail.RailPosition.X <= sonic.PlayerPosition.X - 5000)
                                {
                                    rail.RailPosition.X = sonic.PlayerPosition.X + 5000;
                                }
                            }
                            if ((sonic.PlayerPosition.X < rail.RailRect.X || sonic.PlayerPosition.X > rail.RailRect.X + 1500) && sonic.Grinding == true)
                            {
                                if (sonic.PlayerDirecton == "Right")
                                {
                                    sonic.PlayerVelocity.X += 30;
                                }
                                if (sonic.PlayerDirecton == "Left")
                                {
                                    sonic.PlayerVelocity.X -= 30;
                                }
                                sonic.Grinding = false;
                                RailGrindLoop.Stop();
                                sonic.HasJumped = true;
                                sonic.JumpForce = 0;
                                sonic.Up = true;
                            }
                        }
                        foreach (var Spring in Globals._springsprites)
                        {
                            if (sonic.PlayerRectangle.Intersects(Spring.SpringRTGL))
                            {
                                if (sonic.PlayerPosition.Y < Spring.SpringPosition.Y)
                                {
                                    sonic.Up = true;
                                    Spring.Collided = true;
                                    sonic.HasJumped = false;
                                    sonic.JumpForce = 30;
                                    SpringSFX.Play();
                                }
                                else
                                    sonic.PlayerPSTN.Y -= 1;
                            }

                            if (sonic.HasJumped == true)
                            {
                                Spring.Collided = false;
                            }
                        }
                        foreach (var goalRing in Globals._goalringsprites)
                        {
                            if (sonic.PlayerRectangle.Intersects(goalRing.CollectRTGL))
                            {
                                GoalRingLoop.Play();
                                GoalRingAmbienceLoop.Stop();
                                TestStateLoop.Stop();
                                Globals.RingCount = totalRings;
                                ResultTimeText = TimeScore.ToString();
                                _game.changeState(new ResultState(_game, _graphicsDevice, _content));
                                changedState = true;
                            }

                            if (Keyboard.GetState().IsKeyDown(Keys.K))
                            {
                                sonic.PlayerPSTN.X = goalRing.CollectPosition.X - 400;
                            }

                            if (sonic.PlayerPosition.X > goalRing.CollectPosition.X + 2000)
                            {
                                sonic.PlayerPSTN.X = goalRing.CollectPosition.X + 2000;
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
                        songloop.Stop();
                        SuperSonicThemeLoop.Stop();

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
