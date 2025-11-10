using Horde.Assets;
using SkiaSharp;
using SkiaSharp.Views.Desktop;
using SkiaSharp.Views.WPF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TimUtils;




namespace Horde
{
    public partial class GameForm : Form
    {

        public Timer gameClock;
        public List<Zombie> Zombies = new List<Zombie>();
        public List<Projectile> Projectiles = new List<Projectile>();
        public Player Player;
        public int Frame = 0;
        public DateTime StartTime = DateTime.Now;
        public bool FirstFrame = true;
        public TimeSpan SurvivalTime => DateTime.Now - StartTime;
        public float ZombieSpeed = 0.2f;
        public int ZombieHealth = 50;
        public int MaxZombies => 10 + (int)(SurvivalTime.TotalSeconds / 10);
        public bool Paused = false;
        public Decoration[] FloorDecorations;
        Random random = new Random();

    private readonly SKGLControl GLCanvas;

        public int RequiredScore => GetRequiredScore(Player.Level);
        public GameForm()
        {
            InitializeComponent();

            DoubleBuffered = true;
            Name = "Horde";
            Text = "Horde";
            WindowState = FormWindowState.Maximized;
            Icon = Assets.Assets.Icon;

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);

            GLCanvas = new SKGLControl
            {
                Dock = DockStyle.Fill,
                VSync = true
            };

            Controls.Add(GLCanvas);
            GLCanvas.PaintSurface += OnPaintSurface;

            gameClock = new Timer();
            gameClock.Interval = 16; // ~60 FPS
            gameClock.Tick += GameTick;

            var character = ChooseCharacter();

