using HarmonyLib;
using Verse;

namespace PerspectiveShift
{
    [HarmonyPatch(typeof(MouseoverReadout), nameof(MouseoverReadout.MouseoverReadoutOnGUI))]
    public static class MouseoverReadout_MouseoverReadoutOnGUI_Patch
    {
        public static bool Prefix() => !State.SleepHidesMap;
    }

    [HarmonyPatch(typeof(TooltipGiverList), nameof(TooltipGiverList.DispenseAllThingTooltips))]
    public static class TooltipGiverList_DispenseAllThingTooltips_Patch
    {
        public static bool Prefix() => !State.SleepHidesMap;
    }

    [HarmonyPatch(typeof(EnvironmentStatsDrawer), nameof(EnvironmentStatsDrawer.EnvironmentStatsOnGUI))]
    public static class EnvironmentStatsDrawer_EnvironmentStatsOnGUI_Patch
    {
        public static bool Prefix() => !State.SleepHidesMap;
    }
}
