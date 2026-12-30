using System.Linq;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Il2Cpp;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Filters;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Unity;

namespace DaveTower.BottomUpgrades
{
    public class DaveGluuuueeeee : ModUpgrade<DaveTower>
    {
        public override int Path => Bottom;
        public override int Tier => 5;
        public override int Cost => 20000;

        public override string Description => "Adds a glue gun that deals 50 damage and slows MOAB-class bloons.";

        public override void ApplyUpgrade(TowerModel towerModel)
        {
            var moabGlue = Game.instance.model.GetTower(TowerType.GlueGunner, 0, 0, 3);
            var glueAttack = moabGlue.GetAttackModel().Duplicate();

            glueAttack.name = "AttackModel_DaveGlueGun";
            glueAttack.range = towerModel.range;

            // Lad både angrebet og projektilet ramme Camo (f.eks. DDTs)
            foreach (var filter in glueAttack.GetDescendants<FilterInvisibleModel>().ToList())
            {
                filter.isActive = false;
            }

            var weapon = glueAttack.weapons[0];
            weapon.rate = 0.2f;
            var proj = weapon.projectile;

            // Giv 50 skade og fjern Lead-immunitet (så Lead og DDTs også rammes)
            var damageModel = Game.instance.model.GetTower(TowerType.DartMonkey)
                .GetWeapon().projectile.GetDamageModel().Duplicate();
            damageModel.damage = 50;
            //damageModel.immuneBloonProperties = BloonProperties.None;
            proj.AddBehavior(damageModel);

            // Fjern MOAB-begrænsningen fra 0-0-3, så din multiplier og lifespan gælder fuldt ud
            proj.RemoveBehaviors<SlowModifierForTagModel>();

            var slow = proj.GetBehavior<SlowModel>();
            if (slow != null)
            {
                slow.multiplier = 0.25f; // 25% fart (meget tydelig slow; skru evt. op til 0.5f senere)
                slow.lifespan = 10f;
                slow.layers = 999;       // Holder limen på, selvom flere lag popper på én gang
            }

            towerModel.AddBehavior(glueAttack);
        }
    }
}