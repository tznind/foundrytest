using System.ComponentModel;
using System.Reflection;

namespace FoundryTui.MyTools.Savegames;

internal class ListSavegamesArgs
{
    [Description("Optional filter for savegames")]
    public string Filter { get; init; }
}