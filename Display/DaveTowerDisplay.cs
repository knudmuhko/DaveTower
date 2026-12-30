using BTD_Mod_Helper.Api.Display;
using Il2CppAssets.Scripts.Unity.Display;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DaveTower
{
    public class DaveTowerDisplay : ModTowerDisplay<DaveTower>
    {
        public override string BaseDisplay => Generic2dDisplay;

        public override bool UseForTower(params int[] tiers) => !IsParagon(tiers);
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
