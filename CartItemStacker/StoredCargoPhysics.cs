using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class StoredCargoPhysics
{
	internal static bool EnsureOwnKinematicBody(UsableObject item, string reason)
	{
		if ((object)item?.gameObject == null)
		{
			return false;
		}
		Rigidbody component = item.GetComponent<Rigidbody>();
		bool flag = false;
		if ((object)component == null)
		{
			item.RestoreRigidbody();
			component = item.GetComponent<Rigidbody>();
			flag = (object)component != null;
		}
		if ((object)component == null)
		{
			Melon<Mod>.Logger.Warning($"Could not give stored item '{item.name}' its own Rigidbody during {reason}; its colliders will remain suppressed.");
			return false;
		}
		bool flag2 = !component.isKinematic;
		if (flag2)
		{
			component.linearVelocity = Vector3.zero;
			component.angularVelocity = Vector3.zero;
			component.isKinematic = true;
		}
		if (flag || flag2)
		{
			ModSettings.Debug($"Normalized stored cargo physics for '{item.name}' during {reason}: restoredBody={flag}, changedToKinematic={flag2}.");
		}
		return true;
	}
}
