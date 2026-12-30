using BTD_Mod_Helper.Api.Towers;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaveTower
{
    public class DaveSword : ModUpgrade<DaveTower>
    {
        public override int Path => Bottom;
        public override int Tier => 1;
        public override int Cost => 400;

        public override string Description => "Adds a rotating sword, can hit camo bloons";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            TowerModel glaiveLord = Game.instance.model.GetTower(TowerType.BoomerangMonkey, 5, 0, 0);

            OrbitModel orbit = glaiveLord.GetBehavior<OrbitModel>().Duplicate();
            orbit.name = "OrbitModel_DaveSword";
            orbit.count = 1;
            orbit.range = 25f;
            orbit.projectile.ApplyDisplay<DaveSwordDisplay>();
            towerModel.AddBehavior(orbit);

            var orbitAttack = (glaiveLord.GetAttackModels().FirstOrDefault(a => a.name.Contains("Orbit"))
                               ?? glaiveLord.GetAttackModels()[1]).Duplicate();

            orbitAttack.name = "AttackModel_DaveSword";
            orbitAttack.range = 25f;

            var proj = orbitAttack.weapons[0].projectile;
            proj.radius = 25f;
            proj.GetDamageModel().damage = 2;
            proj.pierce = 999;
            proj.SetHitCamo(true);

            towerModel.AddBehavior(orbitAttack);
        }
    }
}
