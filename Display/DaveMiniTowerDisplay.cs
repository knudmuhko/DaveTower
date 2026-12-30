using BTD_Mod_Helper.Api.Display;
using Il2CppAssets.Scripts.Unity.Display;
using UnityEngine;

namespace DaveTower
{
    public class DaveMiniTowerDisplay : ModDisplay
    {
        public override string BaseDisplay => Generic2dDisplay;

        public override void ModifyDisplayNode(UnityDisplayNode node)
        {
            Set2DTexture(node, Name); // Skru tallet op for mindre mini-tårn, ned for større

            var spriteRenderer = node.GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.transform.localPosition = new Vector3(0, 5f, 0);
                spriteRenderer.sortingOrder = 9;
            }
        }
    }
}