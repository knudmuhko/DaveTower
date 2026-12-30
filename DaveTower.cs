global using BTD_Mod_Helper.Extensions;
using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.Towers;
using DaveTower;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using Il2CppAssets.Scripts.Models.TowerSets;
using MelonLoader;

[assembly: MelonInfo(typeof(DaveGaard), ModHelperData.Name, ModHelperData.Version, ModHelperData.RepoOwner)]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6")]
[assembly: MelonGame("Ninja Kiwi", "BloonsTD6-Epic")]

namespace DaveTower;

public class DaveTower : ModTower
{
    public override TowerSet TowerSet => TowerSet.Magic;

    public override string BaseTower => TowerType.SuperMonkey;

    public override int Cost => 1000;

    public override int TopPathUpgrades => 5;
    public override int MiddlePathUpgrades => 5;
    public override int BottomPathUpgrades => 5;
    public override ParagonMode ParagonMode => ParagonMode.Base555;

    public override void ModifyBaseTowerModel(TowerModel towerModel)
    {
        WeaponModel weapon = towerModel.GetAttackModel().weapons[0];
        weapon.projectile.GetDamageModel().damage = 1;
        weapon.rate = 0.5f;
        weapon.projectile.pierce = 2;
    }
}