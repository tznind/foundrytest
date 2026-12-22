using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace FoundryTui.MyTools.Savegames
{
    internal class SaveArgs
    {
        [Description("Unique string identifying the game save slot")]
        public required string GameId { get; init; }

        [Description("Freetext information you want to store (replaces any existing data in the slot). Should be sufficient information to continue the game - does not have to be exhaustive")]
        public required string Content { get; init; }
    }
}
