using HarmonyLib;
using Il2Cpp;

namespace CartItemStacker;

[HarmonyPatch(typeof(SFPBox), "InteractOnClick")]
internal static class ModuleTrayNativeInteractionPatch
{
	private readonly struct InteractionState
	{
		internal readonly int Count;

		internal readonly SFPModule HeldModule;

		internal InteractionState(int count, SFPModule heldModule)
		{
			Count = count;
			HeldModule = heldModule;
		}
	}

	private static bool Prefix(SFPBox __instance, out InteractionState __state)
	{
		ModuleTrayLayout.TryGetModule(DynamicTargetAllocator.GetHeldObject(), out var module);
		__state = new InteractionState(ModuleTrayLayout.CountModules(__instance), module);
		if (TrolleyContext.LayoutEnabled)
		{
			ModuleTrayLayout.BeforeModuleChange(__instance);
		}
		return true;
	}

	private static void Postfix(SFPBox __instance, InteractionState __state)
	{
		if (TrolleyContext.LayoutEnabled && ModuleTrayLayout.CountModules(__instance) != __state.Count)
		{
			if ((object)__state.HeldModule != null)
			{
				ModuleTrayLayout.ScheduleArrangeAfterModuleArrival(__instance, __state.HeldModule, "native tray interaction");
			}
			else
			{
				ModuleTrayLayout.ScheduleArrange(__instance, "native tray interaction");
			}
		}
	}
}
