using Microsoft.AI.Foundry.Local;

namespace FoundryTui.MyTools
{
    public interface IMyToolDefinition
    {
        public string Name { get;}
        public string Description { get; }

        public string GenerateSchema();
        string Run(ToolCallItem ritem);
    }
}