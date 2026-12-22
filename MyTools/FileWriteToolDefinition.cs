namespace FoundryTui.MyTools;

internal class FileWriteToolDefinition: MyToolDefinition<FileWriteArgs>
{
    public FileWriteToolDefinition()
    {
        Name = "write_file";
        Description = "A tool for writing text output to file system.";
    }
    protected override string RunImpl(FileWriteArgs args)
    {
        try
        {

            var fi = new FileInfo(args.Path);


            File.WriteAllText(args.Path, args.Contents);


            return $$"""
            {
              "success": true,
              "path": "{{args.Path}}",
              "bytesWritten": {{fi.Length}}
            }
            """;
        }
        catch(Exception ex)
        {
            return $$"""
            {
              "success": false,
              "path": "{{args.Path}}",
              "bytesWritten": 0,
              "error":"{{ex.Message}}"
            }
            """;
        }
    }
}