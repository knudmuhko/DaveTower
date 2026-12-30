using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using System.Linq;

namespace DaveTower
{
    public class DaveTwoSwords : ModUpgrade<DaveTower>
    {
        public override int Path => Bottom;
        public override int Tier => 2;
        public override int Cost => 500;

        public override string Description => "Adds a second rotating sword, increases damage and range";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var orbit = towerModel.GetBehavior<OrbitModel>();
            if (orbit != null)
            {
                orbit.count = 2;
                orbit.range += 7f;
            }

            var orbitAttack = towerModel.GetAttackModels()
                .FirstOrDefault(a => a.name == "AttackModel_DaveSword");

            if (orbitAttack != null)
            {
                orbitAttack.range += 7f;

                var weapon = orbitAttack.weapons[0];
                var proj = weapon.projectile;
                proj.radius += 7f;
                proj.GetDamageModel().damage += 2;
            }
        }
    }
}