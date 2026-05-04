using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace SonicUnleashed2D
{
    public class GoalRing
    {
        #region Variables

        public static List<GoalRing> _goalringsprites;
        public Vector2 CollectPosition;
        public Vector2 CollectVelocity;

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

        public GoalRing(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public GoalRing(Texture2D _CollTXTR, Rectangle _CollRTGL)
        {
            textureData = new Color[220 * 300];
            CollectTXTR.GetData(textureData);
        }

        protected virtual void SetAnimations()
        {
            _animationManager.Play(_animations["GoalRing"]);
        }

        public void Update(GameTime gameTime, List<GoalRing> _goalringsprites, SoundEffectInstance GoalRingLoop, SoundEffectInstance GoalRingAmbience)
        {
            SetAnimations();
            CollectVelocity = Vector2.Zero;

            foreach (var sonic in Globals._sprites)
            {
                if (CollectPosition.X < sonic.PlayerPosition.X + 500)
                {
                    GoalRingAmbience.Play();
                }
            }

            _animationManager.Update(gameTime);
            CollPos += CollectVelocity;
        }

        #endregion
    }
}
