using HarmonyLib;
using Il2Cpp;

namespace CartItemStacker;

[HarmonyPatch(typeof(SFPBox), "ReturnSFPDirectly")]
internal static class ModuleTrayReturnModulePatch
{
	private static void Prefix(SFPBox __instance)
	{
		if (TrolleyContext.LayoutEnabled)
		{
			ModuleTrayLayout.BeforeModuleChange(__instance);
		}
	}

	private static void Postfix(SFPBox __instance, bool __result)
	{
		if (TrolleyContext.LayoutEnabled && __result)
		{
			ModuleTrayLayout.ScheduleArrange(__instance, "module returned");
		}
	}
}
