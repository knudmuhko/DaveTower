using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.GenericBehaviors;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Unity;
using System.Linq;

namespace DaveTower.BottomUpgrades
{
    public class DaveKeyboardHeli : ModUpgrade<DaveTower>
    {
        public override int Path => Bottom;
        public override int Tier => 4;
        public override int Cost => 3500;

        public override string Description => "Spawns a flying keyboard that circles the map and fires darts.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            // 1. Hent den permanente Phoenix-spawner fra 0-5-0 Wizard Monkey
            var wlp = Game.instance.model.GetTower(TowerType.WizardMonkey, 0, 5, 0);
            var createSubTower = wlp.GetBehavior<TowerCreateTowerModel>().Duplicate();
            createSubTower.name = "TowerCreateTowerModel_DaveKeyboardHeli";

            // 2. Tilpas det flyvende sub-tower
            var miniHeli = createSubTower.towerModel;
            miniHeli.name = "DaveKeyboardHeli";

            // Udskift både tower-display, AirUnit-display og eventuelle skjulte DisplayModels
            var keyboardDisplay = ModContent.CreatePrefabReference<DaveKeyboardHeliDisplay>();
            miniHeli.SetDisplay<DaveKeyboardHeliDisplay>();

            var airUnit = miniHeli.GetBehavior<AirUnitModel>();
            if (airUnit != null)
            {
                airUnit.display = keyboardDisplay;
            }

            foreach (var displayModel in miniHeli.GetDescendants<DisplayModel>().ToList())
            {
                displayModel.display = keyboardDisplay;
            }

            // 3. Lav pilen (2 skade + homing fra 0-0-1 Ninja, så den flyver direkte efter bloons)
            // 3. Lav pilen (2 skade, længere levetid + skarp homing)
            var dartProj = Game.instance.model.GetTower(TowerType.DartMonkey)
                .GetWeapon().projectile.Duplicate();
            dartProj.GetDamageModel().damage = 2;

            // Gør at pilen flyver meget længere, før den forsvinder
            var travel = dartProj.GetBehavior<TravelStraitModel>();
            if (travel != null)
            {
                travel.lifespan = 3f; // Standard Dart Monkey er kun ca. 0.2 sek.
                travel.speed = 350f;  // Lidt lavere/kontrolleret fart gør det nemmere at dreje skarpt
            }

            var seeking = Game.instance.model.GetTower(TowerType.NinjaMonkey, 0, 0, 1)
                .GetWeapon().projectile.GetBehavior<TrackTargetModel>().Duplicate();
            seeking.distance = 999f;               
            seeking.turnRate = 1500f;              
            seeking.constantlyAquireNewTarget = true; 
            dartProj.AddBehavior(seeking);

            var attack = miniHeli.GetAttackModel();
            attack.fireWithoutTarget = false;
            attack.range = 9999f;
            attack.attackThroughWalls = true;

            var weapon = attack.weapons[0];
            attack.weapons = new[] { weapon };
            weapon.rate = 0.1f;
            weapon.emission = new SingleEmissionModel("SingleEmissionModel_", null);
            weapon.projectile = dartProj;

            // 5. Tilføj den flyvende enhed til DaveTower
            towerModel.AddBehavior(createSubTower);
        }
    }
}