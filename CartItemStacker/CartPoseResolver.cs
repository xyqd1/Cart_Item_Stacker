using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CartItemStacker;

internal static class CartPoseResolver
{
	internal static void ApplyLayoutAnchorPose(TrolleyLoadingBay bay, UsableObject item, Transform target)
	{
		if ((object)bay != null && (object)item != null && (object)target != null)
		{
			int num = FindTargetIndex(bay, target);
			if (ModuleTrayLayout.TryGetTray(item, out var _))
			{
				ModuleTrayLayout.ApplyTargetPose(bay, target, num);
			}
			else if (PatchPanelLayerLayout.IsPatchPanel(item))
			{
				PatchPanelLayerLayout.ApplyPose(bay, target, item);
			}
			else if (CableWheelLayout.IsCableWheel(item))
			{
				CableWheelLayout.ApplyTargetPose(bay, target, num);
			}
			else if (BoxLayerLayout.IsBox(item))
			{
				BoxLayerLayout.ApplyPose(bay, target, item);
			}
			else if (num >= 0)
			{
				DynamicTargetAllocator.ApplyServerTargetPose(bay, target, item, num, logDetails: true);
			}
			else
			{
				target.rotation = bay.transform.rotation * Quaternion.Euler(0f, CartLayout.GetServerYaw(0), 0f);
			}
		}
	}

	internal static bool ApplyStorageRootPose(TrolleyLoadingBay bay, UsableObject item, Transform target, int requestedSlot, out int logicalSlot)
	{
		logicalSlot = ResolveLogicalSlot(bay, item, target, requestedSlot);
		if ((object)bay?.transform == null || (object)item == null || (object)target == null)
		{
			return false;
		}
		if (BoxLayerLayout.IsBox(item))
		{
			return BoxLayerLayout.ApplyResolvedRootPose(bay, target, item);
		}
		if (ModuleTrayLayout.TryGetTray(item, out var _))
		{
			return ModuleTrayLayout.ApplyResolvedRootPose(bay, target, logicalSlot);
		}
		if (PatchPanelLayerLayout.IsPatchPanel(item))
		{
			PatchPanelLayerLayout.ApplyPose(bay, target, item);
			return true;
		}
		if (CableWheelLayout.IsCableWheel(item))
		{
			if (!CableWheelLayout.IsCableSlot(logicalSlot))
			{
				return false;
			}
			CableWheelLayout.ApplyTargetPose(bay, target, logicalSlot);
			return true;
		}
		if (logicalSlot < 0 || logicalSlot >= 84 || !ServerSectionCatalog.IsEquipment(item))
		{
			return false;
		}
		DynamicTargetAllocator.ApplyServerTargetPose(bay, target, item, logicalSlot, logDetails: true);
		if (DynamicTargetAllocator.TryGetPendingEquipmentPose(item, out var _, out var extraLocalY) && Mathf.Abs(extraLocalY) > 0.0001f)
		{
			target.position += bay.transform.TransformVector(new Vector3(0f, extraLocalY, 0f));
		}
		return true;
	}

	private static int ResolveLogicalSlot(TrolleyLoadingBay bay, UsableObject item, Transform target, int requestedSlot)
	{
		if (ModuleTrayLayout.TryGetPendingSlot(item, out var slot))
		{
			return slot;
		}
		if (PatchPanelLayerLayout.TryGetPendingNativeTarget(bay, item, out var slot2, out var target2))
		{
			return slot2;
		}
		if (CableWheelLayout.TryGetPendingNativeTarget(bay, item, out var slot3, out target2))
		{
			return slot3;
		}
		if (DynamicTargetAllocator.TryGetPendingEquipmentPose(item, out var slot4, out var _))
		{
			return slot4;
		}
		if (requestedSlot >= 0 && requestedSlot < 146)
		{
			return requestedSlot;
		}
		int num = item?.trolleySlotIndex ?? (-1);
		if (num >= 0 && num < 146)
		{
			return num;
		}
		return FindTargetIndex(bay, target);
	}

	private static int FindTargetIndex(TrolleyLoadingBay bay, Transform selected)
	{
		Il2CppReferenceArray<Transform> il2CppReferenceArray = bay?.positionsOnTrolley;
		if (il2CppReferenceArray == null || (object)selected == null)
		{
			return -1;
		}
		for (int i = 0; i < il2CppReferenceArray.Length; i++)
		{
			Transform transform = il2CppReferenceArray[i];
			if ((object)transform != null && ((Il2CppObjectBase)(object)transform).Pointer == ((Il2CppObjectBase)(object)selected).Pointer)
			{
				return i;
			}
		}
		return -1;
	}
}
