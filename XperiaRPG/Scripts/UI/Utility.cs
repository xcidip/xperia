using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using XperiaRPG.Scripts.Character.Player;
using XperiaRPG.Scripts.Character.Player.CharacterCreation;
using XperiaRPG.Scripts.Misc;
using Console = System.Console;

namespace XperiaRPG.Scripts.UI
{
    public static class Utility
    {
        public static void PrintQuestLog(List<Quest> List)
        {
            foreach (var quest in List)
            {
                // display only unifinished quests
                if (quest.State != "started" && quest.State != "undelivered") continue;
                
                Console.WriteLine($"Name: {quest.Name}\nDescription: {quest.Description} \nFrom: {quest.FromWho} \nMinLevel: {quest.MinLevel} RecommendedLvl {quest.RecommendedLevel} \nState: {quest.State}");

                Console.WriteLine("Objectives:");
                foreach (var objective in quest.Objectives)
                {
                    switch (objective)
                    {
                        case KillObjective killObjective:
                            Console.Write("\tKill these: ");
                            Console.WriteLine($"{killObjective.HowManyToKill}x {killObjective.EnemyToKill}");
                            break;
                        case GatherObjective gatherObjective:
                            Console.Write("\tBring me this: ");
                            Console.WriteLine($"{gatherObjective.ItemStack.Quantity}x {gatherObjective.ItemStack.Name}");
                            break;
                        case DeliveryObjective deliveryObjective:
                            Console.Write("\tDeliver these: ");
                            Console.WriteLine($"{deliveryObjective.ItemStack.Quantity}x {deliveryObjective.ItemStack.Name} to {deliveryObjective.DeliverTo}");
                            break;
                        case SearchObjective searchObjective:
                            Console.Write("\tFind this person: ");
                            Console.WriteLine($"{searchObjective.WhoToFind}");
                            break;
                    }                     
                }
                Console.WriteLine("Reward: ");
                if (quest.Reward.Items != null)
                {
                    Console.WriteLine("Items: ");
                    foreach (var item in quest.Reward.Items)
                    {
                        Console.WriteLine($"\t\t{item.Quantity}x {item.Name}");
                    }
                }

                if (quest.Reward.AttBonuses == null) continue;
                Console.WriteLine("\tAttribute bonuses: ");
                foreach (var attBonus in quest.Reward.AttBonuses)
                {
                    Console.WriteLine($"\t\t+{attBonus.Amount} {attBonus.Unit} to {attBonus.Name}");
                }

            }
        }

        public static PlayerSetting PrintCharacterCreationSetting(ChoiceList choiceList, string format)
        {
            var list = choiceList.List;
            var length = list.Count;

            var i = 1;
            foreach (var choice in list)
            {
                string bonus = null;
                if (choice.AttBonus != null)
                {
                    bonus = choice.AttBonus.Bonus();
                }

                Console.Write($"{"(" + i + ")",-4}");
                Console.WriteLine(format,
                    choice.Name, //0 Name
                    bonus, //1 Attribute Bonus
                    choice.ArmorType + " armor", //2 Type of armor
                    choice.Value * 100 + "%", //3 DifficultyValue
                    choice.Description, //4 Description
                    choice.Lore, //5 Lore
                    choice.HowToPlay //6 how to play
                );
                i++;
            }

            var action = Choice.NumberRangeValidation(1, length);
            for (var j = 0; j < length; j++)
            {
                if (action == j + 1)
                {
                    return list[j];
                }
            }

            return null;
        }
        
    }
}