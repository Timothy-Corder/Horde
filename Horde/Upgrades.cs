using System;
using System.Collections.Generic;

namespace Horde
{
    public enum UpgradeRarity
    {
        Common,
        Uncommon,
        Rare
    }

    public class Upgrade
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public UpgradeRarity Rarity { get; set; }
        public Action<Player> ApplyEffect { get; set; }

        public override string ToString() => $"{Name} ({Rarity})";
    }
    public static class Upgrades
    {
        public static List<Upgrade> Common = new List<Upgrade>()
        {
            new Upgrade
            {
                Id = 0,
                Name = "More Ammo",
                Description = "Increases your ammo capacity by 2.",
                Rarity = UpgradeRarity.Common,
                ApplyEffect = (player) => 
                {
                    player.Ammo += 2; 
                    player.ClipSize += 2;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 1,
                Name = "Faster Reload",
                Description = "Decreases your reload time by 5 frames.",
                Rarity = UpgradeRarity.Common,
                ApplyEffect = (player) => 
                {
                    player.ReloadTime = Math.Max(1, player.ReloadTime - 5);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 2,
                Name = "More Damage",
                Description = "Increases your projectile damage by 2.",
                Rarity = UpgradeRarity.Common,
                ApplyEffect = (player) =>
                { 
                    player.ProjectileDamage += 2;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 3,
                Name = "Rapid Fire",
                Description = "Decreases your firing interval by 5 frames.",
                Rarity = UpgradeRarity.Common,
                ApplyEffect = (player) => 
                {
                    player.FiringInterval = Math.Max(1, player.FiringInterval - 5);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 4,
                Name = "Healing",
                Description = "Heal by 2 health.",
                Rarity = UpgradeRarity.Common,
                ApplyEffect = (player) => 
                {
                    player.Health += 2;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 5,
                Name = "Tracking I",
                Description = "Slightly increases your bullet tracking.",
                Rarity = UpgradeRarity.Common,
                ApplyEffect = (player) => 
                {
                    player.BulletTracking += 1;
                    player.Level++;
                }
            },
        };
        public static List<Upgrade> Uncommon = new List<Upgrade>()
        {
            new Upgrade
            {
                Id = 6,
                Name = "Extra Projectile",
                Description = "Fires an additional projectile per shot. Decreases damage and firing speed, and increases spread and reload time.",
                Rarity = UpgradeRarity.Uncommon,
                ApplyEffect = (player) =>
                {
                    player.ProjectilesFired += 1;
                    player.FiringInterval += 2;
                    player.ProjectileSpread += 0.2f;
                    player.ProjectileDamage = Math.Max(1, player.ProjectileDamage - 1);
                    player.ReloadTime += 5;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 7,
                Name = "Healing II",
                Description = "Heal by 5 health.",
                Rarity = UpgradeRarity.Uncommon,
                ApplyEffect = (player) => 
                {
                    player.Health += 5;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 8,
                Name = "More Ammo II",
                Description = "Increases your ammo capacity by 5.",
                Rarity = UpgradeRarity.Uncommon,
                ApplyEffect = (player) => 
                { 
                    player.Ammo += 5; 
                    player.ClipSize += 5;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 9,
                Name = "More Damage II",
                Description = "Increases your projectile damage by 4.",
                Rarity = UpgradeRarity.Uncommon,
                ApplyEffect = (player) => 
                {
                    player.ProjectileDamage += 4;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 10,
                Name = "Faster Reload II",
                Description = "Decreases your reload time by 10 frames.",
                Rarity = UpgradeRarity.Uncommon,
                ApplyEffect = (player) =>
                {
                    player.ReloadTime = Math.Max(1, player.ReloadTime - 10);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 25,
                Name = "Rapid Fire II",
                Description = "Decreases your firing interval by 10 frames.",
                Rarity = UpgradeRarity.Uncommon,
                ApplyEffect = (player) =>
                {
                    player.ReloadTime = Math.Max(1, player.ReloadTime - 10);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 11,
                Name = "Tracking II",
                Description = "Moderately increases your bullet tracking.",
                Rarity = UpgradeRarity.Uncommon,
                ApplyEffect = (player) => 
                { 
                    player.BulletTracking += 5;
                    player.Level++;
                }
            },
        };
        public static List<Upgrade> Rare = new List<Upgrade>()
        {
            new Upgrade
            {
                Id = 12,
                Name = "Rapid Arsenal",
                Description = "Halves reload time and firing interval, but reduces damage by 20%.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ReloadTime = Math.Max(3, player.ReloadTime / 2);
                    player.FiringInterval = Math.Max(3, player.FiringInterval / 2);
                    player.ProjectileDamage = (int)(player.ProjectileDamage * 0.8f);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 13,
                Name = "Piercing Shots",
                Description = "Your bullets pierce through an additional enemy.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ProjectilePierce += 1;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 14,
                Name = "Extra Projectile II",
                Description = "Fires 2 additional projectiles per shot. Greatly decreases damage and firing speed. Greatly increases spread and reload time.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ProjectilesFired += 2;
                    player.FiringInterval += 3;
                    player.ProjectileSpread += 0.35f;
                    player.ProjectileDamage = Math.Max(1, player.ProjectileDamage - 2);
                    player.ReloadTime += 10;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 15,
                Name = "Healing III",
                Description = "Heal by 10 health.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.Health += 10;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 16,
                Name = "More Ammo III",
                Description = "Increases your ammo capacity by 10.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.Ammo += 10;
                    player.ClipSize += 10;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 17,
                Name = "More Damage III",
                Description = "Increases your projectile damage by 8.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ProjectileDamage += 8;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 18,
                Name = "Faster Reload III",
                Description = "Decreases your reload time by 15 frames.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ReloadTime = Math.Max(1, player.ReloadTime - 15);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 19,
                Name = "Rapid Fire III",
                Description = "Decreases your firing interval by 15 frames.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.FiringInterval = Math.Max(1, player.FiringInterval - 15);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 20,
                Name = "Precision Rounds",
                Description = "Reduces projectile spread by 40%, but slightly slows fire rate.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ProjectileSpread = Math.Max(0f, player.ProjectileSpread - 0.4f);
                    player.FiringInterval += 3;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 21,
                Name = "Extended Barrage",
                Description = "Doubles clip size, but increases reload time by 50%.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ClipSize *= 2;
                    player.ReloadTime = (int)(player.ReloadTime * 1.5f);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 22,
                Name = "Focused Burst",
                Description = "Projectiles deal 30% more damage and have 30% less spread.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ProjectileDamage = (int)(player.ProjectileDamage * 1.3f);
                    player.ProjectileSpread = Math.Max(0f, player.ProjectileSpread * 0.7f);
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 23,
                Name = "Heavy Impact",
                Description = "Doubles damage, but halves fire rate.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ProjectileDamage *= 2;
                    player.FiringInterval *= 2;
                    player.Level++;
                }
            },
            new Upgrade
            {
                Id = 24,
                Name = "Tracking III",
                Description = "Greatly increases your bullet tracking.",
                Rarity = UpgradeRarity.Rare,
                ApplyEffect = (player) =>
                {
                    player.ProjectileDamage *= 2;
                    player.FiringInterval *= 2;
                    player.Level++;
                }
            },
        };
    }
}
