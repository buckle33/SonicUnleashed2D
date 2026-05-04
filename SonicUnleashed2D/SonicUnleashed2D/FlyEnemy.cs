using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonicUnleashed2D
{
    public class FlyEnemy
    {
        #region Variables

        public static List<FlyEnemy> _enemysprites;
        public Vector2 EnemyPosition;
        public Vector2 EnemyVelocity;

        public int EnemyTimer = 250;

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
        public FlyEnemy(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }
        public FlyEnemy(Texture2D _EnemyTXTR, Rectangle _EnemyRTGL, float NewDistance)
        {
            EnemyTXTR = _EnemyTXTR;
            EnemyRTGL = _EnemyRTGL;
            Distance = NewDistance;
            oldDistance = Distance;
            textureData = new Color[EnemyTXTR.Width * EnemyTXTR.Height];
            EnemyTXTR.GetData(textureData);
        }

        protected virtual void SetAnimations()
        {
            if (EnemyVelocity.X < 0)
            {
                _animationManager.Play(_animations["FlyingEnemyCycle"]);
            }
            else if (EnemyVelocity.X > 0)
            {
                _animationManager.Play(_animations["FlyingEnemyCycle"]);
            }
        }
        public void Update(GameTime gameTime, List<FlyEnemy> _flyenemysprites)
        {
            SetAnimations();

            _animationManager.Update(gameTime);
            EnemyPos += EnemyVelocity;

            if (EnemyDirection == "Right")
            {
                EnemyPosition.X = EnemyPos.X + 5;
                EnemyVelocity.X = 1;
                EnemyTimer = EnemyTimer - 1;
            }
            else if (EnemyDirection == "Left")
            {
                EnemyPosition.X = EnemyPos.X - 5;
                EnemyVelocity.X = -1;
                EnemyTimer = EnemyTimer + 1;
            }

            if (EnemyTimer == 0)
            {
                EnemyDirection = "Left";
            }
            else if (EnemyTimer == 250)
            {
                EnemyDirection = "Right";
            }

            foreach (var sonic in Globals._sprites)
            {
                if (EnemyPosition.X < sonic.PlayerPosition.X - 6000)
                {
                    EnemyPosition.X = sonic.PlayerPosition.X + 6000;
                }
            }
        }

        #endregion
    }
}
