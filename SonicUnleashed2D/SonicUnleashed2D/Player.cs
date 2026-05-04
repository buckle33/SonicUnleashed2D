using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;

namespace SonicUnleashed2D
{
    public class Player
    {
        #region Variables

        public KeyboardState _currentkey, _previouskey;

        public Vector2 PlayerPSTN, PlayerVelocity;
        public Texture2D PlayerTXTR, StaticPlayerTXTR;
        public Rectangle PlayerRTGL, PlayerRectangle;

        public Color[] textureData;

        public float Momentum = 0, YMomentum = 0, Charge = 0, JumpForce = 25;

        public static List<Player> _sprites;
        protected AnimationManager _animationManager;
        protected Dictionary<string, Animation> _animations;

        public int AirTime = 50, RingCountdown = 60, Iframes = 0;

        public bool Collided { get; set; }

        public bool Damaged, HasJumped, Sprinting, Rolling, Up, SpinCharge, HomingAttack, DoubleJump = false, Invincible = false, Grinding = false, OnPlatform = false,
        Flight = false;

        public string PlayerDirecton = "Right";

        public Vector2 PlayerPosition
        {
            get { return PlayerPSTN; }
            set
            {
                PlayerPSTN = value;
                _animationManager.Position = PlayerPSTN;
            }
        }

        #endregion

        #region Methods

        public void Draw(SpriteBatch spriteBatch)
        {
            if (PlayerTXTR != null)
                spriteBatch.Draw(PlayerTXTR, PlayerPosition, Color.White);
            else if (_animationManager != null)
                _animationManager.Draw(spriteBatch);
        }

        protected virtual void Gravity()
        {
            if (Globals.FinalState == false && Globals.Dead == false)
            {
                if (AirTime == 0)
                {
                    HasJumped = true;
                }
                if (HasJumped == true)
                {
                    PlayerPSTN.Y += JumpForce;
                    JumpForce++;
                }
                if (PlayerRTGL.Y + PlayerPosition.Y >= 1100)
                {
                    HomingAttack = false;
                    HasJumped = false;
                    DoubleJump = false;
                    Damaged = false;
                    Up = false;
                    AirTime = 50;
                    PlayerVelocity.Y = 0f;
                    if (Globals.SuperSonic == false)
                    {
                        JumpForce = 25;
                    }
                    if (Globals.SuperSonic == true)
                    {
                        JumpForce = 30;
                    }
                }

                #region Boundaries

                if (Globals.FinalState == true && Globals.Dead == false)
                {
                    if (PlayerPosition.X < -1000)
                    {
                        PlayerPSTN.X = -1000;
                    }
                    if (PlayerPosition.X > 6000)
                    {
                        PlayerPSTN.X = 6000;
                    }
                    if (PlayerPosition.Y > 1100)
                    {
                        PlayerPSTN.Y = 1100;

                    }
                    if (PlayerPosition.Y < 20)
                    {
                        PlayerPSTN.Y = 20;
                    }
                }

                if (Globals.FinalState == false)
                {
                    if (PlayerPosition.X < 0)
                    {
                        PlayerPSTN.X = 0;
                    }

                    else if (PlayerPosition.Y > 1100)
                    {
                        PlayerPSTN.Y = 1100;
                    }
                    if (PlayerPosition.Y < 20)
                    {
                        PlayerPSTN.Y = 20;
                    }
                }

                #endregion
            }
        }

