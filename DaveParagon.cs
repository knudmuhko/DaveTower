using System.Linq;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2Cpp;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Filters;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;

namespace DaveTower
{
    public class DaveParagon : ModParagonUpgrade<DaveTower>
    {
        public override int Cost => 250000;

        public override string Description => "The ultimate RGB DaveGaard Paragon with massive damage, speed, and all weapons combined.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            // 1. Boost skade på alle projektiler (inkl. sværd, ildvæg, lim, mini-Daves og keyboard-heli)
            // Bruger GetDescendants for at undgå NullReferenceException på spawners
            foreach (var damageModel in towerModel.GetDescendants<DamageModel>().ToList())
            {
                damageModel.damage *= 5f;
                damageModel.immuneBloonProperties = BloonProperties.None;
            }

            // 2. Sørg for at alt kan ramme Camo
            foreach (var filter in towerModel.GetDescendants<FilterInvisibleModel>().ToList())
            {
                filter.isActive = false;
            }

            // 3. Fordobl angrebshastigheden (spring mini-spawneren over, så den ikke bare støder mod loftet)
            foreach (var attack in towerModel.GetAttackModels())
            {
                if (attack.name == "AttackModel_DaveMiniSpawner") continue;

                foreach (var weapon in attack.weapons)
                {
                    weapon.rate *= 0.5f;
                }
            }

            // 4. Valgfrit: Skru ekstra op for penge hver runde (hvis du bruger Base555)
            var cashBonus = towerModel.GetBehavior<PerRoundCashBonusTowerModel>();
            if (cashBonus != null)
            {
                cashBonus.cashPerRound = 50000f;
            }
        }
    }
}