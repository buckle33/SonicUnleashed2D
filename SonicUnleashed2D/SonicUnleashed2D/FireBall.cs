using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SonicUnleashed2D
{
    public class FireBall
    {
        public Texture2D BallTXTR;
        public Rectangle BallRTGL;

        public Vector2 BallPSTN;

        public bool Collided { get; set; }

        public FireBall(ContentManager content, Texture2D ballTXTR, Rectangle ballRTGL)
        {
            ballTXTR = BallTXTR;
            BallTXTR = content.Load<Texture2D>("FireBall");

            foreach (var sonic in Globals._sprites)
            {
                BallPSTN = new Vector2(sonic.PlayerPSTN.X + 10000, 900);
            }

            BallRTGL = ballRTGL;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(BallTXTR, BallPSTN, Color.White);
        }

        public void Update(GameTime gameTime)
        {
            BallPSTN.X -= 25;

            foreach (var sonic in Globals._sprites)
            {
                if (BallPSTN.X < sonic.PlayerPSTN.X - 20000)
                {
                    BallPSTN.X = sonic.PlayerPSTN.X + 20000;
                }
            }
        }

    }
}
