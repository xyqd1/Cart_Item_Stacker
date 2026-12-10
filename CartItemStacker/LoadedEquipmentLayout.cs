using System;
using System.Collections.Generic;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class LoadedEquipmentLayout
{
	internal static int RehydrateLoaded(TrolleyLoadingBay bay, List<UsableObject> loadedItems)
	{
		if ((object)bay?.transform == null || loadedItems == null)
		{
			return 0;
		}
		List<UsableObject>[] array = new List<UsableObject>[2]
		{
			new List<UsableObject>(),
			new List<UsableObject>()
		};
		foreach (UsableObject loadedItem in loadedItems)
		{
			if (IsEquipment(loadedItem) && (object)loadedItem?.transform != null)
			{
				Vector3 vector = bay.transform.InverseTransformPoint(loadedItem.transform.position);
				int num = ((!(Math.Abs(vector.z - CartLayout.GetStackZ(0)) <= Math.Abs(vector.z - CartLayout.GetStackZ(1)))) ? 1 : 0);
				array[num].Add(loadedItem);
			}
		}
		int num2 = 0;
		int[] array2 = new int[2];
		List<(UsableObject, int, int)> list = new List<(UsableObject, int, int)>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Sort(delegate(UsableObject left, UsableObject right)
			{
				Vector3 vector2 = bay.transform.InverseTransformPoint(left.transform.position);
				Vector3 vector3 = bay.transform.InverseTransformPoint(right.transform.position);
				int num5 = vector2.y.CompareTo(vector3.y);
				return (num5 != 0) ? num5 : vector2.x.CompareTo(vector3.x);
			});
			foreach (UsableObject item4 in array[i])
			{
				int num3 = Math.Max(1, item4.sizeInU);
				if (!CapacityRules.CanAddEquipmentHeight(array2[i], num3, 42))
				{
					list.Add((item4, i, num3));
					continue;
				}
				Assign(item4, i, num3, array2);
				num2++;
			}
		}
		foreach (var item5 in list)
		{
			UsableObject item = item5.Item1;
			int item2 = item5.Item2;
			int item3 = item5.Item3;
			int num4 = CapacityRules.ChooseLoadedEquipmentStack(item2, item3, array2, 42);
			if (num4 >= 0)
			{
				Assign(item, num4, item3, array2);
				num2++;
				continue;
			}
			loadedItems.Remove(item);
			TrolleyContext.ExcludeUnassignedLoadItem(item);
			Melon<Mod>.Logger.Warning($"Loaded equipment '{item.name}' ({item3}U) fits neither " + "stack and was left at its native saved pose.");
		}
		return num2;
	}

	private static void Assign(UsableObject item, int stack, int size, int[] heights)
	{
		int storedPosition = (item.trolleySlotIndex = stack * 42 + heights[stack]);
		item.storedPosition = storedPosition;
		item.isOnTrolley = true;
		heights[stack] += size;
	}

	private static bool IsEquipment(UsableObject item)
	{
		if ((object)item != null && !BoxLayerLayout.IsBox(item) && !PatchPanelLayerLayout.IsPatchPanel(item) && !ModuleTrayLayout.IsTray(item) && !CableWheelLayout.IsCableWheel(item))
		{
			return ServerSectionCatalog.IsEquipment(item);
		}
		return false;
	}
}
