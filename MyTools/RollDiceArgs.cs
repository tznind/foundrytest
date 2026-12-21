using System.ComponentModel;

namespace FoundryTui.MyTools
{
    internal class RollDiceArgs
    {
        [Description("The modifier to the dice roll typically -2 to +3.  A stat e.g. Cool, Hard, Hot, Sharp, Wierd")]
        public required int Modifier { get; set; }
    }
}