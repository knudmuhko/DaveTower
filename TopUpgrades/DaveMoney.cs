using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Unity;

namespace DaveTower.MiddleUpgrades
{
    public class DaveMoney : ModUpgrade<DaveTower>
    {
        public override int Path => Top;
        public override int Tier => 5; 
        public override int Cost => 50000;

        public override string Description => "Generates $10,000 at the end of every round.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var merchantman = Game.instance.model.GetTower(TowerType.MonkeyBuccaneer, 0, 0, 3);
            var cashBonus = merchantman.GetBehavior<PerRoundCashBonusTowerModel>().Duplicate();

            cashBonus.name = "PerRoundCashBonusTowerModel_DaveMoney";
            cashBonus.cashPerRound = 10000f;

            towerModel.AddBehavior(cashBonus);
        }
    }
}