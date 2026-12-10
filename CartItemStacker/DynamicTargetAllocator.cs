using System;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class DynamicTargetAllocator
{
	private const float BaseY = 0.1267f;

	private const float U = 0.04445f;

	private const float TrolleyDeckY = 0.019f;

	private const float CalibratedItemSizeU = 3f;

	private const int NominalBoundary = 42;

	private static int _split = 42;

	private static int _pendingRackStack = -1;

	private static int _pendingRackSize;

	private static int _pendingRackStart = -1;

	private static UsableObject _pendingRackItem;

	private static bool _pendingFirstServerClearance;

	internal static int Split => _split;

	internal static bool PrepareForClick(TrolleyLoadingBay bay)
	{
		if ((object)bay == null || bay.positionsOnTrolley == null || bay.usedPositions == null)
		{
			return true;
		}
		UsableObject heldObject = GetHeldObject();
		if ((object)heldObject == null)
		{
			return true;
		}
		CancelPendingPlacement(bay, "new trolley click");
		if (ModuleTrayLayout.TryGetTray(heldObject, out var tray))
		{
			return ModuleTrayLayout.PreparePlacement(bay, tray);
		}
		if (PatchPanelLayerLayout.IsPatchPanel(heldObject))
		{
			return PatchPanelLayerLayout.PreparePlacement(bay, heldObject);
		}
		if (CableWheelLayout.TryGetCableWheel(heldObject, out var wheel))
		{
			return CableWheelLayout.PreparePlacement(bay, wheel);
		}
		string record;
		bool flag = ServerSectionCatalog.IsKnown(heldObject, out record);
		if (!flag)
		{
			ModSettings.Debug($"Using equipment stack placement for '{heldObject.name}' (record='{record}').");
		}
		bool flag2 = IsTrolleyEmpty(bay, heldObject);
		TrolleyContext.Register(heldObject);
		bool flag3 = BoxLayerLayout.IsBox(heldObject);
		if (flag3 && !BoxLayerLayout.PrepareNativeReservation(bay, heldObject))
		{
			heldObject.sizeInU = 4;
			TrolleyContext.Unregister(heldObject);
			return false;
		}
		int num = ((!flag3) ? Math.Max(1, heldObject.sizeInU) : 0);
		int start = -1;
		if (!flag3)
		{
			if (!BoxLayerLayout.PrepareRackInsertion(bay, num, out _pendingRackStack, out start))
			{
				int occupiedHeightU = BoxLayerLayout.GetOccupiedHeightU(0);
				int occupiedHeightU2 = BoxLayerLayout.GetOccupiedHeightU(1);
				Melon<Mod>.Logger.Warning($"No contiguous {num}U space: stack 1 is {occupiedHeightU}/{ModSettings.EquipmentStackMaxUnits}U and stack 2 is {occupiedHeightU2}/{ModSettings.EquipmentStackMaxUnits}U.");
				TrolleyContext.Unregister(heldObject);
				ClearPendingRack();
				return false;
			}
			_pendingRackSize = num;
			_pendingRackStart = start;
			_pendingRackItem = heldObject;
		}
		int num2 = (flag3 ? FindFirstFree(bay.usedPositions, num) : start);
		if (!flag3 && !RangeIsFree(bay.usedPositions, start, num, _pendingRackStack))
		{
			Melon<Mod>.Logger.Warning($"Planned {num}U range at slot {start} on stack {_pendingRackStack + 1} is not free; placement cancelled.");
			BoxLayerLayout.RebuildLayerReservations(bay);
			TrolleyContext.Unregister(heldObject);
			ClearPendingRack();
			return false;
		}
		if (num2 >= 0 && num2 < bay.positionsOnTrolley.Length)
		{
			bool num3 = flag2 && flag && !flag3 && num == 3 && start == 0 && record.StartsWith("ShopItemSO_Server_", StringComparison.OrdinalIgnoreCase);
			CartPoseResolver.ApplyLayoutAnchorPose(bay, heldObject, bay.positionsOnTrolley[num2]);
			if (num3)
			{
				_pendingFirstServerClearance = true;
				bay.positionsOnTrolley[num2].position += bay.transform.TransformVector(new Vector3(0f, 0.005f, 0f));
				ModSettings.Debug("Applied the calibrated 0.005m first-server clearance to '" + heldObject.name + "'.");
			}
		}
		if (!flag3)
		{
			BlockEarlierStacksForNativeScan(bay.usedPositions, _pendingRackStack);
		}
		return true;
	}

	private static bool IsTrolleyEmpty(TrolleyLoadingBay bay, UsableObject held)
	{
		if (bay?.usedPositions == null)
		{
			return false;
		}
		for (int i = 0; i < bay.usedPositions.Length; i++)
		{
			if (bay.usedPositions[i] != 0)
			{
				return false;
			}
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item != null && ((object)held == null || !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)held).Pointer)) && !item.objectInHands && item.isOnTrolley)
			{
				return false;
			}
		}
		return true;
	}

	internal static void CompleteClick(TrolleyLoadingBay bay)
	{
		if (ModuleTrayLayout.HasPendingPlacement)
		{
			ModuleTrayLayout.CompletePlacement(bay);
		}
		else if (PatchPanelLayerLayout.HasPendingPlacement)
		{
			PatchPanelLayerLayout.CompletePlacement(bay);
		}
		else if (CableWheelLayout.HasPendingPlacement)
		{
			CableWheelLayout.CompletePlacement(bay);
		}
		else if (BoxLayerLayout.HasPendingPlacement)
		{
			BoxLayerLayout.CompletePlacement(bay);
		}
		else
		{
			if (_pendingRackStack < 0)
			{
				return;
			}
			bool num = (object)GetHeldObject() == null;
			if (num)
			{
				if ((object)_pendingRackItem != null && _pendingRackStart >= 0)
				{
					TrolleyContext.UnassignedLoadItems.Remove(((Il2CppObjectBase)(object)_pendingRackItem).Pointer);
					_pendingRackItem.trolleySlotIndex = _pendingRackStart;
					_pendingRackItem.storedPosition = _pendingRackStart;
					_pendingRackItem.isOnTrolley = true;
					ModSettings.Debug($"Normalized '{_pendingRackItem.name}' to planned slot {_pendingRackStart} on stack {_pendingRackStack + 1}.");
				}
				BoxLayerLayout.ShiftBoxesVertically(bay, _pendingRackStack, _pendingRackSize);
			}
			else if ((object)_pendingRackItem != null)
			{
				PatchPanelLayerLayout.ShiftPanelsVertically(bay, _pendingRackStack, -_pendingRackSize);
				TrolleyContext.Unregister(_pendingRackItem);
			}
			BoxLayerLayout.RebuildLayerReservations(bay);
			ModSettings.Debug(num ? $"Mixed rack placement completed on stack {_pendingRackStack + 1}." : "Mixed rack placement failed; restored box reservations.");
			ClearPendingRack();
		}
	}

	internal static void Reset()
	{
		_split = 42;
		ClearPendingRack();
	}

	internal static void CancelPendingPlacement(TrolleyLoadingBay bay, string reason)
	{
		bool flag = false;
		flag |= ModuleTrayLayout.CancelPendingPlacement(bay);
		flag |= PatchPanelLayerLayout.CancelPendingPlacement(bay);
		flag |= CableWheelLayout.CancelPendingPlacement(bay);
		flag |= BoxLayerLayout.CancelPendingPlacement(bay);
		if (_pendingRackStack >= 0)
		{
			if ((object)_pendingRackItem != null)
			{
				PatchPanelLayerLayout.ShiftPanelsVertically(bay, _pendingRackStack, -_pendingRackSize);
				TrolleyContext.Unregister(_pendingRackItem);
			}
			ClearPendingRack();
			BoxLayerLayout.RebuildLayerReservations(bay);
			flag = true;
		}
		if (flag)
		{
			ModSettings.Debug("Cancelled pending trolley placement state (" + reason + ").");
		}
	}

	private static void ClearPendingRack()
	{
		_pendingRackStack = -1;
		_pendingRackSize = 0;
		_pendingRackStart = -1;
		_pendingRackItem = null;
		_pendingFirstServerClearance = false;
	}

	internal static bool TryGetPendingEquipmentPose(UsableObject item, out int slot, out float extraLocalY)
	{
		slot = -1;
		extraLocalY = 0f;
		if ((object)item == null || (object)_pendingRackItem == null || ((Il2CppObjectBase)(object)item).Pointer != ((Il2CppObjectBase)(object)_pendingRackItem).Pointer || _pendingRackStart < 0)
		{
			return false;
		}
		slot = _pendingRackStart;
		extraLocalY = (_pendingFirstServerClearance ? 0.005f : 0f);
		return true;
	}

	private static void BlockEarlierStacksForNativeScan(Il2CppStructArray<int> used, int plannedStack)
	{
		if (used == null || plannedStack <= 0)
		{
			return;
		}
		int num = 0;
		int num2 = Math.Min(plannedStack * _split, used.Length);
		for (int i = 0; i < num2; i++)
		{
			if (used[i] == 0)
			{
				used[i] = 1;
				num++;
			}
		}
		if (num > 0)
		{
			ModSettings.Debug($"Temporarily blocked {num} tail slot(s) so native allocation starts on stack {plannedStack + 1}.");
		}
	}

	private static bool RangeIsFree(Il2CppStructArray<int> used, int start, int size, int stack)
	{
		if (used == null || stack < 0 || start < 0 || size < 0)
		{
			return false;
		}
		int num = stack * _split;
		int num2 = Math.Min(num + _split, used.Length);
		if (start < num || start + size > num2)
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

	internal static void ApplyServerTargetPose(TrolleyLoadingBay bay, Transform target, UsableObject item, int targetIndex, bool logDetails)
	{
		if ((object)bay == null || (object)target == null || (object)item == null || targetIndex < 0 || targetIndex >= 84)
		{
			return;
		}
		bool num = targetIndex >= _split;
		int stack = (num ? 1 : 0);
		int num2 = (num ? (targetIndex - _split) : targetIndex);
		float stackZ = CartLayout.GetStackZ(stack);
		int num3 = Math.Max(1, item.sizeInU);
		float num4 = (float)num3 - 3f;
		Vector3 position = new Vector3(0f, 0.1267f + ((float)num2 + num4) * 0.04445f, stackZ);
		Quaternion quaternion = Quaternion.Euler(0f, CartLayout.GetServerYaw(stack), 0f);
		float num5 = 0f;
		if (PatchPanelLayerLayout.TryGetProjectedModelBounds(item, quaternion, out var center, out var minY))
		{
			if (!ServerSectionCatalog.IsKnown(item, out var _))
			{
				position.y = 0.019f + (float)num2 * 0.04445f - minY;
			}
			num5 = center.x;
			position.x -= num5;
			if (Mathf.Abs(num5) > 0.0001f)
			{
				position.x += Mathf.Sign(num5) * 0.001f;
			}
		}
		target.SetPositionAndRotation(bay.transform.TransformPoint(position), bay.transform.rotation * quaternion);
		if (logDetails)
		{
			ModSettings.Debug($"Size-aware target: '{item.name}', {num3}U, slot {targetIndex}, level {num2}, anchor offset {num4:0.##}U, top boundary {num2 + num3}U, model center X {num5:0.000}m, target X {position.x:0.000}m.");
		}
	}

	internal static UsableObject GetHeldObject()
	{
		Il2CppReferenceArray<GameObject> il2CppReferenceArray = PlayerManager.instance?.objectInHandGO;
		if (il2CppReferenceArray == null)
		{
			return null;
		}
		for (int i = 0; i < il2CppReferenceArray.Length; i++)
		{
			GameObject gameObject;
			try
			{
				gameObject = il2CppReferenceArray[i];
			}
			catch (Exception)
			{
				continue;
			}
			if ((object)gameObject == null || ((Il2CppObjectBase)(object)gameObject).Pointer == IntPtr.Zero)
			{
				continue;
			}
			try
			{
				UsableObject usableObject = FindHeldUsable(gameObject);
				if ((object)usableObject != null)
				{
					return usableObject;
				}
			}
			catch (Exception)
			{
			}
		}
		return null;
	}

	private static UsableObject FindHeldUsable(GameObject handObject)
	{
		UsableObject component = handObject.GetComponent<UsableObject>();
		if (IsHeldUsable(component))
		{
			return component;
		}
		UsableObject componentInParent = handObject.GetComponentInParent<UsableObject>();
		if (IsHeldUsable(componentInParent))
		{
			return componentInParent;
		}
		Il2CppArrayBase<UsableObject> componentsInChildren = handObject.GetComponentsInChildren<UsableObject>(includeInactive: true);
		UsableObject usableObject = null;
		foreach (UsableObject item in componentsInChildren)
		{
			if (IsHeldUsable(item))
			{
				if (!ModuleTrayLayout.IsModule(item))
				{
					return item;
				}
				if ((object)usableObject == null)
				{
					usableObject = item;
				}
			}
		}
		return usableObject;
	}

	private static bool IsHeldUsable(UsableObject candidate)
	{
		if ((object)candidate != null && ((Il2CppObjectBase)(object)candidate).Pointer != IntPtr.Zero)
		{
			return candidate.objectInHands;
		}
		return false;
	}

	private static int FindFirstFree(Il2CppStructArray<int> used, int size)
	{
		if (used == null || size < 0)
		{
			return -1;
		}
		for (int i = 0; i < 2; i++)
		{
			int num = i * _split;
			int num2 = Math.Min(num + _split, used.Length);
			if (num >= used.Length)
			{
				break;
			}
			for (int j = num; j + size <= num2; j++)
			{
				bool flag = true;
				for (int k = j; k < j + size; k++)
				{
					if (used[k] != 0)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return j;
				}
			}
		}
		return -1;
	}

	internal static int FindFirstFreePublic(Il2CppStructArray<int> used, int size)
	{
		return FindFirstFree(used, size);
	}

	private static void ApplySplit(TrolleyLoadingBay bay, int split)
	{
		Il2CppReferenceArray<Transform> positionsOnTrolley = bay.positionsOnTrolley;
		int num = Math.Min(84, positionsOnTrolley.Length);
		for (int i = 0; i < num; i++)
		{
			Transform transform = positionsOnTrolley[i];
			if ((object)transform != null)
			{
				bool num2 = i >= split;
				int stack = (num2 ? 1 : 0);
				int num3 = (num2 ? (i - split) : i);
				float stackZ = CartLayout.GetStackZ(stack);
				Vector3 position = new Vector3(0f, 0.1267f + (float)num3 * 0.04445f, stackZ);
				Quaternion quaternion = Quaternion.Euler(0f, CartLayout.GetServerYaw(stack), 0f);
				transform.SetPositionAndRotation(bay.transform.TransformPoint(position), bay.transform.rotation * quaternion);
			}
		}
	}
}
