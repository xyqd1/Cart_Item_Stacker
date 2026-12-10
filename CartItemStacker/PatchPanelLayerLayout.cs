using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class PatchPanelLayerLayout
{
	private readonly struct PatchSlot
	{
		internal readonly int Stack;

		internal readonly int Ordinal;

		internal PatchSlot(int stack, int ordinal)
		{
			Stack = stack;
			Ordinal = ordinal;
		}
	}

	[CompilerGenerated]
	private sealed class _003CNormalizeStackAfterMovement_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int movementToken;

		public TrolleyLoadingBay bay;

		public int stack;

		public string reason;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CNormalizeStackAfterMovement_003Ed__35(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(ModSettings.GetAnimationDuration(0.45f) + 0.05f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (movementToken != _gravityMovementToken)
				{
					return false;
				}
				NormalizeStackAbsolute(bay, stack, reason);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private const float U = 0.04445f;

	private const float DeckY = 0.3705f;

	private const float ColumnSpacingX = 0.095833f;

	private const float VisualLayerSpacingY = 0.185f;

	private const float GravityMoveDuration = 0.45f;

	private const float FirstColumnCenterAbsX = 0.2875f;

	private static readonly Dictionary<IntPtr, PatchSlot> Slots = new Dictionary<IntPtr, PatchSlot>();

	private static UsableObject _pendingPanel;

	private static int _pendingStart = -1;

	private static int _gravityMovementToken;

	internal static bool HasPendingPlacement => (object)_pendingPanel != null;

	internal static bool IsPatchPanel(UsableObject item)
	{
		if ((object)item == null)
		{
			return false;
		}
		return (item.name ?? string.Empty).StartsWith("PatchPanel", StringComparison.OrdinalIgnoreCase);
	}

	internal static void Reset()
	{
		Slots.Clear();
		_pendingPanel = null;
		_pendingStart = -1;
		_gravityMovementToken++;
	}

	internal static bool TryGetPendingNativeTarget(TrolleyLoadingBay bay, UsableObject panel, out int slot, out Transform target)
	{
		slot = -1;
		target = null;
		if (bay?.positionsOnTrolley == null || (object)panel == null || (object)_pendingPanel == null || ((Il2CppObjectBase)(object)panel).Pointer != ((Il2CppObjectBase)(object)_pendingPanel).Pointer || _pendingStart < 0 || _pendingStart >= bay.positionsOnTrolley.Length)
		{
			return false;
		}
		slot = _pendingStart;
		target = bay.positionsOnTrolley[slot];
		return (object)target != null;
	}

	internal static int GetRowCount(int stack)
	{
		int num = -1;
		foreach (KeyValuePair<IntPtr, PatchSlot> slot in Slots)
		{
			if (slot.Value.Stack == stack)
			{
				num = Math.Max(num, slot.Value.Ordinal / 7);
			}
		}
		return num + 1;
	}

	internal static int GetOccupiedHeightU(int stack)
	{
		return GetRowCount(stack) * 4;
	}

	internal static int GetItemStack(UsableObject item)
	{
		if ((object)item == null)
		{
			return -1;
		}
		if (!Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return -1;
		}
		return value.Stack;
	}

	internal static int GetItemOrdinal(UsableObject item)
	{
		if ((object)item == null)
		{
			return -1;
		}
		if (!Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return -1;
		}
		return value.Ordinal;
	}

	internal static bool PreparePlacement(TrolleyLoadingBay bay, UsableObject panel)
	{
		_pendingPanel = null;
		_pendingStart = -1;
		if (bay?.positionsOnTrolley == null || bay.usedPositions == null || (object)panel == null)
		{
			return false;
		}
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		int num4 = int.MaxValue;
		for (int i = 0; i < 2; i++)
		{
			int rowCount = GetRowCount(i);
			for (int j = 0; j < rowCount; j++)
			{
				bool[] array = new bool[7];
				foreach (UsableObject item in TrolleyContext.Items)
				{
					if (IsPatchPanel(item) && !item.objectInHands && !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)panel).Pointer) && Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value) && value.Stack == i && value.Ordinal / 7 == j)
					{
						array[value.Ordinal % 7] = true;
					}
				}
				for (int k = 0; k < 7; k++)
				{
					if (!array[k])
					{
						int num5 = BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(i) + rowCount * 4;
						if (num5 < num4)
						{
							num = i;
							num2 = j;
							num3 = k;
							num4 = num5;
						}
						break;
					}
				}
			}
		}
		if (num < 0)
		{
			for (int l = 0; l < 2; l++)
			{
				int rowCount2 = GetRowCount(l);
				int num6 = BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(l) + rowCount2 * 4;
				if (CapacityRules.CanAddEquipmentHeight(num6, 4, ModSettings.EquipmentStackMaxUnits) && num6 < num4)
				{
					num = l;
					num2 = rowCount2;
					num3 = 0;
					num4 = num6;
				}
			}
		}
		if (num < 0)
		{
			Melon<Mod>.Logger.Warning($"No {4}U available for another " + "seven-position patch-panel layer.");
			return false;
		}
		Slots[((Il2CppObjectBase)(object)panel).Pointer] = new PatchSlot(num, num2 * 7 + num3);
		panel.sizeInU = 0;
		TrolleyContext.Register(panel);
		_pendingStart = num * 42 + BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(num) + num2 * 4;
		if (_pendingStart < 0 || _pendingStart >= 84 || _pendingStart >= bay.positionsOnTrolley.Length)
		{
			Slots.Remove(((Il2CppObjectBase)(object)panel).Pointer);
			TrolleyContext.Unregister(panel);
			panel.sizeInU = 1;
			_pendingStart = -1;
			return false;
		}
		RebuildReservations(bay);
		ApplyPose(bay, bay.positionsOnTrolley[_pendingStart], panel);
		for (int m = 0; m < _pendingStart && m < bay.usedPositions.Length; m++)
		{
			if (bay.usedPositions[m] == 0)
			{
				bay.usedPositions[m] = 1;
			}
		}
		bay.usedPositions[_pendingStart] = 0;
		_pendingPanel = panel;
		ModSettings.Debug($"Prepared patch panel for stack {num + 1}, row {num2}, column {num3}, logical top {num4 + 4}U.");
		return true;
	}

	internal static void CompletePlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingPanel != null)
		{
			UsableObject pendingPanel = _pendingPanel;
			if ((object)DynamicTargetAllocator.GetHeldObject() == null)
			{
				pendingPanel.trolleySlotIndex = _pendingStart;
				pendingPanel.storedPosition = _pendingStart;
				pendingPanel.isOnTrolley = true;
			}
			else
			{
				Slots.Remove(((Il2CppObjectBase)(object)pendingPanel).Pointer);
				TrolleyContext.Unregister(pendingPanel);
				pendingPanel.sizeInU = 1;
			}
			BoxLayerLayout.RebuildLayerReservations(bay);
			_pendingPanel = null;
			_pendingStart = -1;
		}
	}

	internal static bool CancelPendingPlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingPanel == null)
		{
			return false;
		}
		UsableObject pendingPanel = _pendingPanel;
		Slots.Remove(((Il2CppObjectBase)(object)pendingPanel).Pointer);
		TrolleyContext.Unregister(pendingPanel);
		pendingPanel.sizeInU = 1;
		_pendingPanel = null;
		_pendingStart = -1;
		BoxLayerLayout.RebuildLayerReservations(bay);
		return true;
	}

	internal static void Forget(UsableObject panel)
	{
		if ((object)panel != null)
		{
			Slots.Remove(((Il2CppObjectBase)(object)panel).Pointer);
		}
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
			if (IsPatchPanel(loadedItem) && (object)loadedItem?.transform != null)
			{
				Vector3 vector = bay.transform.InverseTransformPoint(loadedItem.transform.position);
				int num = ((!(Math.Abs(vector.z - CartLayout.GetStackZ(0)) <= Math.Abs(vector.z - CartLayout.GetStackZ(1)))) ? 1 : 0);
				array[num].Add(loadedItem);
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			int selectedStack = i;
			array[i].Sort(delegate(UsableObject left, UsableObject right)
			{
				Vector3 vector2 = bay.transform.InverseTransformPoint(left.transform.position);
				Vector3 vector3 = bay.transform.InverseTransformPoint(right.transform.position);
				int num2 = vector2.y.CompareTo(vector3.y);
				return (num2 != 0) ? num2 : (((!(CartLayout.GetServerYaw(selectedStack) > 180f)) ? 1 : (-1)) * vector2.x.CompareTo(vector3.x));
			});
			for (int j = 0; j < array[i].Count; j++)
			{
				UsableObject usableObject = array[i][j];
				Slots[((Il2CppObjectBase)(object)usableObject).Pointer] = new PatchSlot(i, j);
				usableObject.sizeInU = 0;
			}
		}
	}

	internal static void CompactStack(TrolleyLoadingBay bay, int stack, int removedOrdinal, string reason)
	{
		if ((object)bay == null || stack < 0)
		{
			return;
		}
		UsableObject usableObject = null;
		int num = -1;
		int num2 = removedOrdinal / 7;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsPatchPanel(item) && !item.objectInHands && GetItemStack(item) == stack)
			{
				int itemOrdinal = GetItemOrdinal(item);
				if (LayerCompactionRules.IsFromHigherRow(itemOrdinal, removedOrdinal, 7) && itemOrdinal > num)
				{
					usableObject = item;
					num = itemOrdinal;
				}
			}
		}
		if ((object)usableObject != null)
		{
			Vector3 localAnchor = GetLocalAnchor(stack, num);
			Vector3 localAnchor2 = GetLocalAnchor(stack, removedOrdinal);
			Vector3 destination = usableObject.transform.position + bay.transform.TransformVector(localAnchor2 - localAnchor);
			int movementToken = ++_gravityMovementToken;
			MelonCoroutines.Start(StoredCargoMotion.AnimateAbsolute(usableObject, destination, usableObject.transform.rotation, ModSettings.GetAnimationDuration(0.45f), StoredCargoMotion.PositionEasing.SmoothStep, StoredCargoMotion.RotationMotion.Fixed, () => movementToken == _gravityMovementToken));
			Slots[((Il2CppObjectBase)(object)usableObject).Pointer] = new PatchSlot(stack, removedOrdinal);
			usableObject.trolleySlotIndex = stack * 42 + BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(stack) + removedOrdinal / 7 * 4;
			usableObject.storedPosition = usableObject.trolleySlotIndex;
			ScheduleAbsoluteStackNormalization(bay, stack, movementToken, "patch gravity after " + reason);
		}
		RebuildReservations(bay);
		ModSettings.Debug(((object)usableObject == null) ? $"Patch gravity kept row {num2 + 1} in place after gap {removedOrdinal} because no higher row was occupied on stack {stack + 1}." : $"Patch gravity moved panel {num} to gap {removedOrdinal} on stack {stack + 1} after {reason}.");
	}

	internal static void Arrange(TrolleyLoadingBay bay, string reason)
	{
		if (bay?.positionsOnTrolley == null)
		{
			return;
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsPatchPanel(item) && !item.objectInHands && Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
			{
				int num = value.Ordinal / 7;
				int num2 = value.Stack * 42 + BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(value.Stack) + num * 4;
				if (num2 >= 0 && num2 < 84 && num2 < bay.positionsOnTrolley.Length)
				{
					ApplyPose(bay, bay.positionsOnTrolley[num2], item);
					item.trolleySlotIndex = num2;
					item.storedPosition = num2;
					item.isOnTrolley = true;
				}
			}
		}
		RebuildReservations(bay);
		ModSettings.Debug("Arranged patch-panel layers after " + reason + ".");
	}

	internal static void ApplyPose(TrolleyLoadingBay bay, Transform target, UsableObject panel)
	{
		if ((object)bay?.transform == null || (object)target == null || (object)panel == null || !Slots.TryGetValue(((Il2CppObjectBase)(object)panel).Pointer, out var value))
		{
			return;
		}
		Vector3 localAnchor = GetLocalAnchor(value.Stack, value.Ordinal);
		Quaternion quaternion = Quaternion.Euler(90f, 90f, 0f);
		if (TryGetProjectedModelBounds(panel, quaternion, out var center, out var minY))
		{
			localAnchor.x -= center.x;
			localAnchor.z -= center.z;
			int num = value.Ordinal / 7;
			if (TryGetSupportTopLocal(bay, panel, value.Stack, out var supportTop))
			{
				localAnchor.y = supportTop + 0.002f + (float)num * 0.185f - minY;
			}
		}
		target.SetPositionAndRotation(bay.transform.TransformPoint(localAnchor), bay.transform.rotation * quaternion);
	}

	internal static bool TryGetProjectedModelBounds(UsableObject item, Quaternion targetLocalRotation, out Vector3 center, out float minY)
	{
		center = Vector3.zero;
		minY = 0f;
		if ((object)item?.transform == null)
		{
			return false;
		}
		if (!CartLocalGeometry.TryGetProjectedModelBounds(item, targetLocalRotation, out var bounds))
		{
			return false;
		}
		center = bounds.center;
		minY = bounds.min.y;
		return true;
	}

	private static bool TryGetSupportTopLocal(TrolleyLoadingBay bay, UsableObject panel, int stack, out float supportTop)
	{
		supportTop = float.NegativeInfinity;
		if ((object)bay?.transform == null)
		{
			return false;
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item != null && !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)panel).Pointer) && !item.objectInHands && item.isOnTrolley && !IsPatchPanel(item) && !ModuleTrayLayout.IsTray(item) && !CableWheelLayout.IsCableWheel(item) && (BoxLayerLayout.IsBox(item) ? BoxLayerLayout.GetItemStack(item) : ((item.trolleySlotIndex >= 0 && item.trolleySlotIndex < 84) ? (item.trolleySlotIndex / 42) : (-1))) == stack && CartLocalGeometry.TryGetBounds(bay.transform, item, out var bounds))
			{
				supportTop = Math.Max(supportTop, bounds.max.y);
			}
		}
		return !float.IsNegativeInfinity(supportTop);
	}

	internal static void NormalizeStoredPose(TrolleyLoadingBay bay, UsableObject panel)
	{
		if ((object)bay?.transform == null || (object)panel?.transform == null || !Slots.TryGetValue(((Il2CppObjectBase)(object)panel).Pointer, out var value) || !CartLocalGeometry.TryGetBounds(bay.transform, panel, out var bounds))
		{
			return;
		}
		int num = value.Ordinal % 7;
		Vector3 center = bounds.center;
		Vector3 vector = new Vector3(GetColumnCenterX(value.Stack, num), center.y, CartLayout.GetStackZ(value.Stack));
		panel.transform.position += bay.transform.TransformVector(new Vector3(vector.x - center.x, 0f, vector.z - center.z));
		Physics.SyncTransforms();
		if (!CartLocalGeometry.TryGetBounds(bay.transform, panel, out bounds))
		{
			return;
		}
		float num2 = float.NegativeInfinity;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item != null && !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)panel).Pointer) && !item.objectInHands && item.isOnTrolley && !IsPatchPanel(item) && !ModuleTrayLayout.IsTray(item) && !CableWheelLayout.IsCableWheel(item) && (BoxLayerLayout.IsBox(item) ? BoxLayerLayout.GetItemStack(item) : ((item.trolleySlotIndex >= 0 && item.trolleySlotIndex < 84) ? (item.trolleySlotIndex / 42) : (-1))) == value.Stack && CartLocalGeometry.TryGetBounds(bay.transform, item, out var bounds2))
			{
				num2 = Math.Max(num2, bounds2.max.y);
			}
		}
		if (!float.IsNegativeInfinity(num2))
		{
			int num3 = value.Ordinal / 7;
			panel.transform.position += bay.transform.TransformVector(new Vector3(0f, num2 + 0.002f + (float)num3 * 0.185f - bounds.min.y, 0f));
			Physics.SyncTransforms();
		}
		if (CartLocalGeometry.TryGetBounds(bay.transform, panel, out var bounds3))
		{
			Vector3 center2 = bounds3.center;
			Vector3 eulerAngles = (Quaternion.Inverse(bay.transform.rotation) * panel.transform.rotation).eulerAngles;
			ModSettings.Debug($"Bounds-aligned '{panel.name}' on stack {value.Stack + 1}, column {num}: center local ({center2.x:0.000}, {center2.y:0.000}, {center2.z:0.000}), size ({bounds3.size.x:0.000}, {bounds3.size.y:0.000}, {bounds3.size.z:0.000}), rotation ({eulerAngles.x:0.0}, {eulerAngles.y:0.0}, {eulerAngles.z:0.0}), bottom {bounds3.min.y:0.000}, support top {(float.IsNegativeInfinity(num2) ? "<deck>" : num2.ToString("0.000"))}.");
		}
	}

	private static Vector3 GetModelLongAxis(UsableObject item)
	{
		if (!TryGetModelLocalBounds(item, out var bounds))
		{
			return Vector3.right;
		}
		Vector3 size = bounds.size;
		if (size.y >= size.x && size.y >= size.z)
		{
			return Vector3.up;
		}
		if (size.z >= size.x && size.z >= size.y)
		{
			return Vector3.forward;
		}
		return Vector3.right;
	}

	private static bool TryGetModelLocalBounds(UsableObject item, out Bounds bounds)
	{
		bounds = default(Bounds);
		if ((object)item?.transform == null)
		{
			return false;
		}
		bool flag = false;
		foreach (Renderer componentsInChild in item.GetComponentsInChildren<Renderer>(includeInactive: true))
		{
			if ((object)componentsInChild == null || !componentsInChild.enabled)
			{
				continue;
			}
			Bounds localBounds = componentsInChild.localBounds;
			Vector3 center = localBounds.center;
			Vector3 extents = localBounds.extents;
			for (int i = -1; i <= 1; i += 2)
			{
				for (int j = -1; j <= 1; j += 2)
				{
					for (int k = -1; k <= 1; k += 2)
					{
						Vector3 position = center + Vector3.Scale(extents, new Vector3(i, j, k));
						Vector3 vector = item.transform.InverseTransformPoint(componentsInChild.transform.TransformPoint(position));
						if (!flag)
						{
							bounds = new Bounds(vector, Vector3.zero);
							flag = true;
						}
						else
						{
							bounds.Encapsulate(vector);
						}
					}
				}
			}
		}
		return flag;
	}

	internal static void ShiftPanelsVertically(TrolleyLoadingBay bay, int stack, int deltaU)
	{
		if ((object)bay?.transform == null || stack < 0 || deltaU == 0)
		{
			return;
		}
		Vector3 vector = bay.transform.TransformVector(new Vector3(0f, (float)deltaU * 0.04445f, 0f));
		int movementToken = ++_gravityMovementToken;
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsPatchPanel(item) && !item.objectInHands && GetItemStack(item) == stack)
			{
				MelonCoroutines.Start(StoredCargoMotion.AnimateAbsolute(item, item.transform.position + vector, item.transform.rotation, ModSettings.GetAnimationDuration(0.45f), StoredCargoMotion.PositionEasing.SmoothStep, StoredCargoMotion.RotationMotion.Fixed, () => movementToken == _gravityMovementToken));
				num++;
			}
		}
		if (num > 0)
		{
			ScheduleAbsoluteStackNormalization(bay, stack, movementToken, $"logical equipment height change {deltaU:+#;-#;0}U");
			ModSettings.Debug($"Shifted {num} patch panel(s) by {deltaU}U on stack {stack + 1}.");
		}
	}

	private static void ScheduleAbsoluteStackNormalization(TrolleyLoadingBay bay, int stack, int movementToken, string reason)
	{
		MelonCoroutines.Start(NormalizeStackAfterMovement(bay, stack, movementToken, reason));
	}

	[IteratorStateMachine(typeof(_003CNormalizeStackAfterMovement_003Ed__35))]
	private static IEnumerator NormalizeStackAfterMovement(TrolleyLoadingBay bay, int stack, int movementToken, string reason)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CNormalizeStackAfterMovement_003Ed__35(0)
		{
			bay = bay,
			stack = stack,
			movementToken = movementToken,
			reason = reason
		};
	}

	internal static int NormalizeStackAbsolute(TrolleyLoadingBay bay, int stack, string reason)
	{
		if ((object)bay?.transform == null || stack < 0 || stack >= 2)
		{
			return 0;
		}
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (IsPatchPanel(item) && !item.objectInHands && Slots.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value) && value.Stack == stack)
			{
				NormalizeStoredPose(bay, item);
				num++;
			}
		}
		if (num > 0)
		{
			ModSettings.Debug($"Normalized {num} patch panel(s) on stack {stack + 1} to absolute slot-derived end poses after {reason}.");
		}
		return num;
	}

	private static Vector3 GetLocalAnchor(int stack, int ordinal)
	{
		int num = ordinal / 7;
		int column = ordinal % 7;
		return new Vector3(GetColumnCenterX(stack, column), 0.3705f + (float)BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(stack) * 0.04445f + (float)num * 0.185f, CartLayout.GetStackZ(stack));
	}

	private static float GetColumnCenterX(int stack, int column)
	{
		return ((CartLayout.GetServerYaw(stack) > 180f) ? 1f : (-1f)) * (0.2875f - (float)column * 0.095833f);
	}

	internal static void RebuildReservations(TrolleyLoadingBay bay)
	{
		Il2CppStructArray<int> il2CppStructArray = bay?.usedPositions;
		if (il2CppStructArray == null)
		{
			return;
		}
		for (int i = 0; i < 2; i++)
		{
			int num = i * 42 + BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(i);
			int num2 = (i + 1) * 42;
			for (int j = 0; j < GetRowCount(i); j++)
			{
				int num3 = num + j * 4;
				for (int k = num3; k < num3 + 4 && k < num2 && k < il2CppStructArray.Length; k++)
				{
					il2CppStructArray[k] = 1;
				}
			}
		}
	}
}
