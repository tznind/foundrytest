namespace FoundryTui.MyTools.Savegames;

internal class LoadSavegameToolDefinition : MyToolDefinition<LoadArgs>
{
    public LoadSavegameToolDefinition()
    {
        Name = "load_saves";
        Description = "Reads the contents of a saved game, this will include freetext saved by the agent that ran the game sufficient to resume the game.";
    }

    protected override string RunImpl(LoadArgs args)
    {
        var d = new DirectoryInfo("savegames");

        if (d.Exists)
        {
            var f = d.GetFiles().SingleOrDefault(f => f.Name.Equals(args.GameId));

            if(f != null && File.Exists(f.FullName))
            {
                var contents = File.ReadAllText(f.FullName);
                return $$"""
                        {
                          "success": true,
                          "result": "{{contents}}"
                        }
                        """;
            }
        }

        return $$"""
            {
              "success": false,
              "result": "Could not find file"
            }
            """;
    }
}
