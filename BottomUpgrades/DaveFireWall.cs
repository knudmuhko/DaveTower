using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaveTower.BottomUpgrades
{
    public class DaveFireWall : ModUpgrade<DaveTower>
    {
        public override int Path => Bottom;
        public override int Tier => 3;
        public override int Cost => 2000;

        public override string Description => "It sets a wall of fire on the track, dealing damage to bloons that touch it.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var wizard = Game.instance.model.GetTower(TowerType.WizardMonkey, 0, 2, 0);

            var wallOfFireAttack = (wizard.GetAttackModels()
     .FirstOrDefault(a => a.name.Replace(" ", "").Contains("WallOfFire", System.StringComparison.OrdinalIgnoreCase))
     ?? wizard.GetAttackModels().Last()).Duplicate();

            wallOfFireAttack.name = "AttackModel_DaveFireWall";
            wallOfFireAttack.range = towerModel.range;

            wallOfFireAttack.weapons[0].rate = 2;

            foreach (var damageModel in wallOfFireAttack.GetDescendants<DamageModel>().ToList())
            {
                damageModel.damage = 5;
            }
            foreach (var proj in wallOfFireAttack.GetDescendants<ProjectileModel>().ToList())
            {
                proj.ApplyDisplay<DaveComputerFireDisplay>();
            }
            towerModel.AddBehavior(wallOfFireAttack);
        }
    }
}
