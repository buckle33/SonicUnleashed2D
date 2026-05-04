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
    public abstract class State
    {
        #region Variables

        protected ContentManager _content;
        protected GraphicsDevice _graphicsDevice;
        protected Game1 _game;

        public MouseState _currentMouse;
        public MouseState _previousMouse;

        public Rectangle recticleRTGL, BossRect, BoostMeterRect, EggDragoonRect, fireballRect, drillRect, PlatformRect, LevelSelectRTGL;

        public Vector2 rankPos, BoostMeterPosition, BossPos, EggDragoonPos, GameOverPos, LevelSelectPos, buttonSelection;

        public Texture2D BossHealth, credits, Ready, Go, GreenbuttonTexture, RedbuttonTexture, MainMenuBackground, Logo, ResultsHUD,
        SonicGood, SonicBad, SonicNeutral, SuperSonicReaction, reticleTXTR, DarkGaia, PerfectDarkGaia, Rank, Time, ScoreHUD, BoostGague, BoostMeter,
        background, BossMeter, DarkGaiaScreen, WorldMap, EggDragoon, fireballTXTR, drillTXTR, Paused, BoostParticle, BoostParticle2, PLatformTXTR, gameOver, LevelSelectTXTR, buttonSelectionTXTR;

        public Texture2D ApotosFlag, Mazuriflag, ChunNanFlag, HolaksaFlag, SpagoniaFlag, AdabatFlag, EmpireCityFlag, EggmanlandFlag, ShamarFlag, DarkGaiaFlag;

        public SpriteFont buttonFont;
        public string TimerText, RingText, ScoreText, RingCount, ResultTimeText;

        public bool WhichRoar = true, Results, ActiveGame, Bossstate = false, InputOK = true;

        public int BGwidth = 7680, SpawnObj = 0, CountDownSoundEffect = 1000, totalRings = 0, initialScore = 0, InitialRings = 0, ReadyTimer, GoTimer, WhichState = 0, whichButton = 1;
        public float SpawnTime = 600, RandomSpawn, elapsedSeconds, TimeScore;

        public SoundEffect jumpsfx1, jumpsfx2, boostsfx1, RingSFX, gosfx,
        spindash, boostattack, homingdash, feelinggood, damage, supersonicAura, death, spinfx, enemygoboom, DarkGaiaRoar1, DarkGaiaRoar2,
        buttonPressed, RainbowRingSFX, DashPanelSFX, ringdrop, finalbossdamage, bigfinish, resultsgood, resultsbad, boulderexplosion, superSonicTaunt, DarkGaiaRoar3, reticleSFX, GaiaSpear, Eg01, Eg02, Eg03, Eg04, Eg05, Eg06, EgT,
        EgL, SimmerDown, burnSFX, drillSFX, SpringSFX, RailAttach, RailGrind, ChaserMusic, ChaserRes, GameOver, GoalRing, GoalRingAmbience;
        public SoundEffectInstance boostsfxloop, herewegoloop, spindashloop, boostattackloop,
        homingdashloop, feelinggoodloop, damagedloop, songloop, superSonicAuraLoop, deathloop, spinchargeloop, darkgaiaroar1loop, darkgaiaroar2loop, RainbowRingSFXLoop, DashPanelSFXLoop, explosionloop, ringdroploop,
        finalbossdamageloop, boulderexplosionloop, superSonicTauntLoop, darkgaiaroar3loop, reticleSFXLoop, EgL01, EgL02, EgL03, EgL04, EgL05, EgL06, EgTL, EgLL, SimmerDownLoop, burnloop, drillloop, springLoop,
        RailAttachLoop, RailGrindLoop, ChaserMusicLoop, ChaserResLoop, GameOverLoop, GoalRingLoop, GoalRingAmbienceLoop;

        public SoundEffect windmillisle, savannahcitadel, rooftoprun, dragonroad, aridsands, cooledge, skyscraperscamper, junglejoyride, bosstheme, bosstheme2, MainTheme, MainThemeBad, EndlessPossibility, SuperSonicTheme,
        VsEggDragoon, TestStateMusic;
        public SoundEffectInstance windmillisleloop, savannahcitadelloop, rooftoprunloop, dragonroadloop, aridsandsloop, cooledgeloop, skyscraperscamperloop, junglejoyrideloop, bossthemeloop, bossthemeloop2,
        MainLoop, MainThemeBadLoop, EndlessPossibiltyLoop, SuperSonicThemeLoop, VsEggDragoonLoop, TestStateLoop;

        public SoundEffect WIHUB, SSHUB, RRHUB, DRHUB, CEHUB, ASHUB, JJHUB, SKSHUB;
        public SoundEffectInstance WIHUBL, SSHUBL, RRHUBL, DRHUBL, CEHUBL, ASHUBL, JJHUBL, SKSHUBL;

        #endregion

        #region Methods
        public abstract void Draw(GameTime gameTime, SpriteBatch spriteBatch);

        public abstract void PostUpdate(GameTime gameTime);

        public State(Game1 game, GraphicsDevice graphicsDevice, ContentManager content)
        {
            #region GameAssets

            _game = game;
            _graphicsDevice = graphicsDevice;
            _content = content;

            #endregion

            #region AnimatedObjects

            Globals._ranksprites = new List<Rank>()
            {
                new Rank(new Dictionary<string, Animation>()
                {
                {"SS Rank", new Animation(content.Load<Texture2D>("SSRank"), 1) },
                {"S Rank", new Animation(content.Load<Texture2D>("SRank"), 1) },
                {"A Rank", new Animation(content.Load<Texture2D>("ARank"), 1) },
                {"B Rank", new Animation(content.Load<Texture2D>("BRank"), 1) },
                {"C Rank", new Animation(content.Load<Texture2D>("CRank"), 1) },
                {"D Rank", new Animation(content.Load<Texture2D>("DRank"), 1) },
                {"E Rank", new Animation(content.Load<Texture2D>("ERank"), 1) }
                })
                {
                    RankPosition = new Vector2(1800, 950),
                }
            };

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
                   PlayerPosition =  new Vector2 (200,1120),
                }
            };

            Globals._chaseremysprites = new List<ChaserEnemy>()
            {
                new ChaserEnemy(new Dictionary<string, Animation>()
                {
                {"ChaserRight", new Animation(content.Load<Texture2D>("Chaser01"), 4) },
                })
                {
                    EnemyPos = new Vector2 (-10000, 1100),
                }
            };

            Globals._enemysprites = new List<LandEnemy>()
            {
                new LandEnemy(new Dictionary<string, Animation>()
                {
                    {"EggPawnLeft", new Animation(content.Load<Texture2D>("EggPawn02"), 10) },
                    {"EggPawnRight", new Animation(content.Load<Texture2D>("EggPawn01"), 10) },
                    {"EggPawnIdleRight", new Animation(content.Load<Texture2D>("EggPawnIdle01"), 1) },
                    {"EggPawnIdleLeft", new Animation(content.Load<Texture2D>("EggPawnIdle02"), 1) }
                })
                {
                    EnemyPos = new Vector2 (3000, 1120),
                },
                new LandEnemy(new Dictionary<string, Animation>()
                {
                    {"EggPawnLeft", new Animation(content.Load<Texture2D>("EggPawn02"), 10) },
                    {"EggPawnRight", new Animation(content.Load<Texture2D>("EggPawn01"), 10) },
                    {"EggPawnIdleRight", new Animation(content.Load<Texture2D>("EggPawnIdle01"), 1) },
                    {"EggPawnIdleLeft", new Animation(content.Load<Texture2D>("EggPawnIdle02"), 1) }
                })
                {
                    EnemyPos = new Vector2 (3400, 1120),
                },
                new LandEnemy(new Dictionary<string, Animation>()
                {
                    {"EggPawnLeft", new Animation(content.Load<Texture2D>("EggPawn02"), 10) },
                    {"EggPawnRight", new Animation(content.Load<Texture2D>("EggPawn01"), 10) },
                    {"EggPawnIdleRight", new Animation(content.Load<Texture2D>("EggPawnIdle01"), 1) },
                    {"EggPawnIdleLeft", new Animation(content.Load<Texture2D>("EggPawnIdle02"), 1) }
                })
                {
                    EnemyPos = new Vector2 (3800, 1120),
                },
            };

            Globals._flyenemysprites = new List<FlyEnemy>()
            {
                new FlyEnemy(new Dictionary<string, Animation>()
                {
                    { "FlyingEnemyCycle", new Animation(content.Load<Texture2D>("BatEnemy"), 10) }
                })
                {
                    EnemyPos = new Vector2 (1000, 850),
                }
            };

            Globals._collsprites = new List<Collectable>()
                {
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (400, 1080),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (500, 1080),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (600, 1080),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (700, 1080),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (800, 1080),
                },

                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (3500, 550),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (3600, 550),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (3700, 550),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (3800, 550),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (3900, 550),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (4000, 550),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (4100, 550),
                },
                new Collectable(new Dictionary<string, Animation>()
                {
                    {"RingSpin", new Animation(content.Load<Texture2D>("RingSpriteSheet"), 10) }
                })
                {
                    CollectPosition = new Vector2 (4200, 550),
                }
            };

            Globals._dashringsprites = new List<DashRing>()
            {
                new DashRing(new Dictionary<string, Animation>()
                {
                    {"RainbowRing", new Animation(content.Load<Texture2D>("Rainbowring"), 10) }
                })
                {
                    DashPos = new Vector2 (2000, 550),
                },
                new DashRing(new Dictionary<string, Animation>()
                {
                    {"RainbowRing", new Animation(content.Load<Texture2D>("Rainbowring"), 10) }
                })
                {
                    DashPos = new Vector2 (2120, 550),
                },
                new DashRing(new Dictionary<string, Animation>()
                {
                    {"RainbowRing", new Animation(content.Load<Texture2D>("Rainbowring"), 10) }
                })
                {
                    DashPos = new Vector2 (2240, 550),
                }
            };

            Globals._dashpanelsprites = new List<DashPanel>()
            {
                new DashPanel(new Dictionary<string, Animation>()
                {
                    {"DashPanel", new Animation(content.Load<Texture2D>("DashPanel"), 1) }
                })
                {
                    DashPos = new Vector2 (6000, 1143),
                }
            };

            Globals._railsprites = new List<GrindRail>()
            {
                new GrindRail(new Dictionary<string, Animation>()
                {
                    {"GrindRail", new Animation(content.Load<Texture2D>("GrindRail"), 1) },
                    {"MazuriGrindRail", new Animation(content.Load<Texture2D>("MazuriRail"), 1) },
                    {"EmpireCityGrindRail", new Animation(content.Load<Texture2D>("EmpireCityRail"), 1) },
                    {"AdabatGrindRail", new Animation(content.Load<Texture2D>("AdabatRail"), 1) },
                    {"ShamarGrindRail", new Animation(content.Load<Texture2D>("ShamarRail"), 1) }
                })
                {
                    RailPos = new Vector2 (3300, 700),
                }
            };

            Globals._goalringsprites = new List<GoalRing>()
            {
                new GoalRing(new Dictionary<string, Animation>()
                {
                    {"GoalRing", new Animation(content.Load<Texture2D>("GoalRing"), 8) },
                })
                {
                    CollectPosition = new Vector2 (5000, 800),
                }
            };

            Globals._springsprites = new List<Spring>()
            {
                new Spring(new Dictionary<string, Animation>()
                {
                    {"SpringIdle", new Animation(content.Load<Texture2D>("SpringIdle"), 1) },
                    {"SpringBounce", new Animation(content.Load<Texture2D>("SpringBounce"), 10) },
                })
                {
                    SpringPos = new Vector2 (1200, 1100),
                }
            };

            #endregion

            #region Vectors

            BoostMeterPosition = new Vector2(235, 990);
            BossPos = new Vector2(1313, 55);
            EggDragoonPos = new Vector2(1000, 250);
            GameOverPos = new Vector2(740, 1200);
            LevelSelectPos = new Vector2(910, 850);
            buttonSelection = new Vector2(785, 600);

            #endregion

            #region Textures

            MainMenuBackground = content.Load<Texture2D>("LevelSelect");
            Logo = content.Load<Texture2D>("Logo");
            Ready = content.Load<Texture2D>("Ready");
            Go = content.Load<Texture2D>("ReadyGo");
            SonicGood = content.Load<Texture2D>("ResultsScreenReactionGood");
            SonicBad = content.Load<Texture2D>("ResultsScreenReactionBad");
            SonicNeutral = content.Load<Texture2D>("ResultsScreenReactionOkay");
            SuperSonicReaction = content.Load<Texture2D>("SuperSonicReaction");
            GreenbuttonTexture = content.Load<Texture2D>("GreenButtonNEW");
            RedbuttonTexture = content.Load<Texture2D>("RedButtonNEW");
            Time = content.Load<Texture2D>("Time");
            ScoreHUD = content.Load<Texture2D>("Score");
            BoostGague = content.Load<Texture2D>("RingEnergy");
            DarkGaia = content.Load<Texture2D>("DarkGaia");
            PerfectDarkGaia = content.Load<Texture2D>("PerfectDarkGaia");
            BossMeter = content.Load<Texture2D>("BossMeterBar");
            BossHealth = content.Load<Texture2D>("BossMeter");
            ResultsHUD = content.Load<Texture2D>("ResultsScreen");
            reticleTXTR = content.Load<Texture2D>("HomingReticle");
            BoostMeter = content.Load<Texture2D>("BoostGague");
            WorldMap = content.Load<Texture2D>("WorldMap");
            EggDragoon = content.Load<Texture2D>("EggDragoon");
            Paused = content.Load<Texture2D>("PauseScreen");
            BoostParticle = content.Load<Texture2D>("BoostParticle01");
            BoostParticle2 = content.Load<Texture2D>("BoostParticle02");
            PLatformTXTR = content.Load<Texture2D>("Tile1");
            gameOver = content.Load<Texture2D>("GameOverSS");
            LevelSelectTXTR = content.Load<Texture2D>("LevelPoint");
            buttonSelectionTXTR = content.Load<Texture2D>("ButtonSelection");

            ApotosFlag = content.Load<Texture2D>("ApotosFlag");
            Mazuriflag = content.Load<Texture2D>("MazuriFlag");
            SpagoniaFlag = content.Load<Texture2D>("SpagoniaFlag");
            ChunNanFlag = content.Load<Texture2D>("ChuNanFlag");
            HolaksaFlag = content.Load<Texture2D>("HolaskaFlag");
            ShamarFlag = content.Load<Texture2D>("ShamarFlag");
            EmpireCityFlag = content.Load<Texture2D>("EmpireCityFlag");
            AdabatFlag = content.Load<Texture2D>("AdabatFlag");
            EggmanlandFlag = content.Load<Texture2D>("EggmanlandFlag");
            DarkGaiaFlag = content.Load<Texture2D>("DarkGaiaFlag");

            #endregion

            #region Rectangles

            recticleRTGL = new Rectangle(1930, -100, reticleTXTR.Width, reticleTXTR.Height);
            BoostMeterRect = new Rectangle(0, 0, BoostMeter.Width, BoostMeter.Height);
            BossRect = new Rectangle(0, 0, 276, 32);
            LevelSelectRTGL = new Rectangle((int)LevelSelectPos.X, (int)LevelSelectPos.Y, LevelSelectTXTR.Width, LevelSelectTXTR.Height);
            PlatformRect = new Rectangle(1000, 1050, 200, 200);

            #endregion

            #region HUD

            buttonFont = content.Load<SpriteFont>("MainFont");

            ScoreText = initialScore.ToString();
            RingText = InitialRings.ToString();

            #endregion

            #region SoundEffects

            jumpsfx1 = content.Load<SoundEffect>("Jump");
            boostsfx1 = content.Load<SoundEffect>("Boost");
            spinfx = content.Load<SoundEffect>("SpinCharge");
            spindash = content.Load<SoundEffect>("SpinDash");
            homingdash = content.Load<SoundEffect>("HomingDash");
            supersonicAura = content.Load<SoundEffect>("SuperSonicAura");
            RingSFX = content.Load<SoundEffect>("RingPickup");
            DarkGaiaRoar1 = content.Load<SoundEffect>("DarkGaiaRoar01");
            DarkGaiaRoar2 = content.Load<SoundEffect>("DarkGaiaRoar02");
            DarkGaiaRoar3 = content.Load<SoundEffect>("DarkGaiaRoar03");
            buttonPressed = content.Load<SoundEffect>("ButtonPress");
            enemygoboom = content.Load<SoundEffect>("EnemyExplosion");
            jumpsfx2 = content.Load<SoundEffect>("Attack02");
            gosfx = content.Load<SoundEffect>("HereWeGo");
            boostattack = content.Load<SoundEffect>("Woo");
            feelinggood = content.Load<SoundEffect>("FeelingGood");
            damage = content.Load<SoundEffect>("Death01");
            death = content.Load<SoundEffect>("Death02");
            finalbossdamage = content.Load<SoundEffect>("Death03");
            bigfinish = content.Load<SoundEffect>("BigFinish");
            DashPanelSFX = content.Load<SoundEffect>("BoostPad");
            RainbowRingSFX = content.Load<SoundEffect>("RainbowRingSFX");
            ringdrop = content.Load<SoundEffect>("RingDrop");
            resultsgood = content.Load<SoundEffect>("ResultScreenGood");
            resultsbad = content.Load<SoundEffect>("ResultScreenBad");
            boulderexplosion = content.Load<SoundEffect>("BoulderExplosion");
            superSonicTaunt = content.Load<SoundEffect>("SuperSonicTaunt");
            reticleSFX = content.Load<SoundEffect>("Reticle");
            GaiaSpear = content.Load<SoundEffect>("GaiaSpearSFX");
            EgT = content.Load<SoundEffect>("EggmanTaunt");
            SimmerDown = content.Load<SoundEffect>("GeezEggman");
            Eg01 = content.Load<SoundEffect>("EggmanGrunt01");
            Eg02 = content.Load<SoundEffect>("EggmanGrunt02");
            Eg03 = content.Load<SoundEffect>("EggmanGrunt03");
            Eg04 = content.Load<SoundEffect>("EggmanGrunt04");
            Eg05 = content.Load<SoundEffect>("EggmanGrunt05");
            Eg06 = content.Load<SoundEffect>("EggmanGrunt06");
            EgL = content.Load<SoundEffect>("EggmanLaugh");
            burnSFX = content.Load<SoundEffect>("BurnSFX");
            drillSFX = content.Load<SoundEffect>("DrillSFX");
            SpringSFX = content.Load<SoundEffect>("Spring");
            RailAttach = content.Load<SoundEffect>("GrindAttach");
            RailGrind = content.Load<SoundEffect>("GrindingLoop");
            ChaserMusic = content.Load<SoundEffect>("ChaserMusic");
            ChaserRes = content.Load<SoundEffect>("ChaserResolution");
            GameOver = content.Load<SoundEffect>("GameOver");
            GoalRing = content.Load<SoundEffect>("GoalRingCollect");
            GoalRingAmbience = content.Load<SoundEffect>("GoalRingContinuous");

            boostsfxloop = boostsfx1.CreateInstance();
            herewegoloop = gosfx.CreateInstance();
            spindashloop = spindash.CreateInstance();
            boostattackloop = boostattack.CreateInstance();
            homingdashloop = homingdash.CreateInstance();
            feelinggoodloop = feelinggood.CreateInstance();
            damagedloop = damage.CreateInstance();
            superSonicAuraLoop = supersonicAura.CreateInstance();
            deathloop = death.CreateInstance();
            spinchargeloop = spinfx.CreateInstance();
            DashPanelSFXLoop = DashPanelSFX.CreateInstance();
            RainbowRingSFXLoop = RainbowRingSFX.CreateInstance();
            explosionloop = enemygoboom.CreateInstance();
            ringdroploop = ringdrop.CreateInstance();
            finalbossdamageloop = finalbossdamage.CreateInstance();
            boulderexplosionloop = boulderexplosion.CreateInstance();
            darkgaiaroar3loop = DarkGaiaRoar3.CreateInstance();
            superSonicTauntLoop = superSonicTaunt.CreateInstance();
            reticleSFXLoop = reticleSFX.CreateInstance();
            SimmerDownLoop = SimmerDown.CreateInstance();
            EgL01 = Eg01.CreateInstance();
            EgL02 = Eg02.CreateInstance();
            EgL03 = Eg03.CreateInstance();
            EgL04 = Eg04.CreateInstance();
            EgL05 = Eg05.CreateInstance();
            EgL06 = Eg06.CreateInstance();
            EgLL = EgL.CreateInstance();
            EgTL = EgT.CreateInstance();
            burnloop = burnSFX.CreateInstance();
            drillloop = drillSFX.CreateInstance();
            springLoop = SpringSFX.CreateInstance();
            RailAttachLoop = RailAttach.CreateInstance();
            RailGrindLoop = RailGrind.CreateInstance();
            ChaserMusicLoop = ChaserMusic.CreateInstance();
            ChaserResLoop = ChaserRes.CreateInstance();
            GameOverLoop = GameOver.CreateInstance();
            GoalRingLoop = GoalRing.CreateInstance();
            GoalRingAmbienceLoop = GoalRingAmbience.CreateInstance();

            #endregion

            #region Songs

            windmillisle = content.Load<SoundEffect>("WindmillIsle");
            savannahcitadel = content.Load<SoundEffect>("SavannahCitadel");
            dragonroad = content.Load<SoundEffect>("DragonRoad");
            rooftoprun = content.Load<SoundEffect>("RooftopRun");
            cooledge = content.Load<SoundEffect>("CoolEdge");
            aridsands = content.Load<SoundEffect>("Aridsands");
            skyscraperscamper = content.Load<SoundEffect>("SkyscraperScamper");
            junglejoyride = content.Load<SoundEffect>("JungleJoyride");
            bosstheme = content.Load<SoundEffect>("DarkGaiaPhase01");
            bosstheme2 = content.Load<SoundEffect>("DarkGaiaPhase02");
            MainTheme = content.Load<SoundEffect>("MainTheme");
            EndlessPossibility = content.Load<SoundEffect>("EndlessPossibility");
            MainThemeBad = content.Load<SoundEffect>("ERankMainTheme");
            SuperSonicTheme = content.Load<SoundEffect>("SuperSonicTheme");
            VsEggDragoon = content.Load<SoundEffect>("VsEggDragoon");
            TestStateMusic = content.Load<SoundEffect>("WhiteSpace");

            WIHUB = content.Load<SoundEffect>("WIHub");
            SSHUB = content.Load<SoundEffect>("SSHub");
            RRHUB = content.Load<SoundEffect>("RRHub");
            DRHUB = content.Load<SoundEffect>("DRHub");
            CEHUB = content.Load<SoundEffect>("CEHub");
            ASHUB = content.Load<SoundEffect>("ASHub");
            JJHUB = content.Load<SoundEffect>("JJHub");
            SKSHUB = content.Load<SoundEffect>("SKSHub");

            windmillisleloop = windmillisle.CreateInstance();
            savannahcitadelloop = savannahcitadel.CreateInstance();
            dragonroadloop = dragonroad.CreateInstance();
            rooftoprunloop = rooftoprun.CreateInstance();
            cooledgeloop = cooledge.CreateInstance();
            aridsandsloop = aridsands.CreateInstance();
            skyscraperscamperloop = skyscraperscamper.CreateInstance();
            junglejoyrideloop = junglejoyride.CreateInstance();
            bossthemeloop = bosstheme.CreateInstance();
            bossthemeloop2 = bosstheme2.CreateInstance();
            MainLoop = MainTheme.CreateInstance();
            MainThemeBadLoop = MainThemeBad.CreateInstance();
            EndlessPossibiltyLoop = EndlessPossibility.CreateInstance();
            SuperSonicThemeLoop = SuperSonicTheme.CreateInstance();
            VsEggDragoonLoop = VsEggDragoon.CreateInstance();
            TestStateLoop = TestStateMusic.CreateInstance();

            WIHUBL = WIHUB.CreateInstance();
            SSHUBL = SSHUB.CreateInstance();
            RRHUBL = RRHUB.CreateInstance();
            DRHUBL = DRHUB.CreateInstance();
            CEHUBL = CEHUB.CreateInstance();
            ASHUBL = ASHUB.CreateInstance();
            JJHUBL = JJHUB.CreateInstance();
            SKSHUBL = SKSHUB.CreateInstance();

            #endregion
        }

        public abstract void Update(GameTime gameTime, SpriteBatch spritebatch);

        #endregion
    }
}