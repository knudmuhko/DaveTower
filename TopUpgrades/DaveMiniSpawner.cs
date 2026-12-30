using System.Linq;
using BTD_Mod_Helper.Api;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons.Behaviors;
using Il2CppAssets.Scripts.Unity;

namespace DaveTower.MiddleUpgrades
{
    public class DaveMiniSpawner : ModUpgrade<DaveTower>
    {
        public override int Path => Top;
        public override int Tier => 4;
        public override int Cost => 5000;

        public override string Description => "Every 2 seconds, deploys a mini DaveTower for 10 seconds that fires 2 darts per second.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            // 1. Kopiér selve spawner-angrebet fra 1-0-0 Engineer Monkey
            var engineer = Game.instance.model.GetTower(TowerType.EngineerMonkey, 1, 0, 0);
            var spawnerAttack = engineer.GetAttackModels()
                .First(a => a.GetDescendants<CreateTowerModel>().Any())
                .Duplicate();

            spawnerAttack.name = "AttackModel_DaveMiniSpawner";
            spawnerAttack.weapons[0].rate = 2f; // 1 ny Mini Dave hvert 2. sekund

            // 2. Hent vores eget Mini Dave-tårn (ingen Sentry-kanon)
            var miniDave = Game.instance.model.GetTowerFromId(ModContent.TowerID<DaveMiniTower>()).Duplicate();

            // 3. Lån kun sub-tower-indstillinger fra Engineer's Sentry
            var createTowers = spawnerAttack.GetDescendants<CreateTowerModel>().ToList();
            var sentry = createTowers[0].tower;

            var expire = sentry.GetBehavior<TowerExpireModel>();
            if (expire != null)
            {
                var miniExpire = expire.Duplicate();
                miniExpire.lifespan = 10f; // Forsvinder efter 10 sekunder
                miniDave.AddBehavior(miniExpire);
            }

            var creditPops = sentry.GetBehavior<CreditPopsToParentTowerModel>();
            if (creditPops != null)
            {
                miniDave.AddBehavior(creditPops.Duplicate());
            }

            if (sentry.footprint != null)
            {
                miniDave.footprint = sentry.footprint.Duplicate();
            }
            miniDave.radius = sentry.radius;

            // 4. Udskift Sentry med Mini Dave i spawneren
            foreach (var createTower in createTowers)
            {
                createTower.tower = miniDave;
            }

            // 5. Peg filteret på Mini Daves baseId, så loftet på 5 aktive tårne stadig virker
            foreach (var filter in spawnerAttack.GetDescendants<SubTowerFilterModel>().ToList())
            {
                filter.baseSubTowerId = miniDave.baseId;
                filter.maxNumberOfSubTowers = 5;
            }

            towerModel.AddBehavior(spawnerAttack);
        }
    }
}