using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SonicUnleashed2D
{
    public class Drill
    {
        public Texture2D DrillTXTR;
        public Rectangle DrillRTGL;

        public Vector2 DrillPSTN;

        public bool Collided { get; set; }

        public Drill(ContentManager content, Texture2D drillTXTR, Rectangle drillRTGL)
        {
            drillTXTR = DrillTXTR;
            DrillTXTR = content.Load<Texture2D>("EggDragoonDrill");

            foreach (var sonic in Globals._sprites)
            {
                DrillPSTN = new Vector2(sonic.PlayerPSTN.X + 50000, 900);
            }

            DrillRTGL = drillRTGL;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(DrillTXTR, DrillPSTN, Color.White);
        }

        public void Update(GameTime gameTime)
        {
            DrillPSTN.X -= 35;

            foreach (var sonic in Globals._sprites)
            {
                if (DrillPSTN.X < sonic.PlayerPSTN.X - 40000)
                {
                    DrillPSTN.X = sonic.PlayerPSTN.X + 40000;
                }
            }
        }
    }
}
