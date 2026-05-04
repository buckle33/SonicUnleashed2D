using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace SonicUnleashed2D
{
    public class Spring
    {
        #region Variables

        public static List<Spring> _springSprites;
        public Vector2 SpringPosition;
        public Vector2 SpringVelocity;

        public Texture2D SpringTXTR;
        public Rectangle SpringRTGL;
        public Texture2D StaticSpringTXTR;

        public Color[] textureData;

        protected AnimationManager _animationManager;
        protected Dictionary<string, Animation> _animations;

        public Vector2 SpringPos
        {
            get { return SpringPosition; }
            set
            {
                SpringPosition = value;
                _animationManager.Position = SpringPosition;
            }
        }

        public Rectangle SpringRect
        {
            get { return SpringRTGL; }
            set
            {
                SpringRTGL = value;
            }
        }

        public bool Collided;

        #endregion

        #region Methods

        public void Draw(SpriteBatch spriteBatch)
        {
            if (SpringTXTR != null)
                spriteBatch.Draw(SpringTXTR, SpringPosition, Color.White);
            else if (_animationManager != null)
                _animationManager.Draw(spriteBatch);
        }

        public Spring(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public Spring(Texture2D _SpringTXTR, Rectangle _SpringRTGL)
        {
            SpringTXTR = _SpringTXTR;
            textureData = new Color[220 * 300];
            SpringTXTR.GetData(textureData);
        }

        protected virtual void SetAnimations()
        {
            if (Collided == true)
            {
                _animationManager.Play(_animations["SpringBounce"]);
            }
            else if (Collided == false)
            {
                _animationManager.Play(_animations["SpringIdle"]);
            }
        }

        public void Update(GameTime gameTime, List<Spring> _springsprites)
        {
            SetAnimations();
            SpringVelocity = Vector2.Zero;

            foreach (var sonic in Globals._sprites)
            {
                if (SpringPosition.X < sonic.PlayerPosition.X - 5000)
                {
                    SpringPosition.X = sonic.PlayerPosition.X + 5000;
                }
            }

            _animationManager.Update(gameTime);
            SpringPos += SpringVelocity;
        }

        #endregion
    }
}
