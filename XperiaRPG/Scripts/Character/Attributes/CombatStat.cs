using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using XperiaRPG.Scripts.Misc;
using XperiaRPG.Scripts.UI;

namespace XperiaRPG.Scripts.Character.Attributes
{
    public class CombatStatList
    {
        private List<CombatStat> List {get;}

        public CombatStatList(CharacterStats stats)
        {
            List = new List<CombatStat>
            {
                new CombatStat("Evasion","Evs", 0, 0, ""), //todo count depending on enemy stats
                new CombatStat("MaxDmg","Max",yourStats.Lookup(mainStat).Points, 0, ""), // todo count max damage from stats
                new CombatStat("MinDmg","Min",yourStats.Lookup(mainStat).Points * 0.2, 0, ""), // 1/5 of max dmg
            };
        }
    }
}
