using System;
using System.Collections.Generic;
using System.Linq;

namespace XperiaRPG.Scripts.Character.Attributes
{
    public class Stat
    {
        public string Name { get; }
        public int BaseValue { get; private set; }
        public int ModifiedValue => BaseValue + Bonus;
        private int Bonus { get; set; }
        public string Description { get; set; }
        public string ShortName { get; set; }

        public Stat(string name, string shortname, int baseValue, string description)
        {
            Name = name;
            BaseValue = baseValue;
            Bonus = 0;
            Description = description;
            ShortName = shortname;
        }

        public void AddBonus(int amount) => Bonus += amount;
        public void RemoveBonus(int amount) => Bonus -= amount;
        public void SetBaseValue(int value) => BaseValue = value;

        public override string ToString() => $"{Name}: {ModifiedValue} (Base {BaseValue}, Bonus {Bonus})";
    }
    
    public class CharacterStats
    {
        private readonly Dictionary<string, Stat> _stats = new();

        public CharacterStats()
        {
            _stats["Health"] = new Stat("Health","HP", 100, "is health points");
            _stats["Strength"] = new Stat("Strength","STR", 10,"is for increasing damage for melee professions");
            _stats["Intelligence"] = new Stat("Intelligence","Int", 8,"is for increasing damage for magic professions");
            _stats["Agility"] = new Stat("Agility","Agi", 6,"is for increasing damage for ranged professions");
            _stats["Defense"] = new Stat("Defense","Def", 4,"is for increasing damage resistance");
            _stats["NatureRes"] = new Stat("Nature resistance","NaR",0,"is for increasing damage resistance against nature");
            _stats["FrostRes"] = new Stat("Frost resistance","FrR",0,"is for increasing damage resistance against frost");
            _stats["FireRes"] = new Stat("Fire resistance","FiR",0,"is for increasing damage resistance against fire");
            _stats["Luck"] = new Stat("Luck", "Lck", 0, "is for increasing luck for drop rate of items");

        }
        
        public Stat GetStat(string name) => _stats[name];

        public void ShowAll()
        {
            foreach (var stat in _stats.Values)
                Console.WriteLine($"{stat.Name}: {stat.ModifiedValue}");
        }
        
        public void Explain()
        {
            foreach (var stat in _stats.Values)
            {
                Console.WriteLine($"{stat.ShortName} - {stat.Name} - {stat.Description}");
            }
        }
        
        public double CombatLevel()
        {
            var combatLevel = _stats.Values.Sum(stat => stat.BaseValue);
            return combatLevel /= _stats.Count;
        }
    }
}
