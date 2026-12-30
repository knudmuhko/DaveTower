using BTD_Mod_Helper;
using Il2CppAssets.Scripts.Models;
using Il2CppAssets.Scripts.Models.Towers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DaveTower
{
    public class DaveGaard : BloonsTD6Mod
    {

        public override void OnApplicationStart()
        {
            ModHelper.Msg<DaveGaard>("DaveGaard loaded!");
        }
    }
}
