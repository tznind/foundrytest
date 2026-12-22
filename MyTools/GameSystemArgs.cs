using System.ComponentModel;

namespace FoundryTui.MyTools;

internal class GameSystemArgs
{

    [Description("The part of the game to get, Rules or Background")]
    public required GamePart Part { get; set; }
}
