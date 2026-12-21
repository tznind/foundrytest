namespace FoundryTui.MyTools
{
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

    internal class RollDiceToolDefinition: MyToolDefinition<RollDiceArgs>
    {

        public RollDiceToolDefinition()
        {
            Name = "roll_dice";
            Description = "Roll 2d6 + Modifier. 6 or less is a failure, the same action cannot be retried and the GM makes a move. 7-9 is success but complication or less choices from a list. 10+ is full success or more choices from a list. If a skill has explicit results for the roll use those instead";
        }

        protected override string RunImpl(RollDiceArgs args)
        {
            var d1 = Random.Shared.Next(1, 7);
            var d2 = Random.Shared.Next(1, 7);

            return $$"""
                {
                  "success": true,
                  "result": "{{ d1+d2+args.Modifier}}"
                }
                """;
        }
    }
}