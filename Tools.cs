using System;
using System.Collections.Generic;
using System.Text;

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
    }
}
