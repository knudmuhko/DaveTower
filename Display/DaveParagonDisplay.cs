using BTD_Mod_Helper.Api.Display;
using Il2CppAssets.Scripts.Unity.Display;
using UnityEngine;

namespace DaveTower
{
    public class DaveParagonDisplay : ModTowerDisplay<DaveTower>
    {
        public override string BaseDisplay => Generic2dDisplay;
        public override int ParagonDisplayIndex => 0;

        public override bool UseForTower(params int[] tiers) => IsParagon(tiers);

        public override void ModifyDisplayNode(UnityDisplayNode node)
        {
            Set2DTexture(node, Name);

            var spriteRenderer = node.GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.transform.localPosition = new Vector3(0, 5f, 0);
                spriteRenderer.sortingOrder = 10;
            }
        }
    }
}