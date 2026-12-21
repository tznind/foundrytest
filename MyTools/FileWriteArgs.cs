using System.ComponentModel;

namespace FoundryTui.MyTools
{
    internal class FileWriteArgs
    {
        [Description("The absolute path to the file to write")]
        public required string Path { get; set; }

        [Description("What to write to the file")]
        public required string Contents { get; set; }
    }
}