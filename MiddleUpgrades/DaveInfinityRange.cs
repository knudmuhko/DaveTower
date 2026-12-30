using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaveTower
{
    public class DaveInfinityRange : ModUpgrade<DaveTower>
    {
        public override int Path => Middle;
        public override int Tier => 4;
        public override int Cost => 1300;
        public override int Priority => 1;

        public override string Description => "Infinite range for all weapons";

        public override void ApplyUpgrade(TowerModel towerModel)
        {

            foreach (var attackModel in towerModel.GetAttackModels())
            {
                attackModel.range *= 20;
            }
            foreach (var weapon in towerModel.GetWeapons())
            {
                var travel = weapon.projectile.GetBehavior<TravelStraitModel>();
                if (travel != null)
                {
                    travel.lifespan *= 20;
                }
            }
            towerModel.range = towerModel.GetAttackModels().Max(attackModel => attackModel.range);
        }
    }
}
