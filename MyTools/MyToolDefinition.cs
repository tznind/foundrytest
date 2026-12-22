using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoundryTui.MyTools;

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
        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            var args = JsonSerializer.Deserialize<T>(ritem.Arguments,options);

            return RunImpl(args!);

        }
        catch(Exception ex)
        {
            string msg = ex.InnerException?.Message ?? ex.Message;

            return $$"""
                {
                  "success": false,
                  "result": "{{msg}}"
                }
                """;
        }
    }
    protected abstract string RunImpl(T args);
}