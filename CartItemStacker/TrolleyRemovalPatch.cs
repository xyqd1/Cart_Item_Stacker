using System;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CartItemStacker;

[HarmonyPatch(typeof(UsableObject), "InteractOnClick")]
internal static class TrolleyRemovalPatch
{
	private readonly struct RemovalState
	{
		internal readonly bool Valid;

		internal readonly bool BoxedRack;

		internal readonly bool ModuleTray;

		internal readonly bool PatchPanel;

		internal readonly bool CableWheel;

		internal readonly int Start;

		internal readonly int Size;

		internal readonly int GroupStack;

		internal readonly int GroupOrdinal;

		internal readonly int BoxRowsBefore;

		internal RemovalState(bool valid, bool boxedRack, bool moduleTray, bool patchPanel, bool cableWheel, int start, int size, int groupStack, int groupOrdinal, int boxRowsBefore)
		{
			Valid = valid;
			BoxedRack = boxedRack;
			ModuleTray = moduleTray;
			PatchPanel = patchPanel;
			CableWheel = cableWheel;
			Start = start;
			Size = size;
			GroupStack = groupStack;
			GroupOrdinal = groupOrdinal;
			BoxRowsBefore = boxRowsBefore;
		}
	}

	private static bool Prefix(UsableObject __instance, out RemovalState __state)
	{
		if (!TrolleyContext.LayoutEnabled)
		{
			__state = new RemovalState(valid: false, boxedRack: false, moduleTray: false, patchPanel: false, cableWheel: false, -1, 0, -1, -1, -1);
			return true;
		}
		TrolleyLoadingBay current = TrolleyContext.Current;
		UsableObject heldObject = DynamicTargetAllocator.GetHeldObject();
		if ((object)heldObject != null && __instance is SFPModule)
		{
			__state = new RemovalState(valid: false, boxedRack: false, moduleTray: false, patchPanel: false, cableWheel: false, -1, 0, -1, -1, -1);
			return true;
		}
		if ((object)heldObject != null && ModuleTrayLayout.IsModule(heldObject) && BelongsToTrolley(current, __instance))
		{
			__state = new RemovalState(valid: false, boxedRack: false, moduleTray: false, patchPanel: false, cableWheel: false, -1, 0, -1, -1, -1);
			if (__instance is SFPBox)
			{
				return true;
			}
			ModuleTrayLayout.TryRouteHeldModule(heldObject, out var _);
			return false;
		}
		if ((object)heldObject != null && ((Il2CppObjectBase)(object)heldObject).Pointer != ((Il2CppObjectBase)(object)__instance).Pointer && BelongsToTrolley(current, __instance))
		{
			__state = new RemovalState(valid: false, boxedRack: false, moduleTray: false, patchPanel: false, cableWheel: false, -1, 0, -1, -1, -1);
			ModSettings.Debug("Redirecting click on trolley item '" + __instance.name + "' to trolley placement.");
			current.InteractOnClick();
			return false;
		}
		bool flag = (object)heldObject == null && !TrolleyContext.UnassignedLoadItems.Contains(((Il2CppObjectBase)(object)__instance).Pointer) && BelongsToTrolley(current, __instance);
		bool flag2 = BoxLayerLayout.IsBox(__instance);
		bool flag3 = ModuleTrayLayout.IsTray(__instance);
		bool flag4 = PatchPanelLayerLayout.IsPatchPanel(__instance);
		bool flag5 = CableWheelLayout.IsCableWheel(__instance);
		int num = ((flag && flag2) ? BoxLayerLayout.GetItemStack(__instance) : ((flag && flag4) ? PatchPanelLayerLayout.GetItemStack(__instance) : (-1)));
		int groupOrdinal = ((flag && flag2) ? BoxLayerLayout.GetStackOrdinal(__instance, num) : ((flag && flag4) ? PatchPanelLayerLayout.GetItemOrdinal(__instance) : (-1)));
		int boxRowsBefore = ((flag && flag2 && num >= 0) ? BoxLayerLayout.GetBoxRowCount(num) : (-1));
		__state = new RemovalState(flag, flag2, flag3, flag4, flag5, flag ? __instance.trolleySlotIndex : (-1), flag ? Math.Max(1, __instance.sizeInU) : 0, num, groupOrdinal, boxRowsBefore);
		if (flag)
		{
			TrolleyContext.DiscoverSaveItemsOnce(__instance.storageUID);
			if (flag3 && ModuleTrayLayout.TryGetTray(__instance, out var tray))
			{
				ModuleTrayLayout.BeforeModuleChange(tray);
			}
			else if (!flag2 && !flag4 && !flag5)
			{
				TrolleyCompactor.MoveUpperItemsBeforeExtraction(__instance, __state.Start, __state.Size);
			}
		}
		return true;
	}

