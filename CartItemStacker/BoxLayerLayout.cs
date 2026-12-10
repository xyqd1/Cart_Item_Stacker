using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class BoxLayerLayout
{
	private readonly struct BoxSlot
	{
		internal readonly int Stack;

		internal readonly int Ordinal;

		internal BoxSlot(int stack, int ordinal)
		{
			Stack = stack;
			Ordinal = ordinal;
		}
	}

	private const float U = 0.04445f;

	private const float BoxDeckY = 0.41f;

	private const float GravityMoveDuration = 0.45f;

	private const float HandleStackBoxZOffset = -0.075f;

	private const float FrontStackBoxZOffset = -0.045f;

	private static readonly Vector3 NativeRootTargetOffset = new Vector3(0.03f, -0.07f, 0.1f);

	private static readonly float[] ColumnZ = new float[3] { -0.17f, 0f, 0.17f };

	private static readonly Dictionary<IntPtr, BoxSlot> Slots = new Dictionary<IntPtr, BoxSlot>();

	private static UsableObject _pendingBox;

	private static int _pendingPatchShiftStack = -1;

	private static int _pendingPatchShiftU;

	private static int _gravityMovementToken;

	private static readonly Quaternion CartLocalBoxRotation = Quaternion.Euler(90f, 180f, 0f);

	internal static bool HasPendingPlacement => (object)_pendingBox != null;

	internal static bool IsBox(UsableObject item)
	{
		if ((object)item != null)
		{
			return (item.name ?? string.Empty).StartsWith("BoxedRack", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static float GetBoxStackZ(int stack)
	{
		return CartLayout.GetStackZ(stack) + ((stack == 0) ? (-0.075f) : (-0.045f));
	}

	internal static int ExistingBoxCount(UsableObject exclude = null)
	{
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsBox(item) && !item.objectInHands && ((object)exclude == null || !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)exclude).Pointer)))
			{
				num++;
			}
		}
		return num;
	}

	internal static int GetItemStack(UsableObject item)
	{
		if ((object)item == null)
		{
			return -1;
		}
		if (!Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return (item.trolleySlotIndex >= 42) ? 1 : 0;
		}
		return value.Stack;
	}

	internal static int GetStackOrdinal(UsableObject item, int stack)
	{
		if ((object)item == null || stack < 0)
		{
			return -1;
		}
		if (Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return value.Ordinal;
		}
		int num = Math.Max(0, (item.trolleySlotIndex - stack * 42 - GetServerHeight(stack)) / 13);
		Vector3 vector = TrolleyContext.Current.transform.InverseTransformPoint(item.transform.position);
		float boxStackZ = GetBoxStackZ(stack);
		int num2 = 0;
		float num3 = float.PositiveInfinity;
		for (int i = 0; i < ColumnZ.Length; i++)
		{
			float num4 = Math.Abs(vector.z - (boxStackZ + ColumnZ[i]));
			if (num4 < num3)
			{
				num3 = num4;
				num2 = i;
			}
		}
		return num * 3 + num2;
	}

	internal static void ForgetBox(UsableObject item)
	{
		if ((object)item != null)
		{
			Slots.Remove(((Il2CppObjectBase)(object)item).Pointer);
		}
	}

	internal static void Reset()
	{
		Slots.Clear();
		_pendingBox = null;
		_pendingPatchShiftStack = -1;
		_pendingPatchShiftU = 0;
		_gravityMovementToken++;
	}

	internal static void RehydrateLoaded(TrolleyLoadingBay bay, IEnumerable<UsableObject> loadedItems)
	{
		Slots.Clear();
		if ((object)bay?.transform == null || loadedItems == null)
		{
			return;
		}
		List<UsableObject>[] array = new List<UsableObject>[2]
		{
			new List<UsableObject>(),
			new List<UsableObject>()
		};
		foreach (UsableObject loadedItem in loadedItems)
		{
			if (IsBox(loadedItem) && (object)loadedItem?.transform != null)
			{
				Vector3 vector = bay.transform.InverseTransformPoint(loadedItem.transform.position);
				int num = ((!(Math.Abs(vector.z - GetBoxStackZ(0)) <= Math.Abs(vector.z - GetBoxStackZ(1)))) ? 1 : 0);
				array[num].Add(loadedItem);
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Sort(delegate(UsableObject left, UsableObject right)
			{
				Vector3 vector2 = bay.transform.InverseTransformPoint(left.transform.position);
				Vector3 vector3 = bay.transform.InverseTransformPoint(right.transform.position);
				int num2 = vector2.y.CompareTo(vector3.y);
				return (num2 == 0) ? vector2.z.CompareTo(vector3.z) : num2;
			});
			for (int j = 0; j < array[i].Count; j++)
			{
				UsableObject usableObject = array[i][j];
				Slots[((Il2CppObjectBase)(object)usableObject).Pointer] = new BoxSlot(i, j);
				usableObject.sizeInU = 0;
			}
		}
	}

	internal static bool PrepareNativeReservation(TrolleyLoadingBay bay, UsableObject box)
	{
		_pendingBox = null;
		_pendingPatchShiftStack = -1;
		_pendingPatchShiftU = 0;
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = int.MaxValue;
		for (int i = 0; i < 6; i++)
		{
			int num5 = i % 2;
			int num6 = i / 2;
			bool[] array = new bool[3];
			bool flag = false;
			foreach (UsableObject item in TrolleyContext.Items)
			{
				if (IsBox(item) && !item.objectInHands && !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)box).Pointer) && Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value) && value.Stack == num5 && value.Ordinal / 3 == num6)
				{
					flag = true;
					array[value.Ordinal % 3] = true;
				}
			}
			if (!flag)
			{
				continue;
			}
			for (int j = 0; j < 3; j++)
			{
				if (!array[j])
				{
					int occupiedHeightU = GetOccupiedHeightU(num5);
					if (occupiedHeightU < num4)
					{
						num = num5;
						num2 = num6;
						num3 = j;
						num4 = occupiedHeightU;
					}
					break;
				}
			}
		}
		if (num >= 0)
		{
			Slots[((Il2CppObjectBase)(object)box).Pointer] = new BoxSlot(num, num2 * 3 + num3);
			box.sizeInU = 0;
			_pendingBox = box;
			ModSettings.Debug($"Using free box slot on lowest stack {num + 1}: row {num2}, column {num3}, height {num4}U.");
			return true;
		}
		int num7 = -1;
		int num8 = -1;
		int num9 = -1;
		int num10 = int.MaxValue;
		for (int k = 0; k < 2; k++)
		{
			int boxRowCount = GetBoxRowCount(k);
			if (boxRowCount < 3)
			{
				int num11 = k * 42;
				int occupiedHeightU2 = PatchPanelLayerLayout.GetOccupiedHeightU(k);
				int num12 = GetServerHeight(k) + boxRowCount * 13;
				int num13 = num12 + occupiedHeightU2;
				int num14 = num11 + num12;
				if (num14 >= num11 && CapacityRules.CanAddEquipmentHeight(num13, 13, ModSettings.EquipmentStackMaxUnits) && num13 < num10)
				{
					num7 = k;
					num8 = boxRowCount;
					num9 = num14;
					num10 = num13;
				}
			}
		}
		if (num7 >= 0)
		{
			int num15 = num7 * 42 + GetServerHeight(num7) + num8 * 13;
			int occupiedHeightU3 = PatchPanelLayerLayout.GetOccupiedHeightU(num7);
			for (int l = num15; l < num15 + occupiedHeightU3 && l < bay.usedPositions.Length; l++)
			{
				bay.usedPositions[l] = 0;
			}
			for (int m = num9; m < num9 + 13; m++)
			{
				bay.usedPositions[m] = 1;
			}
			for (int n = num15 + 13; n < num15 + 13 + occupiedHeightU3 && n < bay.usedPositions.Length; n++)
			{
				bay.usedPositions[n] = 1;
			}
			Slots[((Il2CppObjectBase)(object)box).Pointer] = new BoxSlot(num7, num8 * 3);
			box.sizeInU = 0;
			PatchPanelLayerLayout.ShiftPanelsVertically(bay, num7, 13);
			_pendingBox = box;
			_pendingPatchShiftStack = num7;
			_pendingPatchShiftU = 13;
			ModSettings.Debug($"Created {13}U box layer on lowest stack {num7 + 1}: row {num8}, previous height {num10}U.");
			return true;
		}
		Melon<Mod>.Logger.Warning($"No free boxslot and no {13}U available for a new box layer.");
		return false;
	}

	internal static void CompletePlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingBox == null)
		{
			return;
		}
		UsableObject pendingBox = _pendingBox;
		if ((object)DynamicTargetAllocator.GetHeldObject() != null)
		{
			if (_pendingPatchShiftStack >= 0 && _pendingPatchShiftU != 0)
			{
				PatchPanelLayerLayout.ShiftPanelsVertically(bay, _pendingPatchShiftStack, -_pendingPatchShiftU);
			}
			ForgetBox(pendingBox);
			pendingBox.sizeInU = 4;
			TrolleyContext.Unregister(pendingBox);
		}
		RebuildLayerReservations(bay);
		_pendingBox = null;
		_pendingPatchShiftStack = -1;
		_pendingPatchShiftU = 0;
	}

	internal static bool CancelPendingPlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingBox == null)
		{
			return false;
		}
		UsableObject pendingBox = _pendingBox;
		if (_pendingPatchShiftStack >= 0 && _pendingPatchShiftU != 0)
		{
			PatchPanelLayerLayout.ShiftPanelsVertically(bay, _pendingPatchShiftStack, -_pendingPatchShiftU);
		}
		ForgetBox(pendingBox);
		pendingBox.sizeInU = 4;
		TrolleyContext.Unregister(pendingBox);
		_pendingBox = null;
		_pendingPatchShiftStack = -1;
		_pendingPatchShiftU = 0;
		RebuildLayerReservations(bay);
		return true;
	}

	internal static void RebuildLayerReservations(TrolleyLoadingBay bay)
	{
		Il2CppStructArray<int> il2CppStructArray = bay?.usedPositions;
		if ((object)bay == null || il2CppStructArray == null)
		{
			return;
		}
		for (int i = 0; i < il2CppStructArray.Length; i++)
		{
			il2CppStructArray[i] = 0;
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item != null && !IsBox(item) && !PatchPanelLayerLayout.IsPatchPanel(item) && !ModuleTrayLayout.IsTray(item) && !CableWheelLayout.IsCableWheel(item) && !item.objectInHands && item.isOnTrolley)
			{
				int trolleySlotIndex = item.trolleySlotIndex;
				int num = Math.Max(1, item.sizeInU);
				for (int j = trolleySlotIndex; j < trolleySlotIndex + num && j >= 0 && j < 84 && j < il2CppStructArray.Length; j++)
				{
					il2CppStructArray[j] = 1;
				}
			}
		}
		for (int k = 0; k < 2; k++)
		{
			int num2 = -1;
			foreach (UsableObject item2 in TrolleyContext.Items)
			{
				if (IsBox(item2) && !item2.objectInHands && GetItemStack(item2) == k)
				{
					num2 = Math.Max(num2, GetStackOrdinal(item2, k) / 3);
				}
			}
			int num3 = num2 + 1;
			for (int l = 0; l < num3; l++)
			{
				int num4 = k * 42 + GetServerHeight(k) + l * 13;
				int num5 = (k + 1) * 42;
				for (int m = num4; m < num4 + 13 && m < num5; m++)
				{
					il2CppStructArray[m] = 1;
				}
			}
		}
		PatchPanelLayerLayout.RebuildReservations(bay);
	}

	internal static bool PrepareRackInsertion(TrolleyLoadingBay bay, int size, out int stack, out int start)
	{
		stack = -1;
		start = -1;
		if (bay?.usedPositions == null)
		{
			return false;
		}
		int num = 0;
		int num2 = 0;
		int num3 = int.MaxValue;
		for (int i = 0; i < 2; i++)
		{
			int serverHeight = GetServerHeight(i);
			int num4 = GetBoxRowCount(i) * 13;
			int occupiedHeightU = PatchPanelLayerLayout.GetOccupiedHeightU(i);
			int num5 = serverHeight + num4 + occupiedHeightU;
			if (CapacityRules.CanAddEquipmentHeight(num5, size, ModSettings.EquipmentStackMaxUnits) && num5 < num3)
			{
				stack = i;
				num = serverHeight;
				num2 = num4;
				num3 = num5;
			}
		}
		if (stack < 0)
		{
			return false;
		}
		start = stack * 42 + num;
		int occupiedHeightU2 = PatchPanelLayerLayout.GetOccupiedHeightU(stack);
		int num6 = num2 + occupiedHeightU2;
		for (int j = start; j < start + num6; j++)
		{
			bay.usedPositions[j] = 0;
		}
		for (int k = start + size; k < start + size + num6; k++)
		{
			bay.usedPositions[k] = 1;
		}
		PatchPanelLayerLayout.ShiftPanelsVertically(bay, stack, size);
		ModSettings.Debug($"Lowest-stack allocator chose stack {stack + 1} at {num3}U for a {size}U item.");
		return true;
	}

	internal static int GetBoxRowCount(int stack)
	{
		int num = -1;
		foreach (KeyValuePair<IntPtr, BoxSlot> slot in Slots)
		{
			if (slot.Value.Stack == stack)
			{
				num = Math.Max(num, slot.Value.Ordinal / 3);
			}
		}
		return Math.Min(num + 1, 3);
	}

	internal static int GetOccupiedHeightWithoutPatchesU(int stack)
	{
		return GetServerHeight(stack) + GetBoxRowCount(stack) * 13;
	}

	internal static int GetOccupiedHeightU(int stack)
	{
		return GetOccupiedHeightWithoutPatchesU(stack) + PatchPanelLayerLayout.GetOccupiedHeightU(stack);
	}

	internal static void ShiftBoxesVertically(TrolleyLoadingBay bay, int stack, int deltaU)
	{
		if ((object)bay != null && deltaU != 0)
		{
			AnimateStackToAbsoluteTargets(bay, stack, $"logical equipment height change {deltaU:+#;-#;0}U");
		}
	}

	private static bool RangeIsFree(Il2CppStructArray<int> used, int start, int size)
	{
		if (used == null || start < 0 || start + size > used.Length)
		{
			return false;
		}
		for (int i = start; i < start + size; i++)
		{
			if (used[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	internal static void ApplyPose(TrolleyLoadingBay bay, Transform target, UsableObject box)
	{
		if (Slots.TryGetValue(((Il2CppObjectBase)(object)box).Pointer, out var value))
		{
			int row = value.Ordinal / 3;
			int column = value.Ordinal % 3;
			Vector3 layoutAnchorLocal = GetLayoutAnchorLocal(value.Stack, row, column);
			target.SetPositionAndRotation(bay.transform.TransformPoint(layoutAnchorLocal), GetWorldRotation(bay));
		}
		else
		{
			int ordinal = ExistingBoxCount(box);
			ApplyPoseAtOrdinal(bay, target, box, ordinal);
		}
	}

	internal static bool ApplyResolvedRootPose(TrolleyLoadingBay bay, Transform target, UsableObject box)
	{
		if ((object)bay?.transform == null || (object)target == null || (object)box == null)
		{
			return false;
		}
		if (!Slots.TryGetValue(((Il2CppObjectBase)(object)box).Pointer, out var value))
		{
			return false;
		}
		int row = value.Ordinal / 3;
		int column = value.Ordinal % 3;
		target.SetPositionAndRotation(bay.transform.TransformPoint(GetResolvedRootLocal(value.Stack, row, column)), GetWorldRotation(bay));
		return true;
	}

	private static void ApplyPoseAtOrdinal(TrolleyLoadingBay bay, Transform target, UsableObject box, int ordinal)
	{
		int num = ordinal / 3;
		int num2 = ordinal % 3;
		int stack = num % 2;
		int num3 = num / 2;
		Slots[((Il2CppObjectBase)(object)box).Pointer] = new BoxSlot(stack, num3 * 3 + num2);
		Vector3 layoutAnchorLocal = GetLayoutAnchorLocal(stack, num3, num2);
		target.SetPositionAndRotation(bay.transform.TransformPoint(layoutAnchorLocal), GetWorldRotation(bay));
	}

	internal static void CompactStack(TrolleyLoadingBay bay, int stack, int removedOrdinal)
	{
		Il2CppReferenceArray<Transform> il2CppReferenceArray = bay?.positionsOnTrolley;
		if ((object)bay == null || il2CppReferenceArray == null || stack < 0)
		{
			return;
		}
		UsableObject usableObject = null;
		int num = -1;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsBox(item) && !item.objectInHands && GetItemStack(item) == stack)
			{
				int stackOrdinal = GetStackOrdinal(item, stack);
				if (LayerCompactionRules.IsFromHigherRow(stackOrdinal, removedOrdinal, 3) && stackOrdinal > num)
				{
					usableObject = item;
					num = stackOrdinal;
				}
			}
		}
		if ((object)usableObject == null)
		{
			ModSettings.Debug($"Local box gravity found no box above the gap on stack {stack + 1}.");
			return;
		}
		int num2 = removedOrdinal / 3;
		int num3 = removedOrdinal % 3;
		int num4 = stack * 42 + GetServerHeight(stack) + num2 * 13;
		usableObject.sizeInU = 0;
		Slots[((Il2CppObjectBase)(object)usableObject).Pointer] = new BoxSlot(stack, num2 * 3 + num3);
		usableObject.trolleySlotIndex = num4;
		usableObject.storedPosition = num4;
		AnimateStackToAbsoluteTargets(bay, stack, $"box gravity from ordinal {num} to {removedOrdinal}");
		ModSettings.Debug($"Local box gravity moved one rack from slot {num} to gap {removedOrdinal} on stack {stack + 1}.");
	}

	private static int AnimateStackToAbsoluteTargets(TrolleyLoadingBay bay, int stack, string reason)
	{
		if ((object)bay?.transform == null || stack < 0 || stack >= 2)
		{
			return 0;
		}
		int movementToken = ++_gravityMovementToken;
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsBox(item) && !item.objectInHands && (object)item.transform != null && Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value) && value.Stack == stack)
			{
				int row = value.Ordinal / 3;
				int column = value.Ordinal % 3;
				Vector3 destination = bay.transform.TransformPoint(GetResolvedRootLocal(stack, row, column));
				MelonCoroutines.Start(StoredCargoMotion.AnimateAbsolute(item, destination, GetWorldRotation(bay), ModSettings.GetAnimationDuration(0.45f), StoredCargoMotion.PositionEasing.SmoothStep, StoredCargoMotion.RotationMotion.Interpolate, () => movementToken == _gravityMovementToken));
				num++;
			}
		}
		if (num > 0)
		{
			ModSettings.Debug($"Reflowing {num} box(es) on stack {stack + 1} to absolute slot-derived targets after {reason}.");
		}
		return num;
	}

	internal static int SnapStackToAbsoluteTargets(TrolleyLoadingBay bay, int stack, string reason)
	{
		if ((object)bay?.transform == null || stack < 0 || stack >= 2)
		{
			return 0;
		}
		_gravityMovementToken++;
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsBox(item) && !item.objectInHands && (object)item.transform != null && Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value) && value.Stack == stack)
			{
				int row = value.Ordinal / 3;
				int column = value.Ordinal % 3;
				StoredCargoMotion.SnapAbsolute(item, bay.transform.TransformPoint(GetResolvedRootLocal(stack, row, column)), GetWorldRotation(bay));
				num++;
			}
		}
		if (num > 0)
		{
			ModSettings.Debug($"Snapped {num} box(es) on stack {stack + 1} to absolute slot-derived targets after {reason}.");
		}
		return num;
	}

	private static Vector3 GetLayoutAnchorLocal(int stack, int row, int column)
	{
		return new Vector3(0f, 0.41f + (float)GetServerHeight(stack) * 0.04445f + (float)row * GetVisualLayerHeight(), GetBoxStackZ(stack) + ColumnZ[column]);
	}

	private static Vector3 GetResolvedRootLocal(int stack, int row, int column)
	{
		return GetLayoutAnchorLocal(stack, row, column) + NativeRootTargetOffset;
	}

	private static Quaternion GetWorldRotation(TrolleyLoadingBay bay)
	{
		return bay.transform.rotation * CartLocalBoxRotation;
	}

	private static float GetVisualLayerHeight()
	{
		float num = 0f;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsBox(item) && !item.objectInHands && CartLocalGeometry.TryGetProjectedModelBounds(item, CartLocalBoxRotation, out var bounds))
			{
				num = Math.Max(num, bounds.size.y);
			}
		}
		if (!(num > 0.01f))
		{
			return 0.57785f;
		}
		return num + 0.005f;
	}

	internal static int GetServerHeight(int stack)
	{
		int num = 0;
		int split = DynamicTargetAllocator.Split;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item == null || IsBox(item) || PatchPanelLayerLayout.IsPatchPanel(item) || ModuleTrayLayout.IsTray(item) || CableWheelLayout.IsCableWheel(item) || item.objectInHands || !item.isOnTrolley)
			{
				continue;
			}
			int trolleySlotIndex = item.trolleySlotIndex;
			if (trolleySlotIndex >= 0 && trolleySlotIndex < 84)
			{
				int num2 = ((trolleySlotIndex >= split) ? 1 : 0);
				if (num2 == stack)
				{
					int num3 = ((num2 == 0) ? trolleySlotIndex : (trolleySlotIndex - split));
					num = Math.Max(num, num3 + Math.Max(1, item.sizeInU));
				}
			}
		}
		return num;
	}
}
