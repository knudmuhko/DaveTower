using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UnityEngine.ExpressionEvaluator;

namespace DaveTower
{
    public class DaveDoubleRange : ModUpgrade<DaveTower>
    {
        public override int Path => Middle;
        public override int Tier => 1;
        public override int Cost => 400;
        public override int Priority => 1;

        public override string Description => "Double range for all weapons";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            
            foreach (var attackModel in towerModel.GetAttackModels())
            {
                attackModel.range *= 2;
            }
            foreach (var weapon in towerModel.GetWeapons())
            {
                weapon.projectile.GetBehavior<TravelStraitModel>().lifespan *= 2;
            }
            towerModel.range = towerModel.GetAttackModels().Max(attackModel => attackModel.range);
        }
    }
}
