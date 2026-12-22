using FoundryTui.MyTools.Savegames;
using Microsoft.AI.Foundry.Local;

namespace FoundryTui.MyTools;

internal class Tools
{

    List<IMyToolDefinition> tools =
    [
        new RollDiceToolDefinition(),
        new GameSystemToolDefinition(),
        new ListSavegamesToolDefinition(),
        new CreateSavegameToolDefinition(),
        new LoadSavegameToolDefinition()
    ];

    internal IEnumerable<IMyToolDefinition> GetDefinitions()
    {
        return tools;
    }

    internal string Run(ToolCallItem ritem)
    {
        var match = tools.FirstOrDefault(t => string.Equals(t.Name,ritem.Name, StringComparison.InvariantCultureIgnoreCase));

        if(match == null)
        {
            return $$"""
                {
                  "success": false,
                  "result": "Tool not found"
                }
                """;
        }
    

        return match.Run(ritem);
    }
}
