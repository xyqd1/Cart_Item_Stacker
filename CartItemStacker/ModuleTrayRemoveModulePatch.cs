using HarmonyLib;
using Il2Cpp;

namespace CartItemStacker;

[HarmonyPatch(typeof(SFPBox), "RemoveSFPFromBox")]
internal static class ModuleTrayRemoveModulePatch
{
	private static void Prefix(SFPBox __instance)
	{
		if (TrolleyContext.LayoutEnabled)
		{
			ModuleTrayLayout.BeforeModuleChange(__instance);
		}
	}

	private static void Postfix(SFPBox __instance)
	{
		if (TrolleyContext.LayoutEnabled)
		{
			ModuleTrayLayout.ScheduleArrange(__instance, "module removed");
		}
	}
}
