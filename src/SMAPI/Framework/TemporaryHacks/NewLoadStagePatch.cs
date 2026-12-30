// This temporary patch adds support to Stardew Valley 1.6.15 for the new LoadStage.ClientSynced
// 
// This will be removed for Stardew Valley 1.6.16, which will have a hook for this already.

#if !STARDEW_1_6_16
using System;
using System.Reflection;
using HarmonyLib;
using StardewModdingAPI.Enums;

internal static class NewLoadStagePatch
{
    private static Action<LoadStage>? TriggerLoadStage;

    public static void Apply(Action<LoadStage> onLoad)
    {
        TriggerLoadStage = onLoad;

        var harmony = new Harmony("NewLoadStagePatch");
        harmony.Patch(
            original: typeof(StardewValley.Network.Client)
                .GetMethod("setUpGame", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance),
            prefix: new HarmonyMethod(typeof(NewLoadStagePatch), nameof(TriggerNewLoadStagePatch))
        );
    }

    private static void TriggerNewLoadStagePatch()
    {
        TriggerLoadStage?.Invoke(LoadStage.ClientSynced);
    }
}
#endif
