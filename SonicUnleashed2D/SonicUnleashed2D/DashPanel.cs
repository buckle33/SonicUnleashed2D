using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SonicUnleashed2D
{
    public class DashPanel
    {
        #region Variables

        public static List<DashPanel> _dashpanelsprites;
        public Vector2 DashPosition;
        public Vector2 DashVelocity;

        public Texture2D DashTXTR;
        public Rectangle DashRTGL;
        public Texture2D StaticDashTXTR;

        public Color[] textureData;

        protected AnimationManager _animationManager;
        protected Dictionary<string, Animation> _animations;

        public Vector2 DashPos
        {
            get { return DashPosition; }
            set
            {
                DashPosition = value;
                _animationManager.Position = DashPosition;
            }
        }

        public Rectangle DashRect
        {
            get { return DashRTGL; }
            set
            {
                DashRTGL = value;
            }
        }

        public bool Collided { get; set; }

        #endregion

        #region Methods

        public void Draw(SpriteBatch spriteBatch)
        {
            if (DashTXTR != null)
                spriteBatch.Draw(DashTXTR, DashPosition, Color.White);
            else if (_animationManager != null)
                _animationManager.Draw(spriteBatch);
        }

        public DashPanel(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public DashPanel(Texture2D _DashTXTR, Rectangle _DashRTGL)
        {
            DashTXTR = _DashTXTR;
            textureData = new Color[220 * 300];
            DashTXTR.GetData(textureData);
        }

        protected virtual void SetAnimations()
        {
            _animationManager.Play(_animations["DashPanel"]);
        }

        public void Update(GameTime gameTime, List<DashPanel> _dashpanelsprites)
        {
            SetAnimations();
            DashVelocity = Vector2.Zero;

            foreach (var sonic in Globals._sprites)
            {
                if (DashPosition.X < sonic.PlayerPosition.X - 5000)
                {
                    DashPosition.X = sonic.PlayerPosition.X + 5000;
                }
            }

            _animationManager.Update(gameTime);
            DashPos += DashVelocity;
        }

        #endregion
    }
}
