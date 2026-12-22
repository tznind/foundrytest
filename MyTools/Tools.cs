using Microsoft.AI.Foundry.Local;

namespace FoundryTui.MyTools;

internal class Tools
{

    List<IMyToolDefinition> tools =
    [
        new RollDiceToolDefinition(),
        new GameSystemToolDefinition()
    ];

    internal IEnumerable<IMyToolDefinition> GetDefinitions()
    {
        return tools;
    }

    internal string Run(ToolCallItem ritem)
    {
        var match = tools.FirstOrDefault(t => string.Equals(t.Name,ritem.Name, StringComparison.InvariantCultureIgnoreCase));
        return match.Run(ritem);
    }
}