	internal static bool BelongsToTrolley(TrolleyLoadingBay bay, UsableObject item)
	{
		if (!TrolleyContext.LayoutEnabled || (object)bay == null || (object)item == null || (object)item.transform == null)
		{
			return false;
		}
		if (item.transform.IsChildOf(bay.transform))
		{
			return true;
		}
		if (item.isOnTrolley && TrolleyContext.IsRegistered(item))
		{
			return true;
		}
		Il2CppReferenceArray<Transform> positionsOnTrolley = bay.positionsOnTrolley;
		int trolleySlotIndex = item.trolleySlotIndex;
		if (positionsOnTrolley == null || trolleySlotIndex < 0 || trolleySlotIndex >= positionsOnTrolley.Length || (object)positionsOnTrolley[trolleySlotIndex] == null)
		{
			return false;
		}
		if (!((item.transform.position - positionsOnTrolley[trolleySlotIndex].position).sqrMagnitude < 0.25f))
		{
			return item.isOnTrolley;
		}
		return true;
	}

	private static void Postfix(UsableObject __instance, RemovalState __state)
	{
		if (__state.Valid)
		{
			TrolleyCompactor.ReleaseAnchor(__instance);
			TrolleyContext.Unregister(__instance);
			if (__state.ModuleTray)
			{
				ModuleTrayLayout.Arrange(TrolleyContext.Current, "tray extraction");
				BoxLayerLayout.RebuildLayerReservations(TrolleyContext.Current);
			}
			else if (__state.CableWheel)
			{
				CableWheelLayout.Arrange(TrolleyContext.Current, "cable extraction");
			}
			else if (__state.PatchPanel)
			{
				__instance.sizeInU = 1;
				PatchPanelLayerLayout.Forget(__instance);
				PatchPanelLayerLayout.CompactStack(TrolleyContext.Current, __state.GroupStack, __state.GroupOrdinal, "patch extraction");
				BoxLayerLayout.RebuildLayerReservations(TrolleyContext.Current);
			}
			else if (__state.BoxedRack)
			{
				__instance.sizeInU = 4;
				BoxLayerLayout.ForgetBox(__instance);
				BoxLayerLayout.CompactStack(TrolleyContext.Current, __state.GroupStack, __state.GroupOrdinal);
				int boxRowCount = BoxLayerLayout.GetBoxRowCount(__state.GroupStack);
				if (__state.BoxRowsBefore >= 0 && boxRowCount != __state.BoxRowsBefore)
				{
					PatchPanelLayerLayout.ShiftPanelsVertically(TrolleyContext.Current, __state.GroupStack, (boxRowCount - __state.BoxRowsBefore) * 13);
				}
				BoxLayerLayout.RebuildLayerReservations(TrolleyContext.Current);
			}
			else
			{
				TrolleyCompactor.RebuildReservationsAfterExtraction(__instance, __state.Start);
				int stack = ((__state.Start >= 42) ? 1 : 0);
				BoxLayerLayout.ShiftBoxesVertically(TrolleyContext.Current, stack, -__state.Size);
				PatchPanelLayerLayout.ShiftPanelsVertically(TrolleyContext.Current, stack, -__state.Size);
				BoxLayerLayout.RebuildLayerReservations(TrolleyContext.Current);
			}
		}
		TrolleyCompactor.ScheduleCompactionColliderRestore();
		if (__state.Valid)
		{
			TrolleyPhysicsIsolation.RestoreItem(__instance);
			TrolleyTargetPatch.ScheduleDisableIfRequested();
		}
	}

	private static Exception Finalizer(Exception __exception)
	{
		if (__exception != null)
		{
			TrolleyCompactor.RestoreCompactionColliders();
		}
		return __exception;
	}
}
