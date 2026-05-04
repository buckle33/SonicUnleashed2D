using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class ResultState : State
    {
        #region Variables

        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;

        public bool changedState = false;

        private List<Component> _components;

        #endregion

        public ResultState(Game1 game, GraphicsDevice graphicsDevice, ContentManager content) : base(game, graphicsDevice, content)
        {
            #region Assets

            RingCount = Globals.RingCount.ToString();
            ScoreText = (Globals.score + (int)Globals.TimeScore).ToString();
            TimerText = TimeSpan.FromSeconds(elapsedSeconds).ToString(@"mm\:ss\.ff");

            ResultTimeText = ((int)Globals.TimeScore).ToString();

            buttonSelection = new Vector2(1550, 30);

            Globals.Dead = false;

            spriteBatch = new SpriteBatch(graphicsDevice);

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
                    RankPosition = new Vector2(400, 900),
                    RankRectangle = new Rectangle()
                }
            };

            #endregion

            #region Buttons

            var backGameButton = new Button(RedbuttonTexture, buttonFont)
            {
                Position = new Vector2(1550, 30),
                rectangle = new Rectangle(1550, 30, 350, 50),
                Text = "Go Back",
            };

            backGameButton.Click += backGameButton_Click;

            _components = new List<Component>()
            {
                backGameButton,
            };

            #endregion


            if (Globals.score < 10000)
                resultsbad.Play();
            if (Globals.score >= 10000)
                resultsgood.Play();
        }

        #region ButtonFunctions

        private void backGameButton_Click(object sender, EventArgs e)
        {
            if (Globals.FinalState == false)
            {
                _game.changeState(new MenuState(_game, _graphicsDevice, _content));
                changedState = true;
                buttonPressed.Play();
            }
            if (Globals.FinalState == true)
            {
                _game.changeState(new Credits(_game, _graphicsDevice, _content));
                changedState = true;
                buttonPressed.Play();
            }
        }

        #endregion

        public override void Draw(GameTime gameTime, SpriteBatch spriteBatch)
        {
            #region MainGame

            spriteBatch.Begin();

            spriteBatch.Draw(MainMenuBackground, new Rectangle(0, 0, 1920, 1080), Color.White);

            if (Globals.FinalState == false)
            {
                if (Globals.score < 30000 && Globals.SuperSonic == false)
                    spriteBatch.Draw(SonicBad, new Rectangle(200, 200, 660, 660), Color.White);
                else if (Globals.score >= 30000 && Globals.score < 60000 && Globals.SuperSonic == false)
                    spriteBatch.Draw(SonicNeutral, new Rectangle(200, 200, 550, 698), Color.White);
                else if (Globals.score >= 60000 && Globals.SuperSonic == false)
                    spriteBatch.Draw(SonicGood, new Rectangle(200, 200, 491, 698), Color.White);
            }

            if (Globals.FinalState == true || Globals.SuperSonic == true)
                spriteBatch.Draw(SuperSonicReaction, new Rectangle(200, 200, 491, 698), Color.White);

            spriteBatch.Draw(ResultsHUD, new Rectangle(0, 0, 1920, 1080), Color.White);

            spriteBatch.DrawString(buttonFont, RingCount, new Vector2(1500, 490),
            Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(buttonFont, ResultTimeText, new Vector2(1500, 360),
            Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);
            spriteBatch.DrawString(buttonFont, ScoreText, new Vector2(1270, 940),
            Color.White, 0f, Vector2.Zero, 3f, SpriteEffects.None, 0f);

            foreach (var sprite in Globals._ranksprites)
                sprite.Draw(spriteBatch);

            foreach (var component in _components)
                component.Draw(gameTime, spriteBatch);

            if (Globals.Controller == true)
            {
                spriteBatch.Draw(buttonSelectionTXTR, new Rectangle((int)buttonSelection.X, (int)buttonSelection.Y, 350, 50), Color.White);
            }

            spriteBatch.End();

            #endregion
        }

        public override void PostUpdate(GameTime gameTime)
        {

        }

        public override void Update(GameTime gameTime, SpriteBatch spriteBatch)
        {
            elapsedSeconds += (float)gameTime.ElapsedGameTime.TotalSeconds;

            foreach (var sprite in Globals._ranksprites)
                sprite.Update(gameTime, Globals._ranksprites);

            foreach (var component in _components)
                component.Update(gameTime);

            if (Globals.Controller == true)
            {
                if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed)
                {
                    if (Globals.FinalState == false)
                    {
                        _game.changeState(new MenuState(_game, _graphicsDevice, _content));
                        changedState = true;
                        buttonPressed.Play();
                    }
                    if (Globals.FinalState == true)
                    {
                        _game.changeState(new Credits(_game, _graphicsDevice, _content));
                        changedState = true;
                        buttonPressed.Play();
                    }
                }
            }

            #region Soundtrack

            if (Globals.score < 10000)
            {
                if (MainThemeBadLoop.State != SoundState.Playing)
                {
                    MainThemeBadLoop.Play();
                }
            }
            else if (Globals.score >= 10000)
            {
                if (MainLoop.State != SoundState.Playing)
                {
                    MainLoop.Play();
                }
            }

            if (changedState == true)
            {
                MainLoop.Stop();
                MainThemeBadLoop.Stop();
            }

            #endregion
        }
    }
}
