using Betalgo.Ranul.OpenAI.ObjectModels.RequestModels;
using Microsoft.AI.Foundry.Local;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace FoundryTui
{
    internal class Tools
    {

        internal IEnumerable<IMyToolDefinition> GetDefinitions()
        {
            yield return new MyToolDefinition<FileWriteArgs>
            {
                Name = "write_file",
                Description = "A tool for writing text output to file system.",
            };
        }

        internal string Run(ToolCallItem ritem)
        {
            var args = JsonSerializer.Deserialize<FileWriteArgs>(ritem.Arguments,new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            File.WriteAllText(args.Path, args.Contents);
            
            var fi = new FileInfo(args.Path);


            return $$"""
                {
                  "success": true,
                  "path": "{{args.Path}}",
                  "bytesWritten": {{fi.Length}}
                }
                """;
        }
    }
}