        public Player(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public Player(Texture2D _PlayerTXTR)
        {
            PlayerTXTR = _PlayerTXTR;
            textureData = new Color[PlayerTXTR.Width * PlayerTXTR.Height];
            PlayerTXTR.GetData(textureData);
            PlayerRectangle = PlayerRTGL;
        }

        protected virtual void SetAnimations()
        {
            if (Globals.FinalState == false)
            {
                #region Sonic

                if (Globals.SuperSonic == false)
                {
                    if (Damaged == true && PlayerDirecton == "Left")
                        _animationManager.Play(_animations["SonicDamagedRight"]);
                    if (Damaged == true && PlayerDirecton == "Right")
                        _animationManager.Play(_animations["SonicDamagedLeft"]);

                    if (Globals.Dead == true)
                    {
                        _animationManager.Play(_animations["SonicDead"]);
                    }

                    if (Damaged == false && Globals.Dead == false)
                    {
                        if (PlayerDirecton == "Left")
                        {
                            if (Up == false)
                            {
                                if (PlayerVelocity.X == 0 && SpinCharge == false)
                                    _animationManager.Play(_animations["SonicIdleLeft"]);
                                if (Rolling == false && Grinding == false)
                                {
                                    if (Sprinting == true)
                                        _animationManager.Play(_animations["SprintCycleLeft"]);
                                    else if (Globals.Boosting == true)
                                        _animationManager.Play(_animations["BoostCycleLeft"]);
                                }
                            }
                            else if (Up == true && Damaged == false && Grinding == false)
                                _animationManager.Play(_animations["SonicJumpLeft"]);
                            if (Rolling == true && Up == false)
                                _animationManager.Play(_animations["SonicRollLeft"]);
                            if (SpinCharge == true && PlayerVelocity.X == 0)
                                _animationManager.Play(_animations["SonicRollLeft"]);
                            if (Grinding == true)
                                _animationManager.Play(_animations["SonicGrindLeft"]);
                        }

                        if (PlayerDirecton == "Right")
                        {
                            if (Up == false)
                            {
                                if (PlayerVelocity.X == 0 && SpinCharge == false)
                                    _animationManager.Play(_animations["SonicIdleRight"]);
                                if (Rolling == false && Grinding == false)
                                {
                                    if (Sprinting == true)
                                        _animationManager.Play(_animations["SprintCycleRight"]);
                                    else if (Globals.Boosting == true)
                                        _animationManager.Play(_animations["BoostCycleRight"]);
                                }
                            }
                            else if (Up == true && Damaged == false && Grinding == false)
                                _animationManager.Play(_animations["SonicJumpRight"]);
                            if (Rolling == true && Up == false)
                                _animationManager.Play(_animations["SonicRollRight"]);
                            else if (SpinCharge == true && PlayerVelocity.X == 0)
                                _animationManager.Play(_animations["SonicRollRight"]);
                            if (Grinding == true)
                                _animationManager.Play(_animations["SonicGrindRight"]);
                        }
                    }
                }

                #endregion

                #region Super Sonic

                if (Globals.SuperSonic == true && Flight == false)
                {
                    if (PlayerDirecton == "Left")
                    {
                        if (Up == false)
                        {
                            if (PlayerVelocity.X == 0 && SpinCharge == false)
                                _animationManager.Play(_animations["SuperSonicIdleLeft"]);
                            if (Rolling == false)
                            {
                                if (Sprinting == true)
                                    _animationManager.Play(_animations["SuperSprintCycleLeft"]);
                                else if (Globals.Boosting == true)
                                    _animationManager.Play(_animations["SuperBoostCycleLeft"]);
                            }
                        }
                        else if (Up == true)
                            _animationManager.Play(_animations["SuperSonicJumpLeft"]);
                        if (Rolling == true)
                            _animationManager.Play(_animations["SuperSonicJumpLeft"]);
                        else if (SpinCharge == true && PlayerVelocity.X == 0)
                            _animationManager.Play(_animations["SuperSonicJumpLeft"]);

                        if (Grinding == true)
                        {
                            _animationManager.Play(_animations["SuperSprintCycleLeft"]);
                        }
                    }

                    if (PlayerDirecton == "Right")
                    {
                        if (Up == false)
                        {
                            if (PlayerVelocity.X == 0 && SpinCharge == false)
                                _animationManager.Play(_animations["SuperSonicIdleRight"]);
                            if (Rolling == false)
                            {
                                if (Sprinting == true)
                                    _animationManager.Play(_animations["SuperSprintCycleRight"]);
                                else if (Globals.Boosting == true)
                                    _animationManager.Play(_animations["SuperBoostCycleRight"]);
                            }
                        }
                        else if (Up == true)
                            _animationManager.Play(_animations["SuperSonicJumpRight"]);
                        if (Rolling == true)
                            _animationManager.Play(_animations["SuperSonicJumpRight"]);
                        else if (SpinCharge == true && PlayerVelocity.X == 0)
                            _animationManager.Play(_animations["SuperSonicJumpRight"]);

                        if (Grinding == true)
                        {
                            _animationManager.Play(_animations["SuperSprintCycleRight"]);
                        }
                    }
                }

                #endregion
            }
            if (Globals.FinalState == true)
            {
                #region FinalBossPlayer

                if (Globals.Dead == true)
                {
                    _animationManager.Play(_animations["SonicDead"]);
                }
                if (Globals.Dead == false)
                {
                    if (PlayerDirecton == "Left")
                    {
                        if (PlayerVelocity.X == 0 && Keyboard.GetState().IsKeyUp(Keys.E))
                            _animationManager.Play(_animations["SuperSonicIdleLeft"]);
                        if (Rolling == false)
                        {
                            if (Sprinting == true)
                                _animationManager.Play(_animations["SuperSprintCycleLeft"]);
                            else if (Globals.Boosting == true)
                                _animationManager.Play(_animations["SuperBoostCycleLeft"]);
                        }
                        if (Keyboard.GetState().IsKeyDown(Keys.E))
                        {
                            _animationManager.Play(_animations["SuperSonicJumpLeft"]);
                        }
                    }

                    if (PlayerDirecton == "Right")
                    {
                        if (PlayerVelocity.X == 0 && Keyboard.GetState().IsKeyUp(Keys.E))
                            _animationManager.Play(_animations["SuperSonicIdleRight"]);
                        if (Rolling == false)
                        {
                            if (Sprinting == true)
                                _animationManager.Play(_animations["SuperSprintCycleRight"]);
                            else if (Globals.Boosting == true)
                                _animationManager.Play(_animations["SuperBoostCycleRight"]);
                        }
                        if (Keyboard.GetState().IsKeyDown(Keys.E))
                        {
                            _animationManager.Play(_animations["SuperSonicJumpRight"]);
                        }
                    }
                }

                #endregion
            }
        }

        public void Update(GameTime gameTime, SpriteBatch spriteBatch, List<Player> PlayerSprites, SoundEffect JumpSFX1, SoundEffect JumpSFX2, SoundEffectInstance BoostLoop, SoundEffectInstance HereWeGoLoop,
            SoundEffectInstance SpinDash, SoundEffectInstance BoostAttack, SoundEffect HomingDash, SoundEffect Death, SoundEffectInstance DeathLoop, SoundEffectInstance HomingDashLoop, SoundEffect FeelingGood,
            SoundEffectInstance FeelingGoodLoop, SoundEffectInstance DamagedLoop, SoundEffect SuperSonicAura,
            SoundEffectInstance SuperSonicAuraLoop, SoundEffect SpinChargeFX, SoundEffectInstance SpinChargeLoop)
        {
            SetAnimations();
            Gravity();

            #region SuperSonicManager

            if (Globals.SuperSonic == true)
            {
                if (SuperSonicAuraLoop.State != SoundState.Playing)
                {
                    SuperSonicAuraLoop.Play();
                }

                RingCountdown--;

                if (RingCountdown == 0)
                {
                    if (Flight == false)
                    {
                        Globals.RingCount = Globals.RingCount - 1;
                        RingCountdown = 60;
                    }
                }

                if (Globals.RingCount <= 0)
                {
                    Globals.SuperSonic = false;
                    HasJumped = true;
                    Flight = false;
                }
            }

            #endregion

            #region DamageHandling

            if (Damaged == true)
            {
                HomingAttack = false;
                if (PlayerDirecton == "Right")
                {
                    HasJumped = false;
                    PlayerPSTN.Y -= JumpForce;
                    JumpForce--;
                    PlayerVelocity.X -= 15;
                }
                if (PlayerDirecton == "Left")
                {
                    HasJumped = false;
                    PlayerPSTN.Y -= JumpForce;
                    JumpForce--;
                    PlayerVelocity.X += 15;
                }
            }

            if (Globals.Dead == true)
            {
                HasJumped = false;
                PlayerPSTN.Y -= JumpForce;
                JumpForce--;
            }

            #endregion

            #region General

            _animationManager.Update(gameTime);

            PlayerPosition += PlayerVelocity;
            PlayerVelocity = Vector2.Zero;

            _previouskey = _currentkey;
            _currentkey = Keyboard.GetState();

            if (Globals.Boosting == false)
                BoostLoop.Stop();
            if (Rolling == false)
                SpinDash.Stop();
            if (SpinCharge == false)
                SpinChargeLoop.Stop();

            if (PlayerVelocity.X == 0)
            {
                Rolling = false;
                Globals.Boosting = false;
                Sprinting = false;
                SpinCharge = false;
            }

            if (Rolling == true)
            {
                Sprinting = false;
                Globals.Boosting = false;
            }

            #endregion

            if (Globals.FinalState == false)
            {
                #region Sonic

                if (Globals.Controller == true)
                {
                    #region Controller

                    if (Globals.SuperSonic == false)
                    {
                        SuperSonicAuraLoop.Stop();

                        if (GamePad.GetState(PlayerIndex.One).Buttons.Y == ButtonState.Pressed && Globals.RingCount >= 50)
                        {
                            Globals.SuperSonic = true;
                        }

                        if (Rolling == false && Grinding == false)
                        {
                            if (Damaged == false && HomingAttack == false && Globals.Dead == false)
                            {
                                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X > 0f)
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Right";

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X += Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X += Charge;
                                        if (Charge > 35)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 35)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 35)
                                        Momentum++;
                                    else
                                        Momentum = 35;
                                }
                                else if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X < 0f)
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Left";

                                    PlayerPSTN.X -= 0;

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X -= Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X -= Charge;
                                        if (Charge > 35)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 35)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 35)
                                        Momentum++;
                                    else
                                        Momentum = 35;
                                }

