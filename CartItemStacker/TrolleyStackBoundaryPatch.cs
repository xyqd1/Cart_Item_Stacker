using System;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

[HarmonyPatch(typeof(UsableObject), "MoveToStorage")]
internal static class TrolleyStackBoundaryPatch
{
	private const int SlotsPerStack = 42;

	private static void Prefix(UsableObject __instance, ref Transform _pos, ref int _positionIndex, int _storageUid)
	{
		TrolleyLoadingBay current = TrolleyContext.Current;
		if (!TrolleyContext.LayoutEnabled || (object)__instance == null || (object)current == null || (object)_pos == null || !TrolleyContext.IsRegistered(__instance))
		{
			return;
		}
		int num = Math.Max(1, __instance.sizeInU);
		Il2CppReferenceArray<Transform> positionsOnTrolley = current.positionsOnTrolley;
		if (positionsOnTrolley == null)
		{
			return;
		}
		Transform temporaryTransformToStoreInCorrectSpot = current.temporaryTransformToStoreInCorrectSpot;
		bool flag = (object)temporaryTransformToStoreInCorrectSpot != null && ((Il2CppObjectBase)(object)temporaryTransformToStoreInCorrectSpot).Pointer == ((Il2CppObjectBase)(object)_pos).Pointer;
		PlacementPoseDiagnostics.LogMoveTarget("MoveToStorage input", current, __instance, _pos, _positionIndex);
		int logicalSlot = -1;
		if (CartPoseResolver.ApplyStorageRootPose(current, __instance, _pos, _positionIndex, out logicalSlot))
		{
			if (logicalSlot >= 0 && logicalSlot < 146)
			{
				_positionIndex = logicalSlot;
				__instance.trolleySlotIndex = logicalSlot;
			}
			ModSettings.Debug("Resolved native storage root pose for '" + __instance.name + "'" + ((logicalSlot >= 0) ? $" at logical slot {logicalSlot}." : "."));
		}
		PlacementPoseDiagnostics.LogMoveTarget("MoveToStorage effective", current, __instance, _pos, _positionIndex);
		int num2 = ((logicalSlot >= 0) ? logicalSlot : FindTargetIndex(positionsOnTrolley, _pos));
		if (num2 < 0)
		{
			return;
		}
		ModSettings.Debug($"Trolley storage candidate: target slot {num2}, size {num}U.");
		if (num2 >= 42 || num2 + num <= 42)
		{
			return;
		}
		Il2CppStructArray<int> usedPositions = current.usedPositions;
		if (usedPositions == null || num2 + num > usedPositions.Length)
		{
			return;
		}
		int num3 = FindFreeRange(usedPositions, 42, 84, num);
		if (num3 < 0 || num3 >= positionsOnTrolley.Length)
		{
			Melon<Mod>.Logger.Warning($"Could not redirect {num}U item across stack boundary.");
			return;
		}
		for (int i = num2; i < num2 + num; i++)
		{
			usedPositions[i] = 0;
		}
		for (int j = num3; j < num3 + num; j++)
		{
			usedPositions[j] = 1;
		}
		_positionIndex = num3;
		_pos = (flag ? temporaryTransformToStoreInCorrectSpot : positionsOnTrolley[num3]);
		CartPoseResolver.ApplyStorageRootPose(current, __instance, _pos, num3, out var _);
		__instance.trolleySlotIndex = num3;
		if (flag)
		{
			current.temporaryTransformToStoreInCorrectSpot = temporaryTransformToStoreInCorrectSpot;
		}
		ModSettings.Debug($"Redirected {num}U item from slot {num2} to slot {num3}.");
	}

	private static int FindTargetIndex(Il2CppReferenceArray<Transform> targets, Transform selected)
	{
		if ((object)selected == null)
		{
			return -1;
		}
		for (int i = 0; i < targets.Length; i++)
		{
			Transform transform = targets[i];
			if ((object)transform != null && ((Il2CppObjectBase)(object)transform).Pointer == ((Il2CppObjectBase)(object)selected).Pointer)
			{
				return i;
			}
		}
		return -1;
	}

	private static int FindFreeRange(Il2CppStructArray<int> used, int first, int endExclusive, int size)
	{
		int num = Math.Min(endExclusive, used.Length);
		for (int i = first; i + size <= num; i++)
		{
			bool flag = true;
			for (int j = i; j < i + size; j++)
			{
				if (used[j] != 0)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return i;
			}
		}
		return -1;
	}
}
