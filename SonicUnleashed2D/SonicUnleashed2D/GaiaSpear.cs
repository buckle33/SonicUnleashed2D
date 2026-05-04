using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
namespace SonicUnleashed2D
{
    public class GaiaSpear
    {
        public Texture2D SpearTXTR;
        public Rectangle SpearRTGL;

        public Vector2 SpearPSTN;

        public bool Collided { get; set; }

        public GaiaSpear(ContentManager content, Texture2D spearTXTR, Rectangle spearRTGL)
        {
            spearTXTR = SpearTXTR;
            SpearTXTR = content.Load<Texture2D>("GaiaSpear");

            SpearPSTN = new Vector2(-5000, Random.Shared.Next(-100, 1100));

            SpearRTGL = spearRTGL;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(SpearTXTR, SpearPSTN, Color.White);
        }

        public void Update(GameTime gameTime)
        {
            SpearPSTN.X += 25;

            if (SpearPSTN.X > 10000)
            {
                SpearPSTN.X = Random.Shared.Next(-5000, -1000);
            }
        }
    }
}
