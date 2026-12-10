using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using UnityEngine;

namespace CartItemStacker;

internal static class IncomingCargoIsolation
{
	private readonly struct ColliderState
	{
		internal readonly Collider Collider;

		internal readonly bool Enabled;

		internal ColliderState(Collider collider, bool enabled)
		{
			Collider = collider;
			Enabled = enabled;
		}
	}

	private static readonly Dictionary<IntPtr, List<ColliderState>> Suppressed = new Dictionary<IntPtr, List<ColliderState>>();

	internal static bool IsSuppressed(UsableObject item)
	{
		if ((object)item != null)
		{
			return Suppressed.ContainsKey(((Il2CppObjectBase)(object)item).Pointer);
		}
		return false;
	}

	internal static void Suppress(UsableObject item)
	{
		if ((object)item?.transform == null || Suppressed.ContainsKey(((Il2CppObjectBase)(object)item).Pointer))
		{
			return;
		}
		List<ColliderState> list = new List<ColliderState>();
		foreach (Collider componentsInChild in item.GetComponentsInChildren<Collider>(includeInactive: true))
		{
			if ((object)componentsInChild != null)
			{
				list.Add(new ColliderState(componentsInChild, componentsInChild.enabled));
				componentsInChild.enabled = false;
			}
		}
		Suppressed[((Il2CppObjectBase)(object)item).Pointer] = list;
		Physics.SyncTransforms();
		ModSettings.Debug($"Suppressed {list.Count} collider(s) for incoming cargo '{item.name}'.");
	}

	internal static void Reassert(UsableObject item)
	{
		if ((object)item == null || !Suppressed.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return;
		}
		foreach (ColliderState item2 in value)
		{
			if ((object)item2.Collider != null)
			{
				item2.Collider.enabled = false;
			}
		}
		Physics.SyncTransforms();
	}

	internal static void Restore(UsableObject item)
	{
		if ((object)item == null || !Suppressed.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			return;
		}
		foreach (ColliderState item2 in value)
		{
			if ((object)item2.Collider != null)
			{
				item2.Collider.enabled = item2.Enabled;
			}
		}
		Suppressed.Remove(((Il2CppObjectBase)(object)item).Pointer);
		Physics.SyncTransforms();
		ModSettings.Debug($"Restored {value.Count} collider(s) for settled cargo '{item.name}'.");
	}

	internal static void Reset()
	{
		Suppressed.Clear();
	}
}
