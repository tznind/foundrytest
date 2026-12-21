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

        List<IMyToolDefinition> tools =
        [
            new FileWriteToolDefinition
            {
                Name = "write_file",
                Description = "A tool for writing text output to file system.",
            }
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
}
