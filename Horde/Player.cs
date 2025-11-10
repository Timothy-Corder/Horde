using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using TimUtils;




namespace Horde
{
    public class Player : Entity
    {
        public enum Characters
        {
            Lisa,
            Todd,
            Alex
        }
        public static Dictionary<Direction, Vector2> FiringPoints = new Dictionary<Direction, Vector2>()
        {
            { Direction.Down, new Vector2(30, 36) },
            { Direction.Left, new Vector2(9, 27) },
            { Direction.Right, new Vector2(36, 27) },
            { Direction.Up, new Vector2(15, 15) }
        };
        public int ProjectilesFired { get; set; } = 1;
        public int ProjectilePierce { get; set; } = 0;
        public float ProjectileSpread { get; set; } = 0f;
        public float ProjectileLifetime { get; set; } = 1f;
        public int ProjectileDamage { get; set; } = 15;
        public int Ammo { get; set; } = 6;
        public int ClipSize { get; set; } = 6;
        public int ReloadTime { get; set; } = 60;
        public int FiringInterval { get; set; } = 30;
        public int FiringTime { get; set; } = 0;
        public bool Reloading { get; set; } = false;
        public int Score { get; set; } = 0;
        public int Level { get; set; } = 0;
        public int BulletTracking { get; set; } = 0;
        public bool Standing { get; set; } = false;
        public Player(Characters character, int health, float speed, Vector2 position)
            : base(health, speed * 0.2f, position, new TSprite())
        {
            Bitmap bitmap = null;
            switch (character)
            {
                case Characters.Lisa:
                    bitmap = Assets.Assets.Lisa;
                    break;
                case Characters.Todd:
                    bitmap = Assets.Assets.Todd;
                    ProjectilesFired = 4;
                    ProjectileDamage = 5;
                    ProjectileSpread = 1;
                    ClipSize = 8;
                    Ammo = 8;
                    break;
                case Characters.Alex:
                    bitmap = Assets.Assets.Alex;
                    ProjectileDamage = 3;
                    ProjectileSpread = 0.2f;
                    ClipSize = 16;
                    Ammo = 16;
                    FiringInterval = 5;
                    ProjectilePierce = 1;
                    BulletTracking = 5;
                    break;
                default:
                    bitmap = Assets.Assets.Lisa;
                    break;
            }
            Sprite = new TSprite(bitmap, new Size(16, 16), 3f);
            IFrames = 60;
        }
        public override void Tick(int frame)
        {
            base.Tick(frame);

            if (FiringTime > 0)
            {
                FiringTime--;
            }
            if (Standing) AnimationFrame = 0;
        }
    }
}
