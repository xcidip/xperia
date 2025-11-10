using XperiaRPG.Scripts.UI;

namespace XperiaRPG.Scripts.Character.Attributes
{
    public class AttBonus
    {
        public string Name { get; set; }
        public int Amount { get; set; }
        public string Unit { get; set; }

        public AttBonus(string name, int amount,string unit)
        {
            Unit = unit;   
            Name = name;
            Amount = amount;
        }

        public string Bonus()
        {
            var symbol = "+";
            if (Amount < 0) symbol = "";
            var text = symbol + Amount + " " + Unit + " to " + Name;
            return text;
        }
    }
}