using System;
using System.Collections.Generic;
using System.Text;

namespace FoundryTui.MyTools;

internal class GameSystemToolDefinition : MyToolDefinition<GameSystemArgs>
{

    public GameSystemToolDefinition()
    {
        Name = "game";
        Description = "Get immutable information about the game background and rules";
    }

    protected override string RunImpl(GameSystemArgs args)
    {
        // TODO: from file
        const string rules = """
            The game system is 'Powered by the Apocalypse'.  Players have stats from -2 to +3. The stats are Hot, Cool, Hard, Sharp and Wierd.
            
            When the outcome of a situation is uncertain or highly charged the players makes a 'move'. This involves rolling 2d6+stat (see dice roll tool).

            The results indicate how the narrative progresses:
              - 6 or less is a failure, the same action cannot be retried and the GM makes a move.
              - 7-9 is success but complication or less choices from a list. 
              - 10+ is full success or more choices from a list.
            """;

        const string background = """
            We are playing the classic Apocalypse World post apocalyptic setting, like Mad Max.
            """;

        return args.Part switch
        {
            GamePart.Rules => $$"""
                {
                  "success": true,
                  "result": {{rules}}"
                }
                """,
            GamePart.Background => $$"""
                {
                  "success": true,
                  "result": "{{background}}"
                }
                """,
            _ => $$"""
                {
                  "success": false,
                  "result": "Unknown game part"
                }
                """
        };

    }
}