using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace SonicUnleashed2D
{
    public class Collectable
    {
        #region Variables

        public static List<Collectable> _collsprites;
        public Vector2 CollectPosition;
        public Vector2 CollectVelocity;

        public int EnemyTimer = 175;

        public Texture2D CollectTXTR;
        public Rectangle CollectRTGL;
        public Texture2D StaticCollectTXTR;

        public Color[] textureData;

        protected AnimationManager _animationManager;
        protected Dictionary<string, Animation> _animations;

        public Vector2 CollPos
        {
            get { return CollectPosition; }
            set
            {
                CollectPosition = value;
                _animationManager.Position = CollectPosition;
            }
        }

        public Rectangle CollRect
        {
            get { return CollectRTGL; }
            set
            {
                CollectRTGL = value;
            }
        }

        public bool Collided { get; set; }

        #endregion

        #region Methods

        public void Draw(SpriteBatch spriteBatch)
        {
            if (CollectTXTR != null)
                spriteBatch.Draw(CollectTXTR, CollectPosition, Color.White);
            else if (_animationManager != null)
                _animationManager.Draw(spriteBatch);
        }

        protected void Follow()
        {
            if (Globals.FinalState == true)
            {
                foreach (var TempPlayer in Globals._sprites)
                {
                    if (CollectPosition.X != TempPlayer.PlayerPosition.X)
                    {
                        if (CollectPosition.X < TempPlayer.PlayerPosition.X)
                        {
                            CollectPosition.X += 5;
                        }
                        if (CollectPosition.X > TempPlayer.PlayerPosition.X)
                        {
                            CollectPosition.X -= 5;
                        }
                    }
                    if (CollectPosition.Y != TempPlayer.PlayerPosition.Y)
                    {
                        if (CollectPosition.Y < TempPlayer.PlayerPosition.Y)
                        {
                            CollectPosition.Y += 5;
                        }
                        if (CollectPosition.Y > TempPlayer.PlayerPosition.Y)
                        {
                            CollectPosition.Y -= 5;
                        }
                    }

                    if ((CollectPosition.X == TempPlayer.PlayerPosition.X) && (CollectPosition.Y == TempPlayer.PlayerPosition.Y))
                    {
                        CollectPosition.X += 0;
                        CollectPosition.Y += 0;
                    }
                }
            }
        }

        public Collectable(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public Collectable(Texture2D _CollTXTR, Rectangle _CollRTGL)
        {
            textureData = new Color[220 * 300];
            CollectTXTR.GetData(textureData);
        }

        protected virtual void SetAnimations()
        {
            _animationManager.Play(_animations["RingSpin"]);
        }

        public void Update(GameTime gameTime, List<Collectable> _collsprites)
        {
            SetAnimations();
            Follow();
            CollectVelocity = Vector2.Zero;

            foreach (var sonic in Globals._sprites)
            {
                if (CollectPosition.X < sonic.PlayerPosition.X - 5000)
                {
                    CollectPosition.X = sonic.PlayerPosition.X + 5000;
                }
            }

            _animationManager.Update(gameTime);
            CollPos += CollectVelocity;
        }

        #endregion
    }
}