            Player = new Player(character, 10, 3f, new Vector2(400, 300));
            gameClock.Start();

        }
        public static bool ProjectileHitsZombie(Projectile projectile, Zombie zombie)
        {
            // Bullet data
            Vector2 bulletCenter = projectile.Position;
            float bulletHalfWidth = projectile.Width * 0.5f;
            float bulletHalfHeight = projectile.Height * 0.5f;

            // Zombie data
            Vector2 zombieCenter = zombie.Position + zombie.Sprite.Center;

            // 1️⃣ Transform circle center into bullet's local space
            float cos = (float)Math.Cos(-projectile.Rotation);
            float sin = (float)Math.Sin(-projectile.Rotation);

            Vector2 localCenter = new Vector2(
                cos * (zombieCenter.X - bulletCenter.X) - sin * (zombieCenter.Y - bulletCenter.Y),
                sin * (zombieCenter.X - bulletCenter.X) + cos * (zombieCenter.Y - bulletCenter.Y)
            );

            // 2️⃣ Find closest point on the rectangle (in local space)
            float clampedX = Functions.ClampF(localCenter.X, -bulletHalfWidth, bulletHalfWidth);
            float clampedY = Functions.ClampF(localCenter.Y, -bulletHalfHeight, bulletHalfHeight);
            Vector2 closestPoint = new Vector2(clampedX, clampedY);

            // 3️⃣ Check distance from circle center to that point
            Vector2 diff = localCenter - closestPoint;
            float distanceSquared = diff.X * diff.X + diff.Y * diff.Y;

            return distanceSquared <= zombie.BulletCollisionRadius * zombie.BulletCollisionRadius;
        }
        public void SecondarySetup()
        {
            FloorDecorations = new Decoration[50];
            for (int i = 0; i < FloorDecorations.Length; i++)
            {
                FloorDecorations[i] = new Crack(Bounds);
            }
        }
        private void GameTick(object sender, EventArgs e)
        {
            if (FirstFrame)
            {
                SecondarySetup();
                FirstFrame = false;
            }
            if (!Paused)
            {
                Frame++;
                if (Frame >= 6000) Frame = 0;
                PlayerChaseMouse();
                ZombiesChaseTarget(Player.PositionFeet);
                ProcessControls();

                Player.Tick(Frame);
                if (Zombies.Count < MaxZombies && Frame % 30 == 0)
                {
                    SpawnZombie();
                }
                UpdateEnemies();
                UpdateProjectiles();
                GLCanvas.Invalidate();
                //Invalidate();

                if (Player.Health <= 0)
                {
                    Lose();
                }

                if (Player.Score >= RequiredScore)
                {
                    OfferUpgrades();
                }
            }
            else
            {
                StartTime = StartTime.AddMilliseconds(gameClock.Interval);
            }
        }
        public int GetRequiredScore(int level)
        {
            int requiredScore;
            switch (level)
            {
                case -1: requiredScore = 0; break;
                case 0: requiredScore = 10; break;
                case 1: requiredScore = 50; break;
                case 2: requiredScore = 100; break;
                default:
                    requiredScore = (int)(50 * Math.Pow(level + 1, 1.5));
                    break;
            }
            return requiredScore;
        }
        public void ProcessControls()
        {
            if (Player.Ammo <= 0 && Player.FiringTime <=0)
            {
                Player.Ammo = Player.ClipSize;
                Player.Reloading = false;
            }
            var mouseState = MouseButtons;
            if (mouseState.HasFlag(MouseButtons.Left))
            {
                if (!Paused)
                {
                    if (Player.FiringTime <= 0)
                    {
                        Shoot();
                        Player.Ammo -= Math.Min(Player.ProjectilesFired, Player.Ammo);
                        if (Player.Ammo <= 0)
                        {
                            Player.FiringTime = Player.ReloadTime;
                            Player.Reloading = true;
                        }
                        else Player.FiringTime = Player.FiringInterval;
                    }
                }
            }
        }
        public void Lose()
        {
            gameClock.Stop();
            MessageBox.Show($"You have been overwhelmed by the horde!\nYou survived for {SurvivalTime.ToString(@"mm\:ss")}.", "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Application.Exit();
        }
        public void UpdateProjectiles()
        {
            foreach (var projectile in Projectiles)
            {
                projectile.Tick();
                var closestZombie = Zombies.OrderBy(z => (projectile.Position - z.Position).Length()).FirstOrDefault(z => !z.HitByBullets.Contains(projectile.Id));
                if (closestZombie != null)
                {
                    var speed = projectile.Velocity.Length();
                    var toNearest = projectile.Position - closestZombie.Position;
                    projectile.Velocity -= toNearest.Normalize() * 0.1f * (projectile.Tracking);
                    projectile.Velocity = projectile.Velocity.Normalize() * speed;
                }

                foreach (var zombie in Zombies)
                {
                    if (ProjectileHitsZombie(projectile, zombie))
                    {
                        if (zombie.HitByBullets.Contains(projectile.Id))
                            continue; // already hit by this bullet
                        zombie.Health -= projectile.Damage;
                        zombie.Hurting = 3;
                        zombie.HitByBullets.Add(projectile.Id);
                        if (projectile.Pierce > 0)
                        {
                            projectile.Pierce--;
                        }
                        else
                        {
                            projectile.Lifetime = 0;
                            break; // stop checking more zombies for this bullet
                        }
                    }
                }
            }
            Projectiles.RemoveAll(p => p.Lifetime <= 0);
        }
        public void UpdateEnemies()
        {
            // Update movement
            foreach (var zombie in Zombies)
                zombie.Tick(Frame);

            // Resolve collisions (circle-based)
            for (int i = 0; i < Zombies.Count; i++)
            {
                var a = Zombies[i];
                float aRadius = (a.Sprite.Width * a.Sprite.ScalingFactor) * 0.25f;
                for (int j = i + 1; j < Zombies.Count; j++)
                {
                    var b = Zombies[j];

                    float bRadius = (b.Sprite.Width * b.Sprite.ScalingFactor) * 0.25f;

                    Vector2 delta = b.PositionFeet - a.PositionFeet;
                    float distance = delta.Length();
                    if (distance <= 0.0001f)
                        distance = 0.0001f;

                    float minDistance = aRadius + bRadius;

                    if (distance < minDistance)
                    {
                        float overlap = minDistance - distance;
                        Vector2 pushDir = delta / distance;
                        Vector2 push = pushDir * (overlap * 0.5f);

                        // Push both zombies apart
                        a.Position -= push;
                        b.Position += push;

                        // Dampen velocity for stability
                        a.Velocity *= 0.85f;
                        b.Velocity *= 0.85f;
                    }
                }
                Vector2 playerDelta = Player.PositionFeet - a.PositionFeet;
                float playerDistance = playerDelta.Length();
                if (playerDistance <= 0.0001f)
                    playerDistance = 0.0001f;

                float playerMinDistance = aRadius + Player.CollisionRadius;
                if (playerDistance < playerMinDistance)
                {
                    float overlap = playerMinDistance - playerDistance;
                    Vector2 pushDir = playerDelta / playerDistance;
                    Vector2 push = pushDir * overlap;
                    // Push zombie away from player
                    a.Position -= push;
                    // Dampen velocity for stability
                    a.Velocity *= 0.85f;

                    if (Player.IFrames <= 0)
                    {
                        Player.Health -= 1;
                        Player.IFrames = 60; // a second of invulnerability
                        Player.Hurting = 3;
                    }
                }
            }
            foreach (var zombie in Zombies.Where(z => z.Health <= 0))
            {
                Player.Score += zombie.ScoreValue;
            }
            Zombies.RemoveAll(z => z.Health <= 0);
        }
        public void PlayerChaseMouse()
        {
            var mousePos = PointToClient(Cursor.Position);
            var playerPos = Player.Position + new Vector2(Player.Sprite.Width * Player.Sprite.ScalingFactor / 2f,
                                                         Player.Sprite.Height * Player.Sprite.ScalingFactor * 0.75f);
            var direction = new Vector2(mousePos.X, mousePos.Y) - playerPos;
            if (direction.Length() > 3f)
            {
                direction = direction.Normalize() * Player.Speed;
                Player.Velocity += direction;
                Player.Velocity = Player.Velocity * 0.8f; // Dampen velocity for smoother movement
                Player.Position += Player.Velocity;
                Player.Standing = false;
            }
            else
            {
                Player.Velocity = Player.Velocity.Normalize() * 0.01f;
                Player.Standing = true;
            }
        }
        public void ZombiesChaseTarget(Vector2 target)
        {
            foreach (var zombie in Zombies)
            {
                var pseudoPos = zombie.Position + new Vector2(zombie.Sprite.Width * zombie.Sprite.ScalingFactor / 2f,
                                                              zombie.Sprite.Height * zombie.Sprite.ScalingFactor * 0.75f);
                var direction = target - zombie.PositionFeet;
                direction = direction.Normalize() * zombie.Speed;
                zombie.Velocity += direction;
                zombie.Velocity = zombie.Velocity * 0.8f; // Dampen velocity for smoother movement
                zombie.Position += zombie.Velocity;
            }
        }
        public void SpawnZombie()
        {
            float x, y;
            // Spawn outside of view
            if (random.NextDouble() < 0.5)
            {
                // Left or right
                x = random.NextDouble() < 0.5 ? -50 : Width + 50;
                y = (float)(random.NextDouble() * Height);
            }
            else
            {
                // Top or bottom
                x = (float)(random.NextDouble() * Width);
                y = random.NextDouble() < 0.5 ? -50 : Height + 50;
            }
            float speedSize;
            float speed;
            float sizeFactor;
            int health;

            int variant = random.Next(0,20);
            if (variant == 0)
            {
                // Little zombie
                speed = ZombieSpeed * 1.5f;
                sizeFactor = 2.5f;
                health = (int)(ZombieHealth * 0.5f);
            }
            else if (variant == 1)
            {
                // Big slow zombie
                speed = ZombieSpeed * 0.6f;
                sizeFactor = 4.5f;
                health = (int)(ZombieHealth * 2.5f);
            }
            else
            {
                // Normal zombie
                speedSize = (float)(random.NextDouble() * 0.2f);
                speed = ZombieSpeed * (0.9f + (0.2f - speedSize));
                sizeFactor = 2.9f + speedSize;
                health = ZombieHealth;
            }
            Zombies.Add(new Zombie(health, speed, new Vector2(x, y), sizeFactor));
        }
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Escape)
            {
                Paused = !Paused;

                if (Paused)
                {
                    gameClock.Stop();
                }
                else
                {
                    gameClock.Start();
                }
            }
        }
        public void Shoot()
        {
            SpawnBullets();
        }
        public void SpawnBullets()
        {
            var mousePos = PointToClient(Cursor.Position);

            var playerCenter = Player.Position + new Vector2(Player.Sprite.Width * Player.Sprite.ScalingFactor * 0.5f,
                                                         Player.Sprite.Height * Player.Sprite.ScalingFactor * 0.5f);
            var direction = mousePos - playerCenter;
            if (direction.Length() > Player.Sprite.Width * Player.Sprite.ScalingFactor)
            {
                direction = mousePos - (Player.Position + Player.FiringPoints[Player.Facing]);
            }
            var firingCount = Math.Min(Player.ProjectilesFired, Player.Ammo);
            for (int i = 0; i < firingCount; i++)
            {
                float angleOffset = (float)(random.NextDouble() - 0.5) * Player.ProjectileSpread;
                var pelletDirection = direction.Normalize().AngleRadians();
                pelletDirection += angleOffset;
                var bullet = new Bullet(Player.Position + Player.FiringPoints[Player.Facing], pelletDirection, Player.ProjectileDamage, Player.ProjectilePierce);
                if (Player.BulletTracking != 0)
                {
                    bullet.Tracking = Player.BulletTracking;
                }
                Projectiles.Add(bullet);
            }
        }
        public Player.Characters ChooseCharacter()
        {
            using (var form = new Form())
            {
                form.Text = "Choose a Character";
                form.StartPosition = FormStartPosition.CenterScreen;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ClientSize = new Size(300, 150);

                var label = new Label
                {
                    Text = "Select your character:",
                    Dock = DockStyle.Top,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Height = 30
                };
                form.Controls.Add(label);

                var comboBox = new ComboBox
                {
                    Dock = DockStyle.Top,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                comboBox.Items.AddRange(new[] { "Lisa", "Todd", "Alex" });
                comboBox.SelectedIndex = 0;
                form.Controls.Add(comboBox);

                var okButton = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Dock = DockStyle.Bottom
                };
                form.AcceptButton = okButton;
                form.Controls.Add(okButton);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    switch (comboBox.SelectedItem.ToString())
                    {
                        case "Todd":
                            return Player.Characters.Todd;
                        case "Alex":
                            return Player.Characters.Alex;
                        default:
                            return Player.Characters.Lisa;
                    }
                }

                return Player.Characters.Lisa;
            }
        }
        public void OfferUpgrades()
        {
            Paused = true;
            gameClock.Stop();

            var preLevel = Player.Level;
            var waitStart = DateTime.Now;

            var upgrades = GenerateRandomUpgrades(3);
            
            while (Player.Level == preLevel)
            {

                using (var form = new Form())
                {
                    form.Text = "Choose an Upgrade";
                    form.FormBorderStyle = FormBorderStyle.FixedDialog;
                    form.StartPosition = FormStartPosition.CenterParent;
                    form.ClientSize = new Size(400, 250);
                    form.ControlBox = false;

                    Label title = new Label()
                    {
                        Text = "Choose one upgrade:",
                        Dock = DockStyle.Top,
                        Height = 30,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 12, FontStyle.Bold)
                    };
                    form.Controls.Add(title);

                    FlowLayoutPanel panel = new FlowLayoutPanel()
                    {
                        Dock = DockStyle.Fill,
                        FlowDirection = FlowDirection.LeftToRight,
                        Padding = new Padding(10),
                        AutoScroll = true
                    };
                    form.Controls.Add(panel);

                    foreach (var upgrade in upgrades)
                    {
                        var color = Color.Gray;
                        switch (upgrade.Rarity)
                        {
                            case UpgradeRarity.Common:
                                color = Color.LightGray;
                                break;
                            case UpgradeRarity.Uncommon:
                                color = Color.LightGreen;
                                break;
                            case UpgradeRarity.Rare:
                                color = Color.LightSkyBlue;
                                break;
                            _:
                                color = Color.Gray;
                                break;
                        }
                        var button = new Button()
                        {
                            Text = $"{upgrade.Name}\n{upgrade.Description}",
                            Tag = upgrade,
                            Width = 120,
                            Height = 150,
                            BackColor = color
                        };
                        button.Click += (s, e) =>
                        {
                            var selected = (Upgrade)((Button)s).Tag;
                            selected.ApplyEffect(Player);
                            form.DialogResult = DialogResult.OK;
                            form.Close();
                        };
                        panel.Controls.Add(button);
                    }

                    form.ShowDialog();
                }
            }

            var waitTime = DateTime.Now - waitStart;
            StartTime += waitTime;
            // Resume game
            Paused = false;
            gameClock.Start();
        }
        private List<Upgrade> GenerateRandomUpgrades(int count)
        {
            var list = new List<Upgrade>();
            for (int i = 0; i < count; i++)
            {
                var upgrade = GenerateRandomUpgrade();
                if (list.Any(u => u.Id == upgrade.Id))
                {
                    i--;
                    continue; // avoid duplicates
                }
                list.Add(upgrade);
            }
            return list;
        }
        private Upgrade GenerateRandomUpgrade()
        {
            int roll = random.Next(0, 100);
            UpgradeRarity rarity = roll < 60 ? UpgradeRarity.Common :
                                   roll < 95 ? UpgradeRarity.Uncommon :
                                               UpgradeRarity.Rare;
            switch (rarity)
            {
                case UpgradeRarity.Common:
                    return Upgrades.Common[random.Next(Upgrades.Common.Count)];
                case UpgradeRarity.Uncommon:
                    return Upgrades.Uncommon[random.Next(Upgrades.Uncommon.Count)];
                case UpgradeRarity.Rare:
                    return Upgrades.Rare[random.Next(Upgrades.Rare.Count)];
                default:
                    return Upgrades.Common[0];
            }
        }

        private void OnPaintSurface(object sender, SKPaintGLSurfaceEventArgs e)
        {
            if (FirstFrame) return;
            var canvas = e.Surface.Canvas;
            var info = e.BackendRenderTarget.Size;
            var width = info.Width;
            var height = info.Height;

            canvas.Clear(SKColors.DarkGray);
            SKPaint Paint = new SKPaint
            {
                FilterQuality = SKFilterQuality.None,
                IsAntialias = false,
            };

            var requiredScore = GetRequiredScore(Player.Level) - GetRequiredScore(Player.Level - 1);
            var currentScore = Player.Score - GetRequiredScore(Player.Level - 1);
            var levelProgress = (float)currentScore / (float)requiredScore;
            

            var objects = new List<ISpriteObject> { Player };
            objects.AddRange(Zombies);

            foreach (var floorDecor in FloorDecorations)
            {
                canvas.DrawBitmap(TimUtils.Extensions.ToSKBitmap(floorDecor.GetFrame()), floorDecor.Position.X, floorDecor.Position.Y, Paint);
            }

            foreach (var @object in objects.OrderBy(z => z.Position.Y + z.Sprite.Height * z.Sprite.ScalingFactor))
            { 
                if (@object is Entity entity)
                {
                    if (entity.IFrames % 2 != 0) continue;

                    var sprite = entity.GetSprite();
                    var scaledWidth = sprite.Width * entity.Sprite.ScalingFactor;
                    var scaledHeight = sprite.Height * entity.Sprite.ScalingFactor;
                }


                if (entity.Hurting > 0)
                {
                    // Flash red when hurting
                    var colorFilter = SKColorFilter.CreateColorMatrix(new float[]
                    {
                        1, 0, 0, 0, 0,
                        0, 0, 0, 0, 0,
                        0, 0, 0, 0, 0,
                        0, 0, 0, 1, 0
                    });
                    Paint.ColorFilter = colorFilter;
                }
                canvas.DrawBitmap(TimUtils.Extensions.ToSKBitmap(sprite), new SKRect(entity.Position.X, entity.Position.Y, entity.Position.X + scaledWidth, entity.Position.Y + scaledHeight), Paint);
                if (entity.Hurting > 0)
                {
                    Paint.ColorFilter = null;
                }

            }

            foreach (var projectile in Projectiles)
            {
                var sprite = projectile.Sprite.GetFrame(0);
                var skBmp = TimUtils.Extensions.ToSKBitmap(sprite);
                var pos = projectile.Position;
                var rotation = projectile.Rotation;
                var scaledWidth = sprite.Width * 4f;
                var scaledHeight = sprite.Height * 4f;
                var center = new Vector2(pos.X + scaledWidth / 2f, pos.Y + scaledHeight / 2f);
                
                canvas.Save();
                canvas.Translate(center.X, center.Y);
                canvas.RotateDegrees(rotation);
                canvas.Translate(-scaledWidth / 2f, -scaledHeight / 2f);

                canvas.DrawBitmap(TimUtils.Extensions.ToSKBitmap(sprite), new SKRect(0, 0, scaledWidth, scaledHeight), Paint);
                canvas.Restore();
            }

            // Draw hearts (health)
            var heart = TimUtils.Extensions.ToSKBitmap(Assets.Assets.Heart);
            for (int i = 0; i < Player.Health; i++)
            {
                canvas.DrawBitmap(heart, new SKRect(10 + i * 26, 20, 10 + i * 26 + 24, 44));
            }

            // Draw ammo
            var ammo = TimUtils.Extensions.ToSKBitmap(Assets.Assets.Ammo);
            var ammoEmpty = TimUtils.Extensions.ToSKBitmap(Assets.Assets.AmmoEmpty);
            for (int i = 0; i < Player.ClipSize; i++)
            {

                var ammoSprite = i < Player.Ammo ? ammo : ammoEmpty;
                canvas.DrawBitmap(ammoSprite, new SKRect(6 + i * 18, 45, 6 + i * 18 + 24, 69));
            }

            var barWidth = width * levelProgress;
            Paint.ColorFilter = SKColorFilter.CreateBlendMode(SKColors.White, SKBlendMode.Plus);
            canvas.DrawRect(new SKRect(0, 0, barWidth, 5), Paint);
            Paint.Dispose();
        }
    }
}
