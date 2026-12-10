using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace CartItemStacker;

internal static class TrolleyContext
{
	internal static TrolleyLoadingBay Current;

	internal static readonly List<UsableObject> Items = new List<UsableObject>();

	internal static bool SaveItemsDiscovered;

	internal static readonly HashSet<IntPtr> UnassignedLoadItems = new HashSet<IntPtr>();

	internal static bool LayoutEnabled;

	internal static bool PendingDisable;

	internal static void Register(UsableObject item)
	{
		if ((object)item == null)
		{
			return;
		}
		for (int i = 0; i < Items.Count; i++)
		{
			UsableObject usableObject = Items[i];
			if ((object)usableObject != null && ((Il2CppObjectBase)(object)usableObject).Pointer == ((Il2CppObjectBase)(object)item).Pointer)
			{
				if (item is SFPBox && !(usableObject is SFPBox))
				{
					Items[i] = item;
				}
				return;
			}
		}
		Items.Add(item);
	}

	internal static void Unregister(UsableObject item)
	{
		if ((object)item != null)
		{
			Items.RemoveAll((UsableObject existing) => (object)existing == null || ((Il2CppObjectBase)(object)existing).Pointer == ((Il2CppObjectBase)(object)item).Pointer);
		}
	}

	internal static bool IsRegistered(UsableObject item)
	{
		if ((object)item == null)
		{
			return false;
		}
		foreach (UsableObject item2 in Items)
		{
			if ((object)item2 != null && ((Il2CppObjectBase)(object)item2).Pointer == ((Il2CppObjectBase)(object)item).Pointer)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool HasCargo()
	{
		for (int num = Items.Count - 1; num >= 0; num--)
		{
			UsableObject usableObject = Items[num];
			if ((object)usableObject == null)
			{
				Items.RemoveAt(num);
			}
			else
			{
				try
				{
					if (usableObject.isOnTrolley && !usableObject.objectInHands)
					{
						return true;
					}
				}
				catch (Exception)
				{
					return true;
				}
			}
		}
		return false;
	}

	internal static void ExcludeUnassignedLoadItem(UsableObject item)
	{
		UnassignedLoadItems.Add(((Il2CppObjectBase)(object)item).Pointer);
	}

	internal static void DiscoverSaveItemsOnce(int trolleyStorageUid)
	{
		if (SaveItemsDiscovered || (object)Current == null || Current.positionsOnTrolley == null)
		{
			return;
		}
		SaveItemsDiscovered = true;
		Il2CppReferenceArray<Transform> positionsOnTrolley = Current.positionsOnTrolley;
		foreach (UsableObject item in UnityEngine.Object.FindObjectsOfType<UsableObject>())
		{
			if ((object)item != null && (object)item.transform != null && !UnassignedLoadItems.Contains(((Il2CppObjectBase)(object)item).Pointer))
			{
				int trolleySlotIndex = item.trolleySlotIndex;
				if (trolleySlotIndex >= 0 && trolleySlotIndex < positionsOnTrolley.Length && (object)positionsOnTrolley[trolleySlotIndex] != null && (object)item.currentRackPosition == null && item.storageUID == trolleyStorageUid)
				{
					Register(item);
				}
			}
		}
		ModSettings.Debug($"Recovered {Items.Count} trolley item(s) for savegame compaction.");
	}
}
