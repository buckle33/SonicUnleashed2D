using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonicUnleashed2D
{
    public class ChaserEnemy
    {
        #region Variables

        public static List<ChaserEnemy> _enemysprites;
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

        public ChaserEnemy(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public ChaserEnemy(Texture2D _EnemyTXTR, Rectangle _EnemyRTGL, float NewDistance)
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
            _animationManager.Play(_animations["ChaserRight"]);
        }

        public void Update(GameTime gameTime, List<ChaserEnemy> _chaseremysprites)
        {
            SetAnimations();
            EnemyVelocity = Vector2.Zero;

            _animationManager.Update(gameTime);
            EnemyPos += EnemyVelocity;

            foreach (var sonic in Globals._sprites)
            {
                if (EnemyPosition.X > sonic.PlayerPosition.X + 10000)
                {
                    EnemyPosition.X = sonic.PlayerPosition.X - 10000;
                    EnemyDirection = "Right";
                }
            }

            EnemyPosition.X += 45;
        }

        #endregion
    }
}
