namespace FoundryTui.MyTools;

internal class RollDiceToolDefinition : MyToolDefinition<RollDiceArgs>
{

    public RollDiceToolDefinition()
    {
        Name = "roll_dice";
        Description = "Roll 2d6 + Modifier";
    }

    protected override string RunImpl(RollDiceArgs args)
    {
        var d1 = Random.Shared.Next(1, 7);
        var d2 = Random.Shared.Next(1, 7);

        return $$"""
                {
                  "success": true,
                  "result": "{{d1 + d2 + args.Modifier}}"
                }
                """;
    }
}