using Microsoft.Extensions.AI;
using System.Text.Json;

namespace FoundryTui
{
    public interface IMyToolDefinition
    {
        public string Name { get;}
        public string Description { get; }

        public string GenerateSchema();
    }

    internal class MyToolDefinition<T> : IMyToolDefinition
    {
        public string Name { get; init; }
        public string Description { get; init; }

        public string GenerateSchema()
        {
            var schema = AIJsonUtilities.CreateJsonSchema(typeof(T));

            var schemaJson = JsonSerializer.Serialize(schema);

            return schemaJson;
        }
    }
}