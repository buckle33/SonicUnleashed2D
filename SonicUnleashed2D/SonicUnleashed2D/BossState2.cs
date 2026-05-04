using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace SonicUnleashed2D
{
    public class BossState2 : State
    {
        #region Variables

        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        Camera camera;

        private List<Component> _gameComponents;

        public bool changedState = false;

        public int EggmanVL;

        public int EggmanTimer = 120;

        public FireBall fireBall;
        public Drill drill;

        #endregion

        #region Methods

        public BossState2(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            ReadyTimer = 45;
            GoTimer = 45;

            Globals.Local = "DR";


            EggmanVL = Random.Shared.Next(1, 6);

            camera = new Camera(graphicsDevice.Viewport);

            BoostMeterRect.Width = 0;
            BossRect.Width = 582;

            spriteBatch = new SpriteBatch(graphicsDevice);

            _gameComponents = new List<Component>()
            {

            };

            fireBall = new FireBall(content, content.Load<Texture2D>("FireBall"), new Rectangle());

            drill = new Drill(content, content.Load<Texture2D>("EggDragoonDrill"), new Rectangle());

            background = content.Load<Texture2D>("EDBackground");

            EgTL.Play();
        }

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(MainMenuBackground, new Rectangle(0, 0, 1920, 1080), Color.White);

            spriteBatch.End();

            #region Main Game

            spriteBatch.Begin(SpriteSortMode.Deferred,
                BlendState.AlphaBlend,
                null, null, null, null, camera.transform);

            int xcord = 0;
            int minusxcord = 0;

            for (int i = 0; i < 1000; i++)
            {
                spriteBatch.Draw(background, new Rectangle(xcord + 7680, -750, 7680, 2160), Color.White);
                xcord = xcord + 7680;
                spriteBatch.Draw(background, new Rectangle(minusxcord - 7680, -750, 7680, 2160), Color.White);
                minusxcord = minusxcord - 7680;
            }

            spriteBatch.Draw(reticleTXTR, recticleRTGL, Color.White);

            spriteBatch.Draw(background, new Rectangle(0, -750, 7680, 2160), Color.White);

            spriteBatch.Draw(EggDragoon, new Rectangle((int)EggDragoonPos.X, (int)EggDragoonPos.Y, 1500, 1000), Color.White);

            foreach (var sprite in Globals._enemysprites)
            {
                sprite.Draw(spriteBatch);
            }

            foreach (var sprite in Globals._railsprites)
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

            foreach (var sprite in Globals._collsprites)
            {
                sprite.Draw(spriteBatch);
            }

            foreach (var sprite in Globals._dashringsprites)
            {
                sprite.Draw(spriteBatch);
            }

            if (BossRect.Width < 300)
            {
                fireBall.Draw(spriteBatch);
            }
            if (BossRect.Width < 200)
            {
                drill.Draw(spriteBatch);
            }

            foreach (var sonic in Globals._sprites)
            {
                if (sonic.PlayerPSTN.X > EggDragoonPos.X - 200 && sonic.PlayerPSTN.X < EggDragoonPos.X + 200 && sonic.Up == true)
                {
                    spriteBatch.Draw(reticleTXTR, new Rectangle((int)EggDragoonPos.X + 650, (int)EggDragoonPos.Y + 650, 100, 100), Color.White);
                    reticleSFXLoop.Play();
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
                        VsEggDragoonLoop.Pause();
                    }
                    if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed && Globals.Paused == true)
                    {
                        Globals.Paused = false;
                        VsEggDragoonLoop.Resume();
                    }
                }
                if (Globals.Controller == false)
                {
                    if (Keyboard.GetState().IsKeyDown(Keys.P) && Globals.Paused == false)
                    {
                        Globals.Paused = true;
                        VsEggDragoonLoop.Pause();
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.O) && Globals.Paused == true)
                    {
                        Globals.Paused = false;
                        VsEggDragoonLoop.Resume();
                    }
                }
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

            if (Globals.Paused == false)
            {
                camera.Update(gameTime, _game);

                #region UpdateRect

                EggDragoonPos.X += 44.5f;

                EggmanTimer--;

                EggDragoonRect = new Rectangle((int)EggDragoonPos.X + 650, (int)EggDragoonPos.Y + 650, 100, 100);

                if (BossRect.Width < 300)
                {
                    fireBall.BallRTGL = new Rectangle((int)fireBall.BallPSTN.X + 50, (int)fireBall.BallPSTN.Y + 3, 378, 378);
                }

                if (BossRect.Width < 200)
                {
                    drill.DrillRTGL = new Rectangle((int)drill.DrillPSTN.X, (int)drill.DrillPSTN.Y + 26, 276, 35);
                }

                foreach (var eggpawn in Globals._enemysprites)
                {
                    eggpawn.EnemyRect = new Rectangle((int)eggpawn.EnemyPos.X + 5, (int)eggpawn.EnemyPos.Y + 4, 85, 104);
                }

                foreach (var dashring in Globals._dashringsprites)
                {
                    dashring.DashRect = new Rectangle((int)dashring.DashPos.X + 21, (int)dashring.DashPos.Y, 69, 150);
                }

                foreach (var rail in Globals._railsprites)
                {
                    rail.RailRect = new Rectangle((int)rail.RailPos.X, (int)rail.RailPos.Y - 120, 1500, 25);
                }

                foreach (var sonic in Globals._sprites)
                {
                    sonic.PlayerRectangle = new Rectangle((int)sonic.PlayerPosition.X + 14, (int)sonic.PlayerPosition.Y + 20, 82, 110);

                    if (EggDragoonPos.X < sonic.PlayerPSTN.X - 2500)
                    {
                        EggDragoonPos.X = sonic.PlayerPSTN.X + 2500;
                    }
                    if (EggDragoonPos.X > sonic.PlayerPSTN.X + 10000)
                    {
                        EggDragoonPos.X = sonic.PlayerPSTN.X - 2000;
                    }

                    if (sonic.Damaged == true)
                    {
                        if (Globals.RingCount > 0)
                        {
                            damage.Play();
                            Globals.RingCount = Globals.RingCount - 20;
                        }
                    }
                }
                foreach (var ring in Globals._collsprites)
                {
                    ring.CollectRTGL = new Rectangle((int)ring.CollectPosition.X + 22, (int)ring.CollectPosition.Y + 51, 50, 50);
                }

                #endregion

                #region Timers, Boost and Rings

                if (BossRect.Width <= 0)
                {
                    EgL06.Play();
                    Globals.RingCount = totalRings;
                    Globals.Time = elapsedSeconds;
                    _game.changeState(new ResultState(_game, _graphicsDevice, _content));
                    changedState = true;
                    superSonicAuraLoop.Stop();
                    VsEggDragoonLoop.Stop();
                    boostsfxloop.Stop();
                }

                if (EggmanTimer == 0)
                {
                    EggmanVL = Random.Shared.Next(1, 6);
                    EggmanTimer = 120;
                }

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

                if (Globals.Dead == false)
                {
                    elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

                    TimerText = TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss\.ff");

                    ScoreText = Globals.score.ToString();
                    Globals.TimeScore = elapsedSeconds * 100f;
                    RingText = Globals.RingCount.ToString();
                }

                #endregion

                #region Soundtrack

                if (VsEggDragoonLoop.State != SoundState.Playing)
                {
                    VsEggDragoonLoop.Play();
                }

                #endregion

                #region Object Updates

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

                foreach (var sprite in Globals._enemysprites)
                    sprite.Update(gameTime, Globals._enemysprites);

                foreach (var sprite in Globals._railsprites)
                    sprite.Update(gameTime, Globals._railsprites);

                #endregion

                #region Collisions

                foreach (var sonic in Globals._sprites)
                {
                    if (sonic.PlayerPSTN.Y == 1100)
                    {
                        if (BoostMeterRect.Width > 0)
                        {
                            Globals.BoostAvailable = true;
                        }
                    }
                    if (sonic.PlayerPosition.X > EggDragoonPos.X - 200 && sonic.PlayerPosition.X < EggDragoonPos.X + 200 && sonic.Up == true && sonic.PlayerVelocity.Y == 0)
                    {
                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && sonic.HomingAttack == false && sonic.HasJumped == true)
                        {
                            sonic.HomingAttack = true;
                        }
                    }

                    if (sonic.HomingAttack == true)
                    {
                        homingdashloop.Play();
                        boostattackloop.Play();

                        if (sonic.PlayerPosition.X != EggDragoonRect.X)
                        {
                            if (sonic.PlayerPosition.X < EggDragoonRect.X)
                            {
                                sonic.PlayerPSTN.X += 50;
                            }
                            if (sonic.PlayerPosition.X > EggDragoonRect.X)
                            {
                                sonic.PlayerPSTN.X -= 50;
                            }
                        }
                        if (sonic.PlayerPosition.Y != EggDragoonRect.Y)
                        {
                            if (sonic.PlayerPosition.Y < EggDragoonRect.Y)
                            {
                                sonic.PlayerPSTN.Y += 40;
                            }
                            if (sonic.PlayerPosition.Y > EggDragoonRect.Y)
                            {
                                sonic.PlayerPSTN.Y -= 40;
                            }
                        }
                        if (sonic.PlayerPosition.Y != EggDragoonRect.Y)
                        {
                            sonic.PlayerPSTN.Y = EggDragoonRect.Y;
                        }
                    }

                    if (sonic.PlayerRectangle.Intersects(EggDragoonRect) && sonic.Up == true)
                    {
                        sonic.HomingAttack = false;
                        BossRect.Width -= 10;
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
                        sonic.Momentum = 0;

                        if (sonic.Up == true)
                        {
                            sonic.HasJumped = false;
                            sonic.JumpForce = 20;
                        }
                        explosionloop.Play();
                        Globals.score += 1000;
                        if (EggmanVL == 1)
                        {
                            EgL01.Play();
                        }
                        if (EggmanVL == 2)
                        {
                            EgL02.Play();
                        }
                        if (EggmanVL == 3)
                        {
                            EgL03.Play();
                        }
                        if (EggmanVL == 4)
                        {
                            EgL04.Play();
                        }
                        if (EggmanVL == 5)
                        {
                            EgL05.Play();
                        }
                        if (EggmanVL == 6)
                        {
                            EgL06.Play();
                        }
                    }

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

                        if (sonic.PlayerRectangle.Intersects(fireBall.BallRTGL))
                        {
                            SimmerDownLoop.Play();
                            if (Globals.SuperSonic == false && sonic.Damaged == false)
                            {
                                sonic.Damaged = true;
                                ringdroploop.Play();
                                burnloop.Play();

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
                                    sonic.JumpForce = 30;
                                    ringdroploop.Play();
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

                        if (sonic.PlayerRectangle.Intersects(drill.DrillRTGL))
                        {
                            SimmerDownLoop.Play();
                            if (Globals.SuperSonic == false && sonic.Damaged == false)
                            {
                                sonic.Damaged = true;
                                ringdroploop.Play();
                                drillloop.Play();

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
                                    sonic.JumpForce = 30;
                                    ringdroploop.Play();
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
                }

                #endregion

                #region General

                if (BossRect.Width < 200)
                {
                    drill.Update(gameTime);
                }
                if (BossRect.Width < 300)
                {
                    fireBall.Update(gameTime);
                }

                #endregion

                #region DeathHandling

                if (Globals.Dead == true)
                {
                    foreach (var sonic in Globals._sprites)
                    {
                        GameOverLoop.Play();
                        superSonicAuraLoop.Stop();
                        VsEggDragoonLoop.Stop();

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
