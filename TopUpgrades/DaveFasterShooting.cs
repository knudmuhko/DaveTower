using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2Cpp;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using static UnityEngine.ExpressionEvaluator;

namespace DaveTower
{
    public class DaveFasterShooting : ModUpgrade<DaveTower>
    {
        public override int Path => TOP;
        public override int Tier => 1;
        public override int Cost => 500;
        public override int Priority => 1;

        public override string Description => "Fires twice as fast.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            foreach (WeaponModel weapon in towerModel.GetWeapons())
            {
                weapon.rate *= 0.5f;
            }
        }
    }
}
