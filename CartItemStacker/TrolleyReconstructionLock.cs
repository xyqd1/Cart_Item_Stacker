using System;
using System.Collections.Generic;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class TrolleyReconstructionLock
{
	private readonly struct BodyState
	{
		internal readonly Rigidbody Body;

		internal readonly RigidbodyConstraints Constraints;

		internal readonly bool WasSleeping;

		internal readonly Vector3 LinearVelocity;

		internal readonly Vector3 AngularVelocity;

		internal BodyState(Rigidbody body)
		{
			Body = body;
			Constraints = body.constraints;
			WasSleeping = body.IsSleeping();
			LinearVelocity = body.linearVelocity;
			AngularVelocity = body.angularVelocity;
		}
	}

	private static readonly List<BodyState> Bodies = new List<BodyState>();

	private static TrolleyLoadingBay _bay;

	private static Transform _root;

	private static Vector3 _position;

	private static Quaternion _rotation;

	private static PushTrolleyHandle _handle;

	private static bool _handleWasEnabled;

	private static bool _active;

	internal static bool Active => _active;

	internal static void Begin(TrolleyLoadingBay bay)
	{
		CancelAndRestore("replacement reconstruction");
		if ((object)bay?.transform?.root == null)
		{
			return;
		}
		_bay = bay;
		_root = bay.transform.root;
		_position = _root.position;
		_rotation = _root.rotation;
		_handle = ModuleTrayLayout.FindInChildren<PushTrolleyHandle>(_root, includeInactive: true);
		if ((object)_handle != null)
		{
			_handleWasEnabled = _handle.enabled;
			_handle.enabled = false;
		}
		Bodies.Clear();
		foreach (Rigidbody componentsInChild in _root.GetComponentsInChildren<Rigidbody>(includeInactive: true))
		{
			if ((object)componentsInChild != null && !BelongsToRegisteredCargo(componentsInChild.transform))
			{
				BodyState item = new BodyState(componentsInChild);
				Bodies.Add(item);
				if (!componentsInChild.isKinematic)
				{
					componentsInChild.linearVelocity = Vector3.zero;
					componentsInChild.angularVelocity = Vector3.zero;
					componentsInChild.constraints = RigidbodyConstraints.FreezeAll;
					componentsInChild.Sleep();
				}
			}
		}
		Physics.SyncTransforms();
		_active = true;
		Melon<Mod>.Logger.Msg($"Locked trolley reconstruction frame at {Format(_position)} with {Bodies.Count} chassis Rigidbody state(s); handle interaction was {(_handleWasEnabled ? "enabled" : "disabled")}.");
		foreach (BodyState body in Bodies)
		{
			ModSettings.Debug($"Pre-lock trolley body '{HierarchyPath(body.Body?.transform)}': constraints={body.Constraints}, sleeping={body.WasSleeping}, velocity={Format(body.LinearVelocity)}m/s, angularVelocity={Format(body.AngularVelocity)}rad/s.");
		}
	}

	internal static void End(string reason)
	{
		if (!_active)
		{
			return;
		}
		try
		{
			if ((object)_root != null)
			{
				_root.SetPositionAndRotation(_position, _rotation);
			}
			Physics.SyncTransforms();
			foreach (BodyState body2 in Bodies)
			{
				Rigidbody body = body2.Body;
				if ((object)body != null)
				{
					if (!body.isKinematic)
					{
						body.linearVelocity = Vector3.zero;
						body.angularVelocity = Vector3.zero;
					}
					body.constraints = body2.Constraints;
					if (body2.WasSleeping)
					{
						body.Sleep();
					}
					else
					{
						body.WakeUp();
					}
				}
			}
			if ((object)_handle != null)
			{
				_handle.enabled = _handleWasEnabled;
			}
			Physics.SyncTransforms();
			Melon<Mod>.Logger.Msg("Released trolley reconstruction lock after " + reason + "; original constraints and handle state restored with zero linear and angular velocity.");
		}
		catch (Exception ex)
		{
			Melon<Mod>.Logger.Warning("Could not fully restore trolley reconstruction lock: " + ex.Message);
		}
		finally
		{
			Bodies.Clear();
			_bay = null;
			_root = null;
			_handle = null;
			_active = false;
		}
	}

	internal static void CancelAndRestore(string reason)
	{
		End(reason);
	}

	private static bool BelongsToRegisteredCargo(Transform transform)
	{
		if ((object)transform == null)
		{
			return false;
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item?.transform != null && (((Il2CppObjectBase)(object)transform).Pointer == ((Il2CppObjectBase)(object)item.transform).Pointer || transform.IsChildOf(item.transform)))
			{
				return true;
			}
		}
		return false;
	}

	private static string HierarchyPath(Transform transform)
	{
		if ((object)transform == null)
		{
			return "<none>";
		}
		List<string> list = new List<string>();
		Transform transform2 = transform;
		int num = 0;
		while ((object)transform2 != null && num < 12)
		{
			list.Add(transform2.name);
			transform2 = transform2.parent;
			num++;
		}
		list.Reverse();
		return string.Join("/", list);
	}

	private static string Format(Vector3 value)
	{
		return $"({value.x:0.000},{value.y:0.000},{value.z:0.000})";
	}
}
