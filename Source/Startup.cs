using HarmonyLib;
using Verse;

namespace CruesoesScenarios;

[StaticConstructorOnStartup]
public static class Startup
{
    static Startup()
    {
        new Harmony("cruesoe.scenarios").PatchAll(typeof(Startup).Assembly);
    }
}
