using System;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;

namespace CartItemStacker;

[HarmonyPatch(typeof(TrolleyLoadingBay), "InteractOnClick")]
internal static class TrolleyClickPatch
{
	private readonly struct ClickState
	{
		internal readonly int Used;

		internal readonly UsableObject Held;

		internal readonly bool ModuleRouting;

		internal ClickState(int used, UsableObject held, bool moduleRouting = false)
		{
			Used = used;
			Held = held;
			ModuleRouting = moduleRouting;
		}
	}

	private static int CountUsed(TrolleyLoadingBay bay)
	{
		Il2CppStructArray<int> il2CppStructArray = bay?.usedPositions;
		if (il2CppStructArray == null)
		{
			return -1;
		}
		int num = 0;
		for (int i = 0; i < il2CppStructArray.Length; i++)
		{
			if (il2CppStructArray[i] != 0)
			{
				num++;
			}
		}
		return num;
	}

	private static bool Prefix(TrolleyLoadingBay __instance, out ClickState __state)
	{
		TrolleyTargetPatch.ScheduleDisableIfRequested();
		UsableObject usableObject = (TrolleyContext.LayoutEnabled ? DynamicTargetAllocator.GetHeldObject() : null);
		__state = new ClickState(CountUsed(__instance), usableObject);
		if (!TrolleyContext.LayoutEnabled)
		{
			return true;
		}
		if (ModuleTrayLayout.IsModule(usableObject))
		{
			__state = new ClickState(__state.Used, usableObject, moduleRouting: true);
			ModuleTrayLayout.TryRouteHeldModule(usableObject, out var _);
			return false;
		}
		int value = BoxLayerLayout.ExistingBoxCount(usableObject);
		ModSettings.Debug($"Trolley click BEFORE: held='{usableObject?.name ?? "<none>"}', boxOrdinal={value}, registered={TrolleyContext.Items.Count}, used={__state.Used}/{(__instance?.usedPositions?.Length).GetValueOrDefault()}.");
		PlacementPoseDiagnostics.LogItem("click-before-native", __instance, usableObject);
		bool flag = DynamicTargetAllocator.PrepareForClick(__instance);
		if (flag && ModuleTrayLayout.TryGetTray(usableObject, out var tray))
		{
			TrolleyPhysicsIsolation.IgnoreStoredItem(tray);
			IncomingCargoIsolation.Suppress(tray);
		}
		else if (flag && (PatchPanelLayerLayout.IsPatchPanel(usableObject) || CableWheelLayout.IsCableWheel(usableObject)))
		{
			TrolleyPhysicsIsolation.IgnoreStoredItem(usableObject);
		}
		else if (flag && (object)usableObject != null && !BoxLayerLayout.IsBox(usableObject) && ServerSectionCatalog.IsEquipment(usableObject))
		{
			TrolleyPhysicsIsolation.IgnoreStoredItem(usableObject);
			IncomingCargoIsolation.Suppress(usableObject);
		}
		return flag;
	}

	private static void Postfix(TrolleyLoadingBay __instance, ClickState __state)
	{
		if (TrolleyContext.LayoutEnabled && !__state.ModuleRouting)
		{
			DynamicTargetAllocator.CompleteClick(__instance);
			PlacementPoseDiagnostics.LogItem("click-postfix", __instance, __state.Held);
			int num = CountUsed(__instance);
			UsableObject heldObject = DynamicTargetAllocator.GetHeldObject();
			if ((object)__state.Held != null && (object)heldObject == null && !__state.Held.objectInHands)
			{
				TrolleyContext.Register(__state.Held);
				__state.Held.isOnTrolley = true;
				TrolleyPhysicsIsolation.IgnoreStoredItem(__state.Held);
				TrolleyItemInteraction.SchedulePlacementFinalize(__state.Held, "placement");
			}
			else if ((object)__state.Held != null && (object)heldObject != null && ((Il2CppObjectBase)(object)heldObject).Pointer == ((Il2CppObjectBase)(object)__state.Held).Pointer)
			{
				IncomingCargoIsolation.Restore(__state.Held);
				TrolleyPhysicsIsolation.RestoreItem(__state.Held);
			}
			ModSettings.Debug($"Trolley click AFTER: held='{heldObject?.name ?? "<none>"}', used={num}/{(__instance?.usedPositions?.Length).GetValueOrDefault()}, delta={num - __state.Used}.");
		}
	}

	private static Exception Finalizer(TrolleyLoadingBay __instance, ClickState __state, Exception __exception)
	{
		if (__exception == null || !TrolleyContext.LayoutEnabled)
		{
			return __exception;
		}
		DynamicTargetAllocator.CancelPendingPlacement(__instance, "native trolley placement exception");
		if ((object)__state.Held != null)
		{
			IncomingCargoIsolation.Restore(__state.Held);
			TrolleyPhysicsIsolation.RestoreItem(__state.Held);
		}
		Melon<Mod>.Logger.Warning("Rolled back the failed trolley placement transaction for '" + (__state.Held?.name ?? "<unknown>") + "'.");
		return __exception;
	}
}
