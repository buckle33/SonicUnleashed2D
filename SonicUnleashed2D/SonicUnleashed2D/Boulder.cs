using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace SonicUnleashed2D
{
    public class Boulder
    {
        public Texture2D BoulderTXTR;
        public Rectangle BoulderRect;

        public Vector2 BoulderPos;

        public bool Collided { get; set; }

        public Boulder(ContentManager content, Texture2D boulderTXTR, Rectangle boulderRect)
        {
            boulderTXTR = BoulderTXTR;

            BoulderPos = new Vector2(Random.Shared.Next(-1000, 5000), Random.Shared.Next(-100, 1100));
            BoulderTXTR = content.Load<Texture2D>("Boulder01");

            boulderRect = BoulderRect;
        }

        protected void Follow()
        {
            foreach (var TempPlayer in Globals._sprites)
            {
                if (BoulderPos.X != TempPlayer.PlayerPosition.X)
                {
                    if (BoulderPos.X < TempPlayer.PlayerPosition.X)
                    {
                        BoulderPos.X += 4;
                    }
                    if (BoulderPos.X > TempPlayer.PlayerPosition.X)
                    {
                        BoulderPos.X -= 4;
                    }
                }
                if (BoulderPos.Y != TempPlayer.PlayerPosition.Y)
                {
                    if (BoulderPos.Y < TempPlayer.PlayerPosition.Y)
                    {
                        BoulderPos.Y += 4;
                    }
                    if (BoulderPos.Y > TempPlayer.PlayerPosition.Y)
                    {
                        BoulderPos.Y -= 4;
                    }
                }

                if ((BoulderPos.X == TempPlayer.PlayerPosition.X) && (BoulderPos.Y == TempPlayer.PlayerPosition.Y))
                {
                    BoulderPos.X += 0;
                    BoulderPos.Y += 0;
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(BoulderTXTR, BoulderPos, Color.MediumPurple);
        }

        public void Update(GameTime gameTime)
        {
            Follow();
        }
    }
}