                                if (Momentum > 0)
                                {
                                    if (PlayerDirecton == "Right")
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Right";

                                            PlayerVelocity.X += Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                    if (PlayerDirecton == "Left")
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Left";

                                            PlayerVelocity.X -= Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                }

                                if (Globals.BoostAvailable == true && Up == false)
                                {
                                    if (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed && PlayerDirecton == "Right")
                                    {
                                        Momentum = 45;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Right";

                                        PlayerVelocity.X += Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                    else if (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed && PlayerDirecton == "Left")
                                    {
                                        Momentum = 45;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Left";

                                        PlayerVelocity.X -= Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                }
                                if (SpinCharge == false && Rolling == false && Grinding == false)
                                {
                                    if (PlayerVelocity.X == 0)
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed)
                                        {
                                            Rolling = false;
                                            SpinCharge = true;
                                            Globals.Boosting = false;
                                            Sprinting = false;

                                            PlayerPSTN.X += 0;
                                            PlayerVelocity.X += 0;

                                            if (Charge <= 150)
                                                Charge++;
                                            else
                                                Charge = 150;

                                            if (SpinChargeLoop.State != SoundState.Playing)
                                            {
                                                SpinChargeLoop.Play();
                                            }
                                        }
                                    }

                                    if (Charge > 0)
                                    {
                                        if (Sprinting == false && Globals.Boosting == false)
                                        {
                                            if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Released && PlayerDirecton == "Right")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Right";

                                                PlayerVelocity.X += Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                            else if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Released && PlayerDirecton == "Left")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Left";

                                                PlayerVelocity.X -= Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                        }
                                    }

                                    if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && HasJumped == false)
                                    {
                                        Rolling = false;
                                        Globals.Boosting = false;
                                        Sprinting = false;
                                        Up = true;

                                        if (JumpForce == 25)
                                        {
                                            JumpSFX1.Play();
                                            JumpSFX2.Play();
                                        }
                                    }

                                    if (Up == true)
                                    {
                                        if (JumpForce > 0 && HasJumped == false)
                                        {
                                            PlayerPSTN.Y -= JumpForce;
                                            JumpForce--;
                                        }
                                        if (JumpForce <= 0)
                                        {
                                            HasJumped = true;
                                        }
                                        if (PlayerVelocity.Y >= 0)
                                        {
                                            HomingAttack = false;
                                        }
                                    }

                                    if (DoubleJump == false)
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && HasJumped == true)
                                        {
                                            DoubleJump = true;
                                            JumpSFX1.Play();
                                            HasJumped = false;
                                            JumpForce = 20;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    #endregion
                }

                if (Globals.Controller == false)
                {
                    #region KBM

                    if (Globals.SuperSonic == false)
                    {
                        SuperSonicAuraLoop.Stop();

                        if (Keyboard.GetState().IsKeyDown(Keys.R) && Globals.RingCount >= 50)
                        {
                            Globals.SuperSonic = true;
                        }

                        if (Rolling == false && Grinding == false)
                        {
                            if (Damaged == false && HomingAttack == false && Globals.Dead == false)
                            {
                                if (Keyboard.GetState().IsKeyDown(Keys.D))
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Right";

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X += Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X += Charge;
                                        if (Charge > 35)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 35)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 35)
                                        Momentum++;
                                    else
                                        Momentum = 35;
                                }
                                else if (Keyboard.GetState().IsKeyDown(Keys.A))
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Left";

                                    PlayerPSTN.X -= 0;

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X -= Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X -= Charge;
                                        if (Charge > 35)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 35)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 35)
                                        Momentum++;
                                    else
                                        Momentum = 35;
                                }

                                if (Momentum > 0)
                                {
                                    if (PlayerDirecton == "Right")
                                    {
                                        if (Keyboard.GetState().IsKeyUp(Keys.D))
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Right";

                                            PlayerVelocity.X += Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                    if (PlayerDirecton == "Left")
                                    {
                                        if (Keyboard.GetState().IsKeyUp(Keys.A))
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Left";

                                            PlayerVelocity.X -= Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                }

                                if (Globals.BoostAvailable == true && Up == false)
                                {
                                    if (Keyboard.GetState().IsKeyDown(Keys.D) && (Keyboard.GetState().IsKeyDown(Keys.LeftShift)))
                                    {
                                        Momentum = 45;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Right";

                                        PlayerVelocity.X += Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                    else if (Keyboard.GetState().IsKeyDown(Keys.A) && (Keyboard.GetState().IsKeyDown(Keys.LeftShift)))
                                    {
                                        Momentum = 45;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Left";

                                        PlayerVelocity.X -= Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                }
                                if (SpinCharge == false && Rolling == false && Grinding == false)
                                {
                                    if (PlayerVelocity.X == 0)
                                    {
                                        if (Keyboard.GetState().IsKeyDown(Keys.S))
                                        {
                                            Rolling = false;
                                            SpinCharge = true;
                                            Globals.Boosting = false;
                                            Sprinting = false;

                                            PlayerPSTN.X += 0;
                                            PlayerVelocity.X += 0;

                                            if (Charge <= 150)
                                                Charge++;
                                            else
                                                Charge = 150;

                                            if (SpinChargeLoop.State != SoundState.Playing)
                                            {
                                                SpinChargeLoop.Play();
                                            }
                                        }
                                    }

                                    if (Charge > 0)
                                    {
                                        if (Sprinting == false && Globals.Boosting == false)
                                        {
                                            if (Keyboard.GetState().IsKeyUp(Keys.S) && PlayerDirecton == "Right")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Right";

                                                PlayerVelocity.X += Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                            else if (Keyboard.GetState().IsKeyUp(Keys.S) && PlayerDirecton == "Left")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Left";

                                                PlayerVelocity.X -= Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                        }
                                    }

                                    if (Keyboard.GetState().IsKeyDown(Keys.Space) && HasJumped == false)
                                    {
                                        Rolling = false;
                                        Globals.Boosting = false;
                                        Sprinting = false;
                                        Up = true;

                                        if (JumpForce == 25)
                                        {
                                            JumpSFX1.Play();
                                            JumpSFX2.Play();
                                        }
                                    }

                                    if (Up == true)
                                    {
                                        if (JumpForce > 0 && HasJumped == false)
                                        {
                                            PlayerPSTN.Y -= JumpForce;
                                            JumpForce--;
                                        }
                                        if (JumpForce <= 0)
                                        {
                                            HasJumped = true;
                                        }
                                        if (PlayerVelocity.Y >= 0)
                                        {
                                            HomingAttack = false;
                                        }
                                    }

                                    if (DoubleJump == false)
                                    {
                                        if (Keyboard.GetState().IsKeyDown(Keys.Space) && HasJumped == true)
                                        {
                                            DoubleJump = true;
                                            JumpSFX1.Play();
                                            HasJumped = false;
                                            JumpForce = 20;
                                        }
                                    }
                                }
                            }

                        }
                    }

                    #endregion
                }

                #endregion

                #region Super Sonic

                if (Globals.Controller == true)
                {
                    #region Controller

                    if (Globals.SuperSonic == true)
                    {
                        if (Rolling == false && Grinding == false)
                        {
                            if (Damaged == false && HomingAttack == false && Globals.Dead == false)
                            {
                                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X > 0f)
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Right";

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X += Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X += Charge;
                                        if (Charge > 45)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 45)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 45)
                                        Momentum++;
                                    else
                                        Momentum = 45;
                                }
                                else if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X < 0f)
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Left";

                                    PlayerPSTN.X -= 0;

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X -= Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X -= Charge;
                                        if (Charge > 45)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 45)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 45)
                                        Momentum++;
                                    else
                                        Momentum = 45;
                                }

                                if (Momentum > 0)
                                {
                                    if (PlayerDirecton == "Right")
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Right";

                                            PlayerVelocity.X += Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                    if (PlayerDirecton == "Left")
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Left";

                                            PlayerVelocity.X -= Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                }

                                if (Globals.BoostAvailable == true && Up == false)
                                {
                                    if (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed && PlayerDirecton == "Right")
                                    {
                                        Momentum = 55;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Right";

                                        PlayerVelocity.X += Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                    else if (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed && PlayerDirecton == "Left")
                                    {
                                        Momentum = 55;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Left";

                                        PlayerVelocity.X -= Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                }
                                if (SpinCharge == false && Rolling == false && Grinding == false)
                                {
                                    if (PlayerVelocity.X == 0)
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Pressed)
                                        {
                                            Rolling = false;
                                            SpinCharge = true;
                                            Globals.Boosting = false;
                                            Sprinting = false;

                                            PlayerPSTN.X += 0;
                                            PlayerVelocity.X += 0;

                                            if (Charge <= 150)
                                                Charge++;
                                            else
                                                Charge = 150;

                                            if (SpinChargeLoop.State != SoundState.Playing)
                                            {
                                                SpinChargeLoop.Play();
                                            }
                                        }
                                    }

                                    if (Charge > 0)
                                    {
                                        if (Sprinting == false && Globals.Boosting == false)
                                        {
                                            if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Released && PlayerDirecton == "Right")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Right";

                                                PlayerVelocity.X += Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                            else if (GamePad.GetState(PlayerIndex.One).Buttons.B == ButtonState.Released && PlayerDirecton == "Left")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Left";

                                                PlayerVelocity.X -= Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                        }
                                    }

                                    if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && HasJumped == false)
                                    {
                                        Rolling = false;
                                        Globals.Boosting = false;
                                        Sprinting = false;
                                        Up = true;

                                        if (JumpForce == 30)
                                        {
                                            JumpSFX1.Play();
                                            JumpSFX2.Play();
                                        }
                                    }

                                    if (Up == true)
                                    {
                                        if (JumpForce > 0 && HasJumped == false)
                                        {
                                            PlayerPSTN.Y -= JumpForce;
                                            JumpForce--;
                                        }
                                        if (JumpForce <= 0)
                                        {
                                            HasJumped = true;
                                        }
                                        if (PlayerVelocity.Y >= 0)
                                        {
                                            HomingAttack = false;
                                        }
                                    }

                                    if (DoubleJump == false)
                                    {
                                        if (GamePad.GetState(PlayerIndex.One).Buttons.A == ButtonState.Pressed && HasJumped == true)
                                        {
                                            DoubleJump = true;
                                            JumpSFX1.Play();
                                            HasJumped = false;
                                            JumpForce = 20;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    #endregion
                }

                if (Globals.Controller == false)
                {
                    #region KBM

                    if (Globals.SuperSonic == true)
                    {
                        if (Rolling == false && Grinding == false)
                        {
                            if (Damaged == false && HomingAttack == false && Globals.Dead == false)
                            {
                                if (Keyboard.GetState().IsKeyDown(Keys.D))
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Right";

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X += Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X += Charge;
                                        if (Charge > 45)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 45)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 45)
                                        Momentum++;
                                    else
                                        Momentum = 45;
                                }
                                else if (Keyboard.GetState().IsKeyDown(Keys.A))
                                {
                                    Rolling = false;
                                    SpinCharge = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Left";

                                    PlayerPSTN.X -= 0;

                                    if (Charge == 0)
                                    {
                                        PlayerVelocity.X -= Momentum;
                                    }
                                    if (Charge > 0)
                                    {
                                        PlayerVelocity.X -= Charge;
                                        if (Charge > 45)
                                        {
                                            Charge--;
                                        }
                                        if (Charge < 45)
                                        {
                                            Charge++;
                                        }
                                    }

                                    if (Momentum <= 45)
                                        Momentum++;
                                    else
                                        Momentum = 45;
                                }

                                if (Momentum > 0)
                                {
                                    if (PlayerDirecton == "Right")
                                    {
                                        if (Keyboard.GetState().IsKeyUp(Keys.D))
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Right";

                                            PlayerVelocity.X += Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                    if (PlayerDirecton == "Left")
                                    {
                                        if (Keyboard.GetState().IsKeyUp(Keys.A))
                                        {
                                            Charge = 0;
                                            Rolling = false;
                                            Globals.Boosting = false;
                                            Sprinting = true;
                                            PlayerDirecton = "Left";

                                            PlayerVelocity.X -= Momentum;
                                            Momentum -= 1.5f;
                                        }
                                    }
                                }

                                if (Globals.BoostAvailable == true && Up == false)
                                {
                                    if (Keyboard.GetState().IsKeyDown(Keys.D) && (Keyboard.GetState().IsKeyDown(Keys.LeftShift)))
                                    {
                                        Momentum = 55;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Right";

                                        PlayerVelocity.X += Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                    else if (Keyboard.GetState().IsKeyDown(Keys.A) && (Keyboard.GetState().IsKeyDown(Keys.LeftShift)))
                                    {
                                        Momentum = 55;
                                        Charge = 0;
                                        Rolling = false;
                                        Globals.Boosting = true;
                                        Sprinting = false;
                                        PlayerDirecton = "Left";

                                        PlayerVelocity.X -= Momentum;

                                        if (BoostLoop.State != SoundState.Playing)
                                        {
                                            BoostLoop.Play();
                                        }
                                    }
                                }
                                if (SpinCharge == false && Rolling == false && Grinding == false)
                                {
                                    if (PlayerVelocity.X == 0)
                                    {
                                        if (Keyboard.GetState().IsKeyDown(Keys.S))
                                        {
                                            Rolling = false;
                                            SpinCharge = true;
                                            Globals.Boosting = false;
                                            Sprinting = false;

                                            PlayerPSTN.X += 0;
                                            PlayerVelocity.X += 0;

                                            if (Charge <= 150)
                                                Charge++;
                                            else
                                                Charge = 150;

                                            if (SpinChargeLoop.State != SoundState.Playing)
                                            {
                                                SpinChargeLoop.Play();
                                            }
                                        }
                                    }

                                    if (Charge > 0)
                                    {
                                        if (Sprinting == false && Globals.Boosting == false)
                                        {
                                            if (Keyboard.GetState().IsKeyUp(Keys.S) && PlayerDirecton == "Right")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Right";

                                                PlayerVelocity.X += Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                            else if (Keyboard.GetState().IsKeyUp(Keys.S) && PlayerDirecton == "Left")
                                            {
                                                Rolling = true;
                                                Globals.Boosting = false;
                                                Sprinting = false;
                                                PlayerDirecton = "Left";

                                                PlayerVelocity.X -= Charge;
                                                Charge--;

                                                if (SpinDash.State != SoundState.Playing)
                                                {
                                                    SpinDash.Play();
                                                }
                                            }
                                        }
                                    }

                                    if (Keyboard.GetState().IsKeyDown(Keys.Space) && HasJumped == false)
                                    {
                                        Rolling = false;
                                        Globals.Boosting = false;
                                        Sprinting = false;
                                        Up = true;

                                        if (JumpForce == 30)
                                        {
                                            JumpSFX1.Play();
                                            JumpSFX2.Play();
                                        }
                                    }

                                    if (Up == true)
                                    {
                                        if (JumpForce > 0 && HasJumped == false)
                                        {
                                            PlayerPSTN.Y -= JumpForce;
                                            JumpForce--;
                                        }
                                        if (JumpForce <= 0)
                                        {
                                            HasJumped = true;
                                        }
                                        if (PlayerVelocity.Y >= 0)
                                        {
                                            HomingAttack = false;
                                        }
                                    }

                                    if (DoubleJump == false)
                                    {
                                        if (Keyboard.GetState().IsKeyDown(Keys.Space) && HasJumped == true)
                                        {
                                            DoubleJump = true;
                                            JumpSFX1.Play();
                                            HasJumped = false;
                                            JumpForce = 20;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    #endregion
                }

                #endregion
            }

            if (Globals.FinalState == true)
            {
                #region Final Boss

                if (Globals.Controller == true)
                {
                    #region Controller

                    if (Globals.Dead == false)
                    {
                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X > 0f)
                        {
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;
                            PlayerDirecton = "Right";

                            PlayerPSTN.X += 0;
                            PlayerVelocity.X += Momentum;

                            if (Momentum <= 50)
                            {
                                Momentum++;
                            }
                            if (Momentum > 50)
                            {
                                Momentum = 50;
                            }
                        }
                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X < 0f)
                        {
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;
                            PlayerDirecton = "Left";

                            PlayerPSTN.X -= 0;
                            PlayerVelocity.X -= Momentum;

                            if (Momentum <= 50)
                            {
                                Momentum++;
                            }
                            if (Momentum > 50)
                            {
                                Momentum = 50;
                            }
                        }

                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y > 0f)
                        {
                            Up = true;
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;

                            PlayerPSTN.Y -= 0;
                            PlayerVelocity.Y -= YMomentum;

                            if (YMomentum <= 30)
                            {
                                YMomentum++;
                            }
                            if (YMomentum > 30)
                            {
                                YMomentum = 30;
                            }
                        }
                        if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y < 0f)
                        {
                            Up = false;
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;

                            PlayerPSTN.Y += 0;
                            PlayerVelocity.Y += YMomentum;

                            if (YMomentum <= 30)
                            {
                                YMomentum++;
                            }
                            if (YMomentum > 30)
                            {
                                YMomentum = 30;
                            }
                        }

                        if (Globals.BoostAvailable == true)
                        {
                            if (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed && PlayerDirecton == "Right")
                            {
                                Momentum = 45;
                                Charge = 0;
                                Rolling = false;
                                Globals.Boosting = true;
                                Sprinting = false;
                                PlayerDirecton = "Right";

                                PlayerVelocity.X += Momentum;

                                if (BoostLoop.State != SoundState.Playing)
                                {
                                    BoostLoop.Play();
                                }
                            }
                            else if (GamePad.GetState(PlayerIndex.One).Buttons.X == ButtonState.Pressed && PlayerDirecton == "Left")
                            {
                                Momentum = 45;
                                Charge = 0;
                                Rolling = false;
                                Globals.Boosting = true;
                                Sprinting = false;
                                PlayerDirecton = "Left";

                                PlayerVelocity.X -= Momentum;

                                if (BoostLoop.State != SoundState.Playing)
                                {
                                    BoostLoop.Play();
                                }
                            }
                        }

                        if (Momentum > 0)
                        {
                            if (PlayerDirecton == "Right")
                            {
                                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Right";

                                    PlayerVelocity.X += Momentum;
                                    Momentum--;
                                }
                            }
                            if (PlayerDirecton == "Left")
                            {
                                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.X == 0f)
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Left";

                                    PlayerVelocity.X -= Momentum;
                                    Momentum--;
                                }
                            }
                        }
                        if (YMomentum > 0)
                        {
                            if (Up == true)
                            {
                                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y == 0f)
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;

                                    PlayerVelocity.Y -= YMomentum;
                                    YMomentum--;
                                }
                            }
                            if (Up == false)
                            {
                                if (GamePad.GetState(PlayerIndex.One).ThumbSticks.Left.Y == 0f)
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;

                                    PlayerVelocity.Y += YMomentum;
                                    YMomentum--;
                                }
                            }
                        }
                    }

                    #endregion
                }

                if (Globals.Controller == false)
                {
                    #region KBM

                    if (Globals.Dead == false)
                    {
                        if (Keyboard.GetState().IsKeyDown(Keys.D))
                        {
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;
                            PlayerDirecton = "Right";

                            PlayerPSTN.X += 0;
                            PlayerVelocity.X += Momentum;

                            if (Momentum <= 50)
                            {
                                Momentum++;
                            }
                            if (Momentum > 50)
                            {
                                Momentum = 50;
                            }
                        }
                        if (Keyboard.GetState().IsKeyDown(Keys.A))
                        {
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;
                            PlayerDirecton = "Left";

                            PlayerPSTN.X -= 0;
                            PlayerVelocity.X -= Momentum;

                            if (Momentum <= 50)
                            {
                                Momentum++;
                            }
                            if (Momentum > 50)
                            {
                                Momentum = 50;
                            }
                        }

                        if (Keyboard.GetState().IsKeyDown(Keys.W))
                        {
                            Up = true;
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;

                            PlayerPSTN.Y -= 0;
                            PlayerVelocity.Y -= YMomentum;

                            if (YMomentum <= 30)
                            {
                                YMomentum++;
                            }
                            if (YMomentum > 30)
                            {
                                YMomentum = 30;
                            }
                        }
                        if (Keyboard.GetState().IsKeyDown(Keys.S))
                        {
                            Up = false;
                            Rolling = false;
                            SpinCharge = false;
                            Globals.Boosting = false;
                            Sprinting = true;

                            PlayerPSTN.Y += 0;
                            PlayerVelocity.Y += YMomentum;

                            if (YMomentum <= 30)
                            {
                                YMomentum++;
                            }
                            if (YMomentum > 30)
                            {
                                YMomentum = 30;
                            }
                        }

                        if (Globals.BoostAvailable == true)
                        {
                            if (Keyboard.GetState().IsKeyDown(Keys.D) && (Keyboard.GetState().IsKeyDown(Keys.LeftShift)))
                            {
                                Momentum = 45;
                                Charge = 0;
                                Rolling = false;
                                Globals.Boosting = true;
                                Sprinting = false;
                                PlayerDirecton = "Right";

                                PlayerVelocity.X += Momentum;

                                if (BoostLoop.State != SoundState.Playing)
                                {
                                    BoostLoop.Play();
                                }
                            }
                            else if (Keyboard.GetState().IsKeyDown(Keys.A) && (Keyboard.GetState().IsKeyDown(Keys.LeftShift)))
                            {
                                Momentum = 45;
                                Charge = 0;
                                Rolling = false;
                                Globals.Boosting = true;
                                Sprinting = false;
                                PlayerDirecton = "Left";

                                PlayerVelocity.X -= Momentum;

                                if (BoostLoop.State != SoundState.Playing)
                                {
                                    BoostLoop.Play();
                                }
                            }
                        }

                        if (Momentum > 0)
                        {
                            if (PlayerDirecton == "Right")
                            {
                                if (Keyboard.GetState().IsKeyUp(Keys.D))
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Right";

                                    PlayerVelocity.X += Momentum;
                                    Momentum--;
                                }
                            }
                            if (PlayerDirecton == "Left")
                            {
                                if (Keyboard.GetState().IsKeyUp(Keys.A))
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;
                                    PlayerDirecton = "Left";

                                    PlayerVelocity.X -= Momentum;
                                    Momentum--;
                                }
                            }
                        }
                        if (YMomentum > 0)
                        {
                            if (Up == true)
                            {
                                if (Keyboard.GetState().IsKeyUp(Keys.W))
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;

                                    PlayerVelocity.Y -= YMomentum;
                                    YMomentum--;
                                }
                            }
                            if (Up == false)
                            {
                                if (Keyboard.GetState().IsKeyUp(Keys.S))
                                {
                                    Charge = 0;
                                    Rolling = false;
                                    Globals.Boosting = false;
                                    Sprinting = true;

                                    PlayerVelocity.Y += YMomentum;
                                    YMomentum--;
                                }
                            }
                        }
                    }

                    #endregion
                }

                #endregion
            }
            ;
        }

        #endregion
    }
}
