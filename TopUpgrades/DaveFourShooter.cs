using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UnityEngine.ExpressionEvaluator;

namespace DaveTower
{
    public class DaveFourShooter : ModUpgrade<DaveTower>
    {
        public override int Path => TOP;
        public override int Tier => 3;
        public override int Cost => 800;

        public override string Description => "Shoot four projectiles at once in a fan shape.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            foreach (WeaponModel weapon in towerModel.GetWeapons())
            {
                weapon.emission = new ArcEmissionModel("ArcEmissionModel_", 4, 0, 35, null, false, false);
            }
        }
    }
}
