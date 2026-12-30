using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Emissions;
using Il2CppAssets.Scripts.Models.TowerSets;

namespace DaveTower
{
    public class DaveMiniTower : ModTower
    {
        public override TowerSet TowerSet => TowerSet.Primary;
        public override string BaseTower => TowerType.DartMonkey;
        public override int Cost => 0;
        public override bool DontAddToShop => true;

        public override string DisplayName => "Mini Dave";
        public override string Icon => "DaveMiniSpawner-Icon";      // Ret hvis din PNG hedder noget andet
        public override string Portrait => "DaveMiniTowerDisplay";   // Ret hvis din PNG hedder noget andet

        public override int TopPathUpgrades => 0;
        public override int MiddlePathUpgrades => 0;
        public override int BottomPathUpgrades => 0;

        public override void ModifyBaseTowerModel(TowerModel towerModel)
        {
            towerModel.isSubTower = true;
            towerModel.dontDisplayUpgrades = true;
            towerModel.ApplyDisplay<DaveMiniTowerDisplay>();

            // 2 pile i sekundet (rate = 0.5)
            var attack = towerModel.GetAttackModel();
            var weapon = attack.weapons[0];
            weapon.rate = 0.5f;
            weapon.emission = new SingleEmissionModel("SingleEmissionModel_", null);
        }
    }
}