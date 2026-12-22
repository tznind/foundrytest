namespace FoundryTui.MyTools.Savegames;

internal class ListSavegamesToolDefinition : MyToolDefinition<ListSavegamesArgs>
{

    public ListSavegamesToolDefinition()
    {
        Name = "list_saves";
        Description = "Returns a collection of all the unique game slot names that have been saved so far";
    }

    protected override string RunImpl(ListSavegamesArgs args)
    {
        var d = new DirectoryInfo(Constants.SavegameDirectory);

        if(d.Exists)
        {
            var files = d.GetFiles().Where(f => string.IsNullOrWhiteSpace(args.Filter) || f.Name.Contains(args.Filter));
            return $$"""
                {
                  "success": true,
                  "result": [{{string.Join(',', files.Select(f => '"' + f.Name + '"').ToArray())}}]
                }
                """;
        }
        var d1 = Random.Shared.Next(1, 7);
        var d2 = Random.Shared.Next(1, 7);

        return $$"""
                {
                  "success": true,
                  "result": "[]"
                }
                """;
    }
}