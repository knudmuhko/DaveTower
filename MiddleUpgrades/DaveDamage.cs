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
    public class DaveDamage : ModUpgrade<DaveTower>
    {
        public override int Path => Middle;
        public override int Tier => 2;
        public override int Cost => 500;
        public override int Priority => 1;

        public override string Description => "Double damage for all weapons";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            foreach (var weapon in towerModel.GetWeapons())
            {
                weapon.projectile.GetDamageModel().damage *= 2;
            }
        }
    }
}
