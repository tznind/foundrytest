namespace FoundryTui
{
    internal class FileWriteToolDefinition: MyToolDefinition<FileWriteArgs>
    {
        protected override string RunImpl(FileWriteArgs args)
        {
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