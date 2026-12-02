using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace PerspectiveShift
{
    [HarmonyPatch(typeof(Selector), nameof(Selector.SelectorOnGUI))]
    public static class Selector_SelectorOnGUI_Patch
    {
        public static bool Prefix(Selector __instance)
        {
            if (State.SleepHidesMap)
            {
                __instance.dragBox.active = false;
                if (Event.current.type != EventType.MouseDown) return true;
                Event.current.Use();
                return false;
            }

            if (Find.Targeter.IsTargeting) return true;
            if (!State.IsActive || State.Avatar == null) return true;

            return !State.Avatar.HandleSelectorClick();
        }
    }
}
