using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace SonicUnleashed2D
{
    public class Globals
    {
        public static List<Collectable> _collsprites;
        public static List<Player> _sprites;
        public static List<LandEnemy> _enemysprites;
        public static List<FlyEnemy> _flyenemysprites;
        public static List<ChaserEnemy> _chaseremysprites;
        public static List<DashRing> _dashringsprites;
        public static List<DashPanel> _dashpanelsprites;
        public static List<Rank> _ranksprites;
        public static List<Spring> _springsprites;
        public static List<GrindRail> _railsprites;
        public static List<GoalRing> _goalringsprites;

        public static bool SuperSonic = false;

        public static int RingCount { get; set; }
        public static int score { get; set; }

        public static float TimeScore { get; set; }

        public static int WhichState;

        public static bool Controller = false;

        public static int BoulderSpawn { get; set; }
        public static bool Boosting { get; set; }

        public static bool Paused;

        public static bool InMenus;

        public static float RandomX = 0;
        public static float RandomY = 0;

        public static Random randomNumX;
        public static Random randonNumY;

        public static bool FinalState = false;

        public static string Local;

        public static float Time { get; set; }
        public static ContentManager Content { get; set; }
        public static SpriteBatch spriteBatch { get; set; }
        public static Point WindowSize { get; set; }
        public static bool BoostAvailable { get; internal set; }
        public static bool Dead { get; internal set; }

        public static void Update(GameTime gameTime)
        {
            Time = (float)gameTime.ElapsedGameTime.TotalSeconds;

            if (RingCount <= 0)
            {
                RingCount = 0;
            }
        }
    }
}
