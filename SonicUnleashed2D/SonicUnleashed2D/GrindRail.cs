using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace SonicUnleashed2D
{
    public class GrindRail
    {
        #region Variables

        public static List<GrindRail> _railsprites;
        public Vector2 RailPosition;
        public Vector2 RailVelocity;

        public Texture2D RailTXTR;
        public Rectangle RailRTGL;
        public Texture2D StaticRailTXTR;

        public Color[] textureData;

        protected AnimationManager _animationManager;
        protected Dictionary<string, Animation> _animations;

        public int WhichState;

        public Vector2 RailPos
        {
            get { return RailPosition; }
            set
            {
                RailPosition = value;
                _animationManager.Position = RailPosition;
            }
        }

        public Rectangle RailRect
        {
            get { return RailRTGL; }
            set
            {
                RailRTGL = value;
            }
        }

        public bool Collided;

        #endregion

        #region Methods

        public void Draw(SpriteBatch spriteBatch)
        {
            if (RailTXTR != null)
                spriteBatch.Draw(RailTXTR, RailPosition, Color.White);
            else if (_animationManager != null)
                _animationManager.Draw(spriteBatch);
        }

        public GrindRail(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public GrindRail(Texture2D _RailTXTR, Rectangle _RailRTGL)
        {
            RailTXTR = _RailTXTR;
            textureData = new Color[220 * 300];
            RailTXTR.GetData(textureData);
        }

        protected virtual void SetAnimations()
        {
            if (Globals.Local == "SS")
            {
                _animationManager.Play(_animations["MazuriGrindRail"]);
            }
            else if (Globals.Local == "JJ")
            {
                _animationManager.Play(_animations["AdabatGrindRail"]);
            }
            else if (Globals.Local == "AS")
            {
                _animationManager.Play(_animations["ShamarGrindRail"]);
            }
            else if (Globals.Local == "SKS" || Globals.Local == "DR")
            {
                _animationManager.Play(_animations["EmpireCityGrindRail"]);
            }
            else
            {
                _animationManager.Play(_animations["GrindRail"]);
            }
        }

        public void Update(GameTime gameTime, List<GrindRail> _springsprites)
        {
            SetAnimations();
            RailVelocity = Vector2.Zero;

            WhichState = Globals.WhichState;

            foreach (var sonic in Globals._sprites)
            {
                if (RailPosition.X < sonic.PlayerPosition.X - 5000)
                {
                    RailPosition.X = sonic.PlayerPosition.X + 5000;
                }
            }

            _animationManager.Update(gameTime);
            RailPos += RailVelocity;
        }

        #endregion
    }
}
