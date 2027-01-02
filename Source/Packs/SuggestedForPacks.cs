using System.Collections.Generic;
using Verse;

namespace CruesoesScenarios.Packs;

// Makes a scenario the suggested start when one of these mods, each a mod pack's configs, is active.
public class SuggestedForPacks : DefModExtension
{
    public List<string> packageIds = new();
}
