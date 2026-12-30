using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaveTower
{
    public class DaveSecondWeapon : ModUpgrade<DaveTower>
    {
        public override int Path => Middle;
        public override int Tier => 3;
        public override int Cost => 1000;

        public override string Description => "Adds a second weapon to the tower";
    
        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var secondAttack = towerModel.GetAttackModel().Duplicate();
            secondAttack.name = "AttackModel_SecondArm";

            foreach (var weapon in secondAttack.weapons)
            {
                weapon.ejectX *= -1;
            }
            towerModel.AddBehavior(secondAttack);

            towerModel.UpdateTargetProviders();
        }
    }
}
