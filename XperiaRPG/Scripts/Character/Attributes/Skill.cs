using System;
using System.Collections.Generic;
using XperiaRPG.Scripts.UI;

namespace XperiaRPG.Scripts.Character.Attributes
{
    public class Skill
    {
        public string Name { get; }
        private int PreviousLevel { get; set; }

        private int Level { get; set; }

        private int _xp;
        public int Xp
        {
            get => _xp;
            set
            {
                _xp += value;
                Level = ExperienceUtil.GetLevelFromXp(_xp);

                // if the level is increased play new level screen
                if (Level <= PreviousLevel) return;
                Cutscenes.NewLevel(Name, Level);
                PreviousLevel = Level;
            }
        }
        public int ModifiedLevel => Level + Bonus;
        private int Bonus { get; set; }
        public string Description { get; }

        public Skill(string name, string description)
        {
            Name = name;
            Bonus = 0;
            Xp = 0;
            Description = description;
        }

        public void AddBonus(int amount) => Bonus += amount;
        public void RemoveBonus(int amount) => Bonus -= amount;
        public void AddXp(int amount) => Xp += amount;

        public override string ToString() => $"{Name}: {ModifiedLevel} (Base {Level}, Bonus {Bonus})";
    }

    
    
    public class Skills
    {
        private readonly Dictionary<string, Skill> _skills = new();
        private List<Skill> List { get; } = new()
        {
            new Skill("Player level", "is used for overcoming gear, weapon,... requirements"),
                
            new Skill("Cooking", "is for cooking food that could heal you out of combat"),
            new Skill("Alchemy", "is about making potions"),
            new Skill("Leatherworking", "is used for creating leather items"),
            new Skill("Tailoring", "is used crafting cloth gear"),
            new Skill("Smithing", "is used crafting plate gear and weapons"),
                
            new Skill("Fishing", "is pretty self explanatory, you can also cook the fish"),
            new Skill("Herbalism", "is about gathering plants and flowers for alchemy"),
            new Skill("Mining","is used for getting resources"),
            new Skill("Skinning","is used for getting leather from animals for leatherworking"),
            new Skill("Slayer", "is about being a mercenary slaying monsters "),
                
            new Skill("Bartering", "is about trading with money"),
            new Skill("Seduction", "is about seducing people for profit"),
            new Skill("Traveling", "is about increasing travel speed"),
        };

        public void ShowAll()
        {
            foreach (var stat in _skills.Values)
                Console.WriteLine($"{stat.Name}: {stat.ModifiedLevel}");
        }
        
        public void Explain()
        {
            foreach (var stat in _skills.Values)
            {
                Console.WriteLine($"{stat.Name} - {stat.Description}");
            }
        }
    }

}