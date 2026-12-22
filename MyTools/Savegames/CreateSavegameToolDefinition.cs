namespace FoundryTui.MyTools.Savegames;

internal class CreateSavegameToolDefinition : MyToolDefinition<SaveArgs>
{
    public CreateSavegameToolDefinition()
    {
        Name = "create_save";
        Description = "Saves freetext to the given saved game file, should be sufficient information to continue the game - does not have to be exhaustive.";
    }

    protected override string RunImpl(SaveArgs args)
    {
        var d = new DirectoryInfo(Constants.SavegameDirectory);

        if (!d.Exists)
        {
            d.Create();
        }

        var filename = Path.GetFileName(args.GameId);

        File.WriteAllText(Path.Combine(d.FullName, filename), args.Content);


        return $$"""
                    {
                        "success": true,
                        "result": "File saved"
                    }
                    """;
    }
}