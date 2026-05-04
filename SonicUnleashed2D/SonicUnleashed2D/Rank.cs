using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

namespace SonicUnleashed2D
{
    public class Rank
    {
        protected AnimationManager _animationManager;
        protected Dictionary<string, Animation> _animations;

        public Color[] textureData;

        public static List<Rank> _ranksprites;

        public Vector2 RankPSTN;
        public Texture2D RankTXTR;
        public Rectangle RankRTGL;
        public Texture2D StaticRankTXTR;

        public Vector2 RankPosition
        {
            get { return RankPSTN; }
            set
            {
                RankPSTN = value;
                _animationManager.Position = RankPSTN;
            }
        }

        public Rectangle RankRectangle
        {
            get { return RankRTGL; }
            set
            {
                RankRTGL = value;
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (RankTXTR != null)
                spriteBatch.Draw(RankTXTR, RankPosition, Color.White);
            else if (_animationManager != null)
                _animationManager.Draw(spriteBatch);
        }

        public Rank(Dictionary<string, Animation> animations)
        {
            _animations = animations;
            _animationManager = new AnimationManager(_animations.First().Value);
        }

        public Rank(Texture2D _RankTXTR, Rectangle _RankRTGL, int _TotalScore)
        {
            RankTXTR = _RankTXTR;
            RankRTGL = _RankRTGL;
            textureData = new Color[RankTXTR.Width * RankTXTR.Height];
            RankTXTR.GetData(textureData);
            Globals.score = _TotalScore;
        }

        public void SetAnimations()
        {
            if ((Globals.score >= 0) && (Globals.score < 15000))
                _animationManager.Play(_animations["E Rank"]);
            else if ((Globals.score >= 15000) && (Globals.score < 30000))
                _animationManager.Play(_animations["D Rank"]);
            else if ((Globals.score >= 30000) && (Globals.score < 45000))
                _animationManager.Play(_animations["C Rank"]);
            else if ((Globals.score >= 45000) && (Globals.score < 60000))
                _animationManager.Play(_animations["B Rank"]);
            else if ((Globals.score >= 60000) && (Globals.score < 75000))
                _animationManager.Play(_animations["A Rank"]);
            else if ((Globals.score >= 75000) && (Globals.score < 2000000))
                _animationManager.Play(_animations["S Rank"]);
            else if (Globals.score >= 2000000)
                _animationManager.Play(_animations["SS Rank"]);
        }

        public void Update(GameTime gameTime, List<Rank> _ranksprites)
        {
            SetAnimations();
        }
    }
}
