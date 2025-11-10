using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using XperiaRPG.Scripts.Items;

namespace XperiaRPG.Scripts.Character.Attributes
{
    public class Recipe
    {
        public string Name { get; set; } // Name of recipe (name of Result)
        public int RequiredLevel { get; set; } // level required for crafting this recipe
        public List<ItemStack> List { get; set; } // list of items needed for making
        public Item Result { get; set; } // result of the recipe
        public int Xp { get; set; }
        public string WhatSkill { get; set; }


        public Recipe(string whatSkill,Item result, int xp, int requiredLevel, List<ItemStack> list)
        {
            WhatSkill = whatSkill;
            Name = result.Name; // name of recipe is the results name (result.name)
            List = list;
            Xp = xp;
            Result = result;
            RequiredLevel = requiredLevel;
        }
    }

    public abstract class RecipeList
    {
        public List<Recipe> List { get; set; }

        protected RecipeList() { }

        public Recipe Lookup(string name)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            return List.FirstOrDefault(a => a?.Name == name);
        }
    }

    

    public static class SkillUtils
    {
        public static void PrintCraftingMenu(string header, RecipeList recipeList)
        {
            /*
            +-COOKING------------------------------------------------------------------------+
            | (1) Cooked Shrimp(10xp) = 1x Knife 1x Trout 1x Shrimp 1x Flour                 |
            | (2) Cooked Trout(10xp) = 1x Knife 1x Trout 1x Shrimp 1x Flour                  |
            +--------------------------------------------------------------------------------+
             */
            if (recipeList.List.Count == 0) { Console.WriteLine("No recipes!"); return; }

            var i = 0;
            foreach (var recipe in recipeList.List)
            {
                
                var itemsNeeded = recipe.List.Aggregate("", (current, item) => current + $"{item.Quantity}x {item.Name} ");
                Console.Write(recipe.Result.Name + "(" + recipe.Xp + "xp)" + itemsNeeded);
                i++;
                

                Console.WriteLine("|");
            }
        }
    }

    public static class Traveling
    {
        public static void Travel(int seconds)
        {
            Console.Clear();
            for (var i = 0; i < seconds*2; i++)
            {
                Console.WriteLine($"Travel time {i/2}/{seconds} seconds");
                //Console.SetCursorPosition(0, Console.CursorTop);
                Console.SetCursorPosition(Console.CursorLeft + i, Console.CursorTop);
                Console.WriteLine("   __o ");
                Console.SetCursorPosition(Console.CursorLeft + i, Console.CursorTop);
                Console.WriteLine(" _ \\<_ ");
                Console.SetCursorPosition(Console.CursorLeft + i, Console.CursorTop);
                Console.WriteLine("(_)/(_)");

                Console.Write("-------");
                for (var j = 0; j < seconds*2; j++)
                {
                    Console.Write("-");
                }
                Console.Write("finish");

                Thread.Sleep(500);
                
                Console.Clear();
            }
        }
    }
}
