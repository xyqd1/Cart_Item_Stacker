using System;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

[HarmonyPatch(typeof(TrolleyLoadingBay._ParentTheObjectWithDelay_d__10), "MoveNext")]
internal static class TrolleyNativeColliderEnablePatch
{
	private static void Postfix(TrolleyLoadingBay._ParentTheObjectWithDelay_d__10 __instance, bool __result)
	{
		if (!TrolleyContext.LayoutEnabled || __instance == null || !__result || __instance.__1__state != 2)
		{
			return;
		}
		try
		{
			UsableObject uo = __instance.uo;
			if ((object)uo == null || uo.objectInHands || !uo.isOnTrolley)
			{
				return;
			}
			if (TrolleyTargetPatch.ReassertStagedLoadSuppression(uo))
			{
				ModSettings.Debug("Native collider-enable hook kept staged load item '" + uo.name + "' suppressed until reconstruction completes.");
				return;
			}
			if (IncomingCargoIsolation.IsSuppressed(uo))
			{
				IncomingCargoIsolation.Reassert(uo);
				return;
			}
			Collider component = uo.GetComponent<Collider>();
			if ((object)component != null && component.enabled)
			{
				int value = TrolleyPhysicsIsolation.Reassert(uo);
				ModSettings.Debug($"Native collider-enable hook reasserted {value} trolley pair(s) for '{uo.name}' before the next physics step.");
			}
		}
		catch (Exception ex)
		{
			Melon<Mod>.Logger.Warning("Native collider-enable hook failed safely: " + ex.Message);
		}
	}
}
