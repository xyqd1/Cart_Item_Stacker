using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class TrolleyPhysicsIsolation
{
	private readonly struct CollisionPair
	{
		internal readonly Collider Item;

		internal readonly Collider Trolley;

		internal readonly bool OwnedByMod;

		internal CollisionPair(Collider item, Collider trolley, bool ownedByMod)
		{
			Item = item;
			Trolley = trolley;
			OwnedByMod = ownedByMod;
		}
	}

	private static TrolleyLoadingBay _bay;

	private static Collider[] _trolleyColliders = Array.Empty<Collider>();

	private static readonly Dictionary<IntPtr, List<CollisionPair>> TrackedPairs = new Dictionary<IntPtr, List<CollisionPair>>();

	internal static void Reset()
	{
		TrackedPairs.Clear();
		_trolleyColliders = Array.Empty<Collider>();
		_bay = null;
	}

	internal static void Attach(TrolleyLoadingBay bay)
	{
		_bay = bay;
		TrackedPairs.Clear();
		List<Collider> list = new List<Collider>();
		HashSet<IntPtr> hashSet = new HashSet<IntPtr>();
		Collider[] array = (((object)bay?.transform?.root == null) ? Array.Empty<Collider>() : ((Collider[]?)bay.transform.root.GetComponentsInChildren<Collider>(includeInactive: true)));
		foreach (Collider collider in array)
		{
			if ((object)collider != null && !collider.isTrigger && !IsRegisteredCargoCollider(collider) && hashSet.Add(((Il2CppObjectBase)(object)collider).Pointer))
			{
				list.Add(collider);
			}
		}
		_trolleyColliders = list.ToArray();
		ModSettings.Debug($"Cached {_trolleyColliders.Length} trolley collider(s) for event-driven cargo isolation.");
	}

	internal static void IgnoreStoredItem(UsableObject item)
	{
		if ((object)item == null || (object)item.transform == null || (object)_bay == null)
		{
			return;
		}
		if (TrackedPairs.ContainsKey(((Il2CppObjectBase)(object)item).Pointer))
		{
			Reassert(item);
			return;
		}
		Il2CppArrayBase<Collider> componentsInChildren = item.GetComponentsInChildren<Collider>(includeInactive: true);
		List<CollisionPair> list = new List<CollisionPair>();
		int num = 0;
		int num2 = 0;
		foreach (Collider item2 in componentsInChildren)
		{
			if ((object)item2 == null || item2.isTrigger)
			{
				continue;
			}
			Collider[] trolleyColliders = _trolleyColliders;
			foreach (Collider collider in trolleyColliders)
			{
				if ((object)collider == null || collider.isTrigger || ((Il2CppObjectBase)(object)collider).Pointer == ((Il2CppObjectBase)(object)item2).Pointer || (object)collider.transform == null || collider.transform.IsChildOf(item.transform))
				{
					continue;
				}
				try
				{
					if (Physics.GetIgnoreCollision(item2, collider))
					{
						num2++;
						list.Add(new CollisionPair(item2, collider, ownedByMod: false));
					}
					else
					{
						Physics.IgnoreCollision(item2, collider, ignore: true);
						list.Add(new CollisionPair(item2, collider, ownedByMod: true));
						num++;
					}
				}
				catch (Exception ex)
				{
					Melon<Mod>.Logger.Warning("Could not isolate one collider pair for '" + item.name + "': " + ex.Message);
				}
			}
		}
		TrackedPairs[((Il2CppObjectBase)(object)item).Pointer] = list;
		Physics.SyncTransforms();
		ModSettings.Debug($"Tracked {list.Count} item-trolley collision pair(s) for '{item.name}' ({num} changed, {num2} pre-existing).");
	}

	internal static void RestoreItem(UsableObject item)
	{
		if ((object)item == null || !TrackedPairs.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return;
		}
		int num = 0;
		foreach (CollisionPair item2 in value)
		{
			try
			{
				if ((object)item2.Item != null && (object)item2.Trolley != null && item2.OwnedByMod)
				{
					Physics.IgnoreCollision(item2.Item, item2.Trolley, ignore: false);
					num++;
				}
			}
			catch (Exception ex)
			{
				Melon<Mod>.Logger.Warning("Could not restore one collider pair for '" + item.name + "': " + ex.Message);
			}
		}
		TrackedPairs.Remove(((Il2CppObjectBase)(object)item).Pointer);
		Physics.SyncTransforms();
		ModSettings.Debug($"Restored {num} item-trolley collision pair(s) for '{item.name}'.");
	}

	internal static int Reassert(UsableObject item)
	{
		if ((object)item == null || !TrackedPairs.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return 0;
		}
		int num = 0;
		foreach (CollisionPair item2 in value)
		{
			try
			{
				if ((object)item2.Item != null && (object)item2.Trolley != null)
				{
					Physics.IgnoreCollision(item2.Item, item2.Trolley, ignore: true);
					num++;
				}
			}
			catch (Exception)
			{
			}
		}
		return num;
	}

	private static bool IsRegisteredCargoCollider(Collider collider)
	{
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item != null && (object)item.transform != null && ((object)_bay?.transform == null || !_bay.transform.IsChildOf(item.transform)) && collider.transform.IsChildOf(item.transform))
			{
				return true;
			}
		}
		return false;
	}
}
