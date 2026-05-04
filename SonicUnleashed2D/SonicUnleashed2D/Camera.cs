using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SonicUnleashed2D
{
    public class Camera
    {
        public Matrix transform;
        Viewport view;
        Vector2 Xcentre;
        Vector2 Ycentre;

        public Camera(Viewport newView)
        {
            view = newView;
        }

        public void Update(GameTime gameTime, Game1 Player)
        {
            foreach (var TempPlayer in Globals._sprites)
            {
                Xcentre = new Vector2(TempPlayer.PlayerPSTN.X + TempPlayer.PlayerRTGL.Width - 700, 450);
                Ycentre = new Vector2(TempPlayer.PlayerPSTN.Y + TempPlayer.PlayerRTGL.Height - 600);

                transform = Matrix.CreateScale(new Vector3(1.2f, 1.2f, 0)) *
                    Matrix.CreateTranslation(new Vector3(-Xcentre.X * 1.2f, -Xcentre.Y * 1.2f, 0));

                if (Globals.Dead == true || Globals.FinalState == true)
                {
                    transform = Matrix.CreateScale(new Vector3(1.2f, 1.2f, 0)) *
                        Matrix.CreateTranslation(new Vector3(-Xcentre.X * 1.2f, -Ycentre.Y * 1.2f, 0));
                }
            }
        }
    }
}
