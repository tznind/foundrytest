using System.ComponentModel;

namespace FoundryTui.MyTools.Savegames
{
    internal class LoadArgs
    {
        [Description("Unique string identifying the game save slot to fetch contents of")]
        public required string GameId { get; init; }
    }
}
