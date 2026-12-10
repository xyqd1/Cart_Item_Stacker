using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class CableWheelLayout
{
	private const float BaseY = 0.14665f;

	private const float VerticalSpacing = 0.232f;

	private const float GravityMoveDuration = 0.45f;

	private const float FrontZ = 0.585f;

	private const float StackOffsetX = 0.205f;

	private static CableSpinner _pendingWheel;

	private static int _pendingSlot = -1;

	private static int _movementToken;

	internal static bool HasPendingPlacement => (object)_pendingWheel != null;

	internal static bool TryGetCableWheel(UsableObject item, out CableSpinner wheel)
	{
		wheel = item as CableSpinner;
		if ((object)wheel != null)
		{
			return true;
		}
		if ((object)item == null || ((Il2CppObjectBase)(object)item).Pointer == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			wheel = item.GetComponent<CableSpinner>();
			if ((object)wheel == null)
			{
				wheel = ModuleTrayLayout.FindInChildren<CableSpinner>(item, includeInactive: true);
			}
		}
		catch (Exception)
		{
			wheel = null;
		}
		if ((object)wheel != null)
		{
			return ((Il2CppObjectBase)(object)wheel).Pointer != IntPtr.Zero;
		}
		return false;
	}

	internal static bool IsCableWheel(UsableObject item)
	{
		CableSpinner wheel;
		return TryGetCableWheel(item, out wheel);
	}

	internal static bool IsCableSlot(int slot)
	{
		if (slot >= 130)
		{
			return slot < 146;
		}
		return false;
	}

	internal static void Reset()
	{
		_pendingWheel = null;
		_pendingSlot = -1;
		_movementToken++;
	}

	internal static void RehydrateLoaded(TrolleyLoadingBay bay, IEnumerable<UsableObject> loadedItems)
	{
		if ((object)bay?.transform == null || loadedItems == null)
		{
			return;
		}
		List<CableSpinner>[] array = new List<CableSpinner>[2]
		{
			new List<CableSpinner>(),
			new List<CableSpinner>()
		};
		foreach (UsableObject loadedItem in loadedItems)
		{
			if (TryGetCableWheel(loadedItem, out var wheel) && (object)wheel?.transform != null)
			{
				Vector3 vector = bay.transform.InverseTransformPoint(wheel.transform.position);
				int num = ((!(Math.Abs(vector.x + 0.205f) <= Math.Abs(vector.x - 0.205f))) ? 1 : 0);
				array[num].Add(wheel);
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Sort(delegate(CableSpinner left, CableSpinner right)
			{
				float y = bay.transform.InverseTransformPoint(left.transform.position).y;
				float y2 = bay.transform.InverseTransformPoint(right.transform.position).y;
				return y.CompareTo(y2);
			});
			for (int j = 0; j < array[i].Count && j < 8; j++)
			{
				CableSpinner cableSpinner = array[i][j];
				int storedPosition = (cableSpinner.trolleySlotIndex = 130 + i * 8 + j);
				cableSpinner.storedPosition = storedPosition;
			}
		}
	}

	internal static bool TryGetPendingNativeTarget(TrolleyLoadingBay bay, UsableObject item, out int slot, out Transform target)
	{
		slot = -1;
		target = null;
		if (bay?.positionsOnTrolley == null || (object)item == null || (object)_pendingWheel == null || ((Il2CppObjectBase)(object)item).Pointer != ((Il2CppObjectBase)(object)_pendingWheel).Pointer || _pendingSlot < 0 || _pendingSlot >= bay.positionsOnTrolley.Length)
		{
			return false;
		}
		slot = _pendingSlot;
		target = bay.positionsOnTrolley[slot];
		return (object)target != null;
	}

	internal static bool PreparePlacement(TrolleyLoadingBay bay, CableSpinner wheel)
	{
		_pendingWheel = null;
		_pendingSlot = -1;
		if (bay?.positionsOnTrolley == null || bay.usedPositions == null || (object)wheel == null)
		{
			return false;
		}
		int[] array = new int[2];
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (!IsCableWheel(item) || item.objectInHands || ((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)wheel).Pointer)
			{
				continue;
			}
			int trolleySlotIndex = item.trolleySlotIndex;
			if (IsCableSlot(trolleySlotIndex))
			{
				int num = (trolleySlotIndex - 130) / 8;
				if (num >= 0 && num < array.Length)
				{
					array[num]++;
				}
			}
		}
		int num2 = ((array[0] > array[1]) ? 1 : 0);
		if (!CapacityRules.CanAddCableSpool(array[num2], ModSettings.CableSpoolsPerStack))
		{
			num2 = 1 - num2;
			if (!CapacityRules.CanAddCableSpool(array[num2], ModSettings.CableSpoolsPerStack))
			{
				Melon<Mod>.Logger.Warning($"Both cable-wheel stacks are full ({ModSettings.CableSpoolsPerStack} wheels each).");
				return false;
			}
		}
		int num3 = array[num2];
		int num4 = 130 + num2 * 8 + num3;
		SetTargetPose(bay, bay.positionsOnTrolley[num4], num4);
		wheel.sizeInU = 1;
		TrolleyContext.Register(wheel);
		for (int i = 0; i < num4 && i < bay.usedPositions.Length; i++)
		{
			if (bay.usedPositions[i] == 0)
			{
				bay.usedPositions[i] = 1;
			}
		}
		bay.usedPositions[num4] = 0;
		_pendingWheel = wheel;
		_pendingSlot = num4;
		ModSettings.Debug($"Prepared cable wheel for front stack {num2 + 1}, level {num3 + 1}.");
		return true;
	}

	internal static void CompletePlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingWheel != null)
		{
			CableSpinner pendingWheel = _pendingWheel;
			if ((object)DynamicTargetAllocator.GetHeldObject() == null)
			{
				pendingWheel.trolleySlotIndex = _pendingSlot;
				pendingWheel.storedPosition = _pendingSlot;
				pendingWheel.isOnTrolley = true;
				Arrange(bay, "cable placement");
			}
			else
			{
				TrolleyContext.Unregister(pendingWheel);
				BoxLayerLayout.RebuildLayerReservations(bay);
			}
			_pendingWheel = null;
			_pendingSlot = -1;
		}
	}

	internal static bool CancelPendingPlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingWheel == null)
		{
			return false;
		}
		TrolleyContext.Unregister(_pendingWheel);
		_pendingWheel = null;
		_pendingSlot = -1;
		BoxLayerLayout.RebuildLayerReservations(bay);
		return true;
	}

	internal static void Arrange(TrolleyLoadingBay bay, string reason)
	{
		if (bay?.positionsOnTrolley == null)
		{
			return;
		}
		int movementToken = ++_movementToken;
		bool flag = reason.Contains("extraction", StringComparison.OrdinalIgnoreCase);
		List<CableSpinner>[] array = new List<CableSpinner>[2]
		{
			new List<CableSpinner>(),
			new List<CableSpinner>()
		};
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (TryGetCableWheel(item, out var wheel) && !wheel.objectInHands)
			{
				int trolleySlotIndex = wheel.trolleySlotIndex;
				int val = (IsCableSlot(trolleySlotIndex) ? ((trolleySlotIndex - 130) / 8) : 0);
				val = Math.Max(0, Math.Min(1, val));
				array[val].Add(wheel);
			}
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Sort((CableSpinner left, CableSpinner right) => left.trolleySlotIndex.CompareTo(right.trolleySlotIndex));
			for (int j = 0; j < array[i].Count && j < 8; j++)
			{
				int num = 130 + i * 8 + j;
				CableSpinner cableSpinner = array[i][j];
				int trolleySlotIndex2 = cableSpinner.trolleySlotIndex;
				SetTargetPose(bay, bay.positionsOnTrolley[num], num);
				if (IsCableSlot(trolleySlotIndex2) && trolleySlotIndex2 < bay.positionsOnTrolley.Length && (object)bay.positionsOnTrolley[trolleySlotIndex2] != null && trolleySlotIndex2 != num)
				{
					Vector3 vector = cableSpinner.transform.position + bay.positionsOnTrolley[num].position - bay.positionsOnTrolley[trolleySlotIndex2].position;
					if (flag)
					{
						MelonCoroutines.Start(StoredCargoMotion.AnimateAbsolute(cableSpinner, vector, bay.positionsOnTrolley[num].rotation, ModSettings.GetAnimationDuration(0.45f), StoredCargoMotion.PositionEasing.SmoothStep, StoredCargoMotion.RotationMotion.Interpolate, () => movementToken == _movementToken));
					}
					else
					{
						cableSpinner.transform.SetPositionAndRotation(vector, bay.positionsOnTrolley[num].rotation);
					}
				}
				else if (!IsCableSlot(trolleySlotIndex2))
				{
					cableSpinner.transform.SetPositionAndRotation(bay.positionsOnTrolley[num].position, bay.positionsOnTrolley[num].rotation);
				}
				else
				{
					cableSpinner.transform.rotation = bay.positionsOnTrolley[num].rotation;
				}
				cableSpinner.trolleySlotIndex = num;
				cableSpinner.storedPosition = num;
				cableSpinner.isOnTrolley = true;
			}
		}
		BoxLayerLayout.RebuildLayerReservations(bay);
		ModSettings.Debug("Arranged twin cable-wheel stacks after " + reason + ".");
	}

	internal static void ApplyTargetPose(TrolleyLoadingBay bay, Transform target, int slot)
	{
		SetTargetPose(bay, target, slot);
	}

	private static void SetTargetPose(TrolleyLoadingBay bay, Transform target, int slot)
	{
		if ((object)bay?.transform != null && (object)target != null && IsCableSlot(slot))
		{
			int num = slot - 130;
			int num2 = num / 8;
			int num3 = num % 8;
			float x = ((num2 == 0) ? (-0.205f) : 0.205f);
			Vector3 position = new Vector3(x, 0.14665f + (float)num3 * 0.232f, 0.585f);
			Quaternion quaternion = Quaternion.Euler(0f, 0f, 270f);
			Quaternion quaternion2 = Quaternion.Euler(155f, 0f, 0f);
			Quaternion quaternion3 = quaternion * quaternion2;
			target.SetPositionAndRotation(bay.transform.TransformPoint(position), bay.transform.rotation * quaternion3);
		}
	}
}
