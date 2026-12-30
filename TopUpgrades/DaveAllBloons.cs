using BTD_Mod_Helper.Api.Towers;
using Il2Cpp;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Weapons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UnityEngine.ExpressionEvaluator;

namespace DaveTower
{
    public class DaveAllBloons : ModUpgrade<DaveTower>
    {
        public override int Path => TOP;
        public override int Tier => 2;
        public override int Cost => 1000;
        public override int Priority => 1;

        public override string Description => "Can pop all bloon types.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            foreach (var damageModel in towerModel.GetDescendants<DamageModel>().ToList())
            {
                damageModel.immuneBloonProperties = BloonProperties.None;
            }
            towerModel.AddBehavior(new OverrideCamoDetectionModel("OverrideCamoDetectionModel_", true));
        }
    }
}
