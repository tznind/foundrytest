using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.AI;
using System.Text.Json;

namespace FoundryTui.MyTools
{
    abstract class MyToolDefinition<T> : IMyToolDefinition
    {
        public string Name { get; init; }
        public string Description { get; init; }

        public string GenerateSchema()
        {
            var schema = AIJsonUtilities.CreateJsonSchema(typeof(T));

            var schemaJson = JsonSerializer.Serialize(schema);

            return schemaJson;
        }

        public string Run(ToolCallItem ritem)
        {
            var args = JsonSerializer.Deserialize<T>(ritem.Arguments, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return RunImpl(args!);
        }
        protected abstract string RunImpl(T args);
    }
}