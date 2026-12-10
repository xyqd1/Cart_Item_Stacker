using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class PlacementPoseDiagnostics
{
	private static bool IsRelevant(UsableObject item)
	{
		if (!PatchPanelLayerLayout.IsPatchPanel(item))
		{
			return BoxLayerLayout.IsBox(item);
		}
		return true;
	}

	internal static void LogItem(string stage, TrolleyLoadingBay bay, UsableObject item)
	{
		if (ModSettings.DebugLogging && (object)bay?.transform != null && (object)item?.transform != null && IsRelevant(item))
		{
			Vector3 vector = bay.transform.InverseTransformPoint(item.transform.position);
			Vector3 eulerAngles = (Quaternion.Inverse(bay.transform.rotation) * item.transform.rotation).eulerAngles;
			Transform assignedTarget = GetAssignedTarget(bay, item);
			string value = (((object)assignedTarget == null) ? "<none>" : DescribeTransform(bay, assignedTarget));
			string value2 = "<none>";
			if (CartLocalGeometry.TryGetBounds(bay.transform, item, out var bounds))
			{
				value2 = $"center=({bounds.center.x:0.000},{bounds.center.y:0.000},{bounds.center.z:0.000}) size=({bounds.size.x:0.000},{bounds.size.y:0.000},{bounds.size.z:0.000})";
			}
			Melon<Mod>.Logger.Msg($"POSE {stage} '{item.name}': root local ({vector.x:0.000},{vector.y:0.000},{vector.z:0.000}) rot ({eulerAngles.x:0.0},{eulerAngles.y:0.0},{eulerAngles.z:0.0}); bounds {value2}; metadata slot={item.trolleySlotIndex}, stored={item.storedPosition}, inHands={item.objectInHands}, onTrolley={item.isOnTrolley}; assigned target {value}.");
		}
	}

	internal static void LogMoveTarget(string stage, TrolleyLoadingBay bay, UsableObject item, Transform target, int targetIndex)
	{
		if (ModSettings.DebugLogging && (object)bay?.transform != null && (object)item?.transform != null && IsRelevant(item))
		{
			Vector3 vector = bay.transform.InverseTransformPoint(item.transform.position);
			Vector3 vector2 = (((object)target == null) ? Vector3.zero : bay.transform.InverseTransformPoint(target.position));
			Vector3 vector3 = (((object)target == null) ? Vector3.zero : (vector2 - vector));
			Transform temporaryTransformToStoreInCorrectSpot = bay.temporaryTransformToStoreInCorrectSpot;
			Melon<Mod>.Logger.Msg($"POSE {stage} '{item.name}': MoveToStorage index={targetIndex}, root local ({vector.x:0.000},{vector.y:0.000},{vector.z:0.000}); target {(((object)target == null) ? "<none>" : DescribeTransform(bay, target))}; root-to-target delta ({vector3.x:0.000},{vector3.y:0.000},{vector3.z:0.000}); temporary target {(((object)temporaryTransformToStoreInCorrectSpot == null) ? "<none>" : DescribeTransform(bay, temporaryTransformToStoreInCorrectSpot))}.");
		}
	}

	private static Transform GetAssignedTarget(TrolleyLoadingBay bay, UsableObject item)
	{
		Il2CppReferenceArray<Transform> il2CppReferenceArray = bay?.positionsOnTrolley;
		int num = item?.trolleySlotIndex ?? (-1);
		if (il2CppReferenceArray == null || num < 0 || num >= il2CppReferenceArray.Length)
		{
			return null;
		}
		return il2CppReferenceArray[num];
	}

	private static string DescribeTransform(TrolleyLoadingBay bay, Transform target)
	{
		Vector3 vector = bay.transform.InverseTransformPoint(target.position);
		Vector3 eulerAngles = (Quaternion.Inverse(bay.transform.rotation) * target.rotation).eulerAngles;
		return $"ptr=0x{((Il2CppObjectBase)(object)target).Pointer.ToInt64():X} local ({vector.x:0.000},{vector.y:0.000},{vector.z:0.000}) rot ({eulerAngles.x:0.0},{eulerAngles.y:0.0},{eulerAngles.z:0.0})";
	}
}
