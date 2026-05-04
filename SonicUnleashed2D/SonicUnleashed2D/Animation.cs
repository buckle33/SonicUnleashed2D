using Microsoft.Xna.Framework.Graphics;
using System;

namespace SonicUnleashed2D
{
    public class Animation
    {
        private Func<string, Texture2D> load;

        public int CurrentFrame { get; set; }
        public int FrameCount { get; set; }
        public int FrameHeight { get { return Texture.Height; } }
        public float FrameSpeed { get; set; }
        public int FrameWidth { get { return Texture.Width / FrameCount; } }
        public bool IsLooping { get; set; }
        public Texture2D Texture { get; private set; }
        public Animation(Texture2D _Texture, int _FrameCount)
        {
            Texture = _Texture;
            FrameCount = _FrameCount;

            IsLooping = true;

            FrameSpeed = 0.045f;
        }

        public Animation(Func<string, Texture2D> load)
        {
            this.load = load;
        }
    }
}
