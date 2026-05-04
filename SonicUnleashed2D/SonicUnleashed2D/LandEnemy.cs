using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace SonicUnleashed2D
{
    public class LandEnemy
    {
        #region Variables

        public static List<LandEnemy> _enemysprites;
        public Vector2 EnemyPosition;
        public Vector2 EnemyVelocity;

        public int EnemyTimer = 175;

        public Texture2D EnemyTXTR;
        public Rectangle EnemyRTGL;
        public Texture2D StaticEnemyTXTR;

        public float Distance;
        public float oldDistance;

        public Color[] textureData;

        protected AnimationManager _animationManager;
        protected Dictionary<string, Animation> _animations;

        public string EnemyDirection = "Right";

        public Vector2 EnemyPos
        {
            get { return EnemyPosition; }
            set
            {
                EnemyPosition = value;
                _animationManager.Position = EnemyPosition;
            }
        }

        public Rectangle EnemyRect
        {
            get { return EnemyRTGL; }
            set
            {
                EnemyRTGL = value;
            }
        }

        public bool Collided { get; set; }

        #endregion

        #region Methods

        public void Draw(SpriteBatch spriteBatch)
        {
            if (EnemyTXTR != null)
                spriteBatch.Draw(EnemyTXTR, EnemyPosition, Color.White);
            else if (_animationManager != null)
                _animationManager.Draw(spriteBatch);
        }

        public LandEnemy(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public LandEnemy(Texture2D _EnemyTXTR, Rectangle _EnemyRTGL, float NewDistance)
        {
            EnemyTXTR = _EnemyTXTR;
            Distance = NewDistance;
            oldDistance = Distance;
            textureData = new Color[220 * 300];
            EnemyTXTR.GetData(textureData);
        }

        protected virtual void SetAnimations()
        {
            if (EnemyVelocity.X == 0)
            {
                if (EnemyDirection == "Right")
                {
                    _animationManager.Play(_animations["EggPawnIdleRight"]);
                }
                if (EnemyDirection == "Left")
                {
                    _animationManager.Play(_animations["EggPawnIdleLeft"]);
                }
            }
            if (EnemyVelocity.X < 0)
            {
                _animationManager.Play(_animations["EggPawnLeft"]);
            }
            else if (EnemyVelocity.X > 0)
            {
                _animationManager.Play(_animations["EggPawnRight"]);
            }
        }

        public void Update(GameTime gameTime, List<LandEnemy> _enemysprites)
        {
            SetAnimations();
            EnemyVelocity = Vector2.Zero;
            EnemyDirection = "Left";

            _animationManager.Update(gameTime);
            EnemyPos += EnemyVelocity;

            foreach (var sonic in Globals._sprites)
            {
                if (EnemyPosition.X <= sonic.PlayerPosition.X + 700 && sonic.Damaged == false)
                {
                    EnemyPosition.X -= 4;
                    EnemyVelocity.X -= 1;
                    EnemyDirection = "Left";
                }
                if (EnemyPosition.X < sonic.PlayerPosition.X - 6000)
                {
                    EnemyPosition.X = sonic.PlayerPosition.X + 6000;
                }
            }
        }

        #endregion
    }
}
