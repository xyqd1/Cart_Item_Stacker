using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class TrolleyPhysicsDiagnostics
{
	[CompilerGenerated]
	private sealed class _003CLogDelayedSnapshots_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int generation;

		public UsableObject item;

		public TrolleyLoadingBay bay;

		public string reason;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CLogDelayedSnapshots_003Ed__15(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (!IsCurrent(generation, item))
				{
					return false;
				}
				LogSnapshot(bay, item, "delayed t=1.00s");
				_003C_003E2__current = new WaitForSeconds(4f);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				if (!IsCurrent(generation, item))
				{
					return false;
				}
				LogSnapshot(bay, item, "delayed t=5.00s");
				_003C_003E2__current = new WaitForSeconds(7f);
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				if (!IsCurrent(generation, item))
				{
					return false;
				}
				LogSnapshot(bay, item, "delayed t=12.00s");
				ModSettings.Debug($"Physics diagnostic window completed for '{item.name}' after {reason}.");
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private const float DiagnosticWindowSeconds = 15f;

	private static int _generation;

	private static float _armedUntil;

	private static IntPtr _subjectPointer;

	private static string _subjectName = "<none>";

	private static string _reason = "<none>";

	private static Vector3 _baselinePosition;

	private static Quaternion _baselineRotation = Quaternion.identity;

	private static readonly HashSet<IntPtr> ProbedObjects = new HashSet<IntPtr>();

	internal static void Reset()
	{
		_generation++;
		_armedUntil = 0f;
		_subjectPointer = IntPtr.Zero;
		_subjectName = "<none>";
		_reason = "<none>";
		_baselinePosition = Vector3.zero;
		_baselineRotation = Quaternion.identity;
		ProbedObjects.Clear();
	}

	internal static void ArmInitialization(TrolleyLoadingBay bay, IReadOnlyList<UsableObject> loadedItems, string reason)
	{
		if (!ModSettings.DebugLogging || (object)bay?.transform?.root == null)
		{
			return;
		}
		_generation++;
		_armedUntil = Time.realtimeSinceStartup + 30f;
		_subjectPointer = IntPtr.Zero;
		_subjectName = "<save-load reconstruction>";
		_reason = reason;
		CaptureBaseline(bay);
		AttachTrolleyHierarchy(bay);
		if (loadedItems != null)
		{
			foreach (UsableObject loadedItem in loadedItems)
			{
				AttachProbe(loadedItem?.gameObject);
			}
		}
		LogSnapshot(bay, null, "initialization armed before staging");
	}

	internal static void LogInitializationStep(TrolleyLoadingBay bay, string stage)
	{
		if (ModSettings.DebugLogging && !(Time.realtimeSinceStartup > _armedUntil) && !(_subjectPointer != IntPtr.Zero) && !(_subjectName != "<save-load reconstruction>"))
		{
			LogSnapshot(bay, null, stage);
		}
	}

	internal static void CompleteInitialization(TrolleyLoadingBay bay)
	{
		if (ModSettings.DebugLogging && !(_subjectName != "<save-load reconstruction>"))
		{
			_armedUntil = Time.realtimeSinceStartup + 15f;
			LogSnapshot(bay, null, "initialization completed after collider restore");
		}
	}

	internal static void Arm(TrolleyLoadingBay bay, UsableObject item, string reason)
	{
		if (!ModSettings.DebugLogging || (object)bay?.transform == null || (object)item == null)
		{
			return;
		}
		_generation++;
		int generation = _generation;
		_armedUntil = Time.realtimeSinceStartup + 15f;
		_subjectPointer = ((Il2CppObjectBase)(object)item).Pointer;
		_subjectName = item.name;
		_reason = reason;
		CaptureBaseline(bay);
		AttachTrolleyHierarchy(bay);
		AttachProbe(item.gameObject);
		foreach (UsableObject item2 in TrolleyContext.Items)
		{
			if ((object)item2 != null && !item2.objectInHands && item2.isOnTrolley)
			{
				AttachProbe(item2.gameObject);
			}
		}
		LogSnapshot(bay, item, "armed t=0.00s");
		MelonCoroutines.Start(LogDelayedSnapshots(generation, bay, item, reason));
	}

	internal static void RecordCollision(GameObject receiver, Collision collision)
	{
		if (!ModSettings.DebugLogging || Time.realtimeSinceStartup > _armedUntil || (object)receiver == null || collision == null)
		{
			return;
		}
		try
		{
			Rigidbody body = FindBody(receiver);
			Melon<Mod>.Logger.Msg("PHYSICS COLLISION during placement diagnostic: receiver='" + HierarchyPath(receiver.transform) + "', other='" + TryGetOtherPath(collision) + "', relativeVelocity=" + TryGetRelativeVelocity(collision) + ", contacts=" + TryGetContactCount(collision) + ", receiverBody=" + DescribeBody(body) + ", " + $"subject='{_subjectName}', reason='{_reason}'.");
		}
		catch (Exception ex)
		{
			Melon<Mod>.Logger.Warning("Could not record trolley collision diagnostic: " + ex.Message);
		}
	}

	[IteratorStateMachine(typeof(_003CLogDelayedSnapshots_003Ed__15))]
	private static IEnumerator LogDelayedSnapshots(int generation, TrolleyLoadingBay bay, UsableObject item, string reason)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLogDelayedSnapshots_003Ed__15(0)
		{
			generation = generation,
			bay = bay,
			item = item,
			reason = reason
		};
	}

	private static bool IsCurrent(int generation, UsableObject item)
	{
		if (generation == _generation && (object)item != null)
		{
			return ((Il2CppObjectBase)(object)item).Pointer == _subjectPointer;
		}
		return false;
	}

	private static void LogSnapshot(TrolleyLoadingBay bay, UsableObject item, string stage)
	{
		try
		{
			Transform transform = bay?.transform?.root;
			Rigidbody body = FindTrolleyBody(bay);
			Rigidbody body2 = item?.GetComponent<Rigidbody>();
			string value = (((object)item?.transform?.parent == null) ? "<none>" : HierarchyPath(item.transform.parent));
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			foreach (UsableObject item2 in TrolleyContext.Items)
			{
				if ((object)item2 == null || item2.objectInHands || !item2.isOnTrolley)
				{
					continue;
				}
				num++;
				Rigidbody component = item2.GetComponent<Rigidbody>();
				if ((object)component != null)
				{
					num2++;
					if (component.isKinematic)
					{
						num3++;
					}
				}
			}
			Melon<Mod>.Logger.Msg($"PHYSICS SNAPSHOT {stage}: subject='{item?.name ?? "<null>"}', subjectBody={DescribeBody(body2)}, parent='{value}', trolleyBody={DescribeBody(body)}, trolleyPosition={Format(transform?.position ?? Vector3.zero)}, trolleyRotation={Format(transform?.eulerAngles ?? Vector3.zero)}, positionDelta={Format((transform?.position ?? Vector3.zero) - _baselinePosition)}, rotationDelta={Quaternion.Angle(_baselineRotation, transform?.rotation ?? Quaternion.identity):0.000}deg, cargoBodies={num2}/{num}, kinematicCargoBodies={num3}/{num2}.");
		}
		catch (Exception ex)
		{
			Melon<Mod>.Logger.Warning("Could not capture trolley physics snapshot: " + ex.Message);
		}
	}

	private static void AttachProbe(GameObject gameObject)
	{
		if ((object)gameObject != null && ProbedObjects.Add(((Il2CppObjectBase)(object)gameObject).Pointer) && (object)gameObject.GetComponent<TrolleyCollisionProbe>() == null)
		{
			gameObject.AddComponent<TrolleyCollisionProbe>();
		}
	}

	private static void AttachTrolleyHierarchy(TrolleyLoadingBay bay)
	{
		Transform transform = bay?.transform?.root;
		if ((object)transform == null)
		{
			return;
		}
		AttachProbe(transform.gameObject);
		foreach (Rigidbody componentsInChild in transform.GetComponentsInChildren<Rigidbody>(includeInactive: true))
		{
			AttachProbe(componentsInChild?.gameObject);
		}
		foreach (Collider componentsInChild2 in transform.GetComponentsInChildren<Collider>(includeInactive: true))
		{
			AttachProbe(componentsInChild2?.gameObject);
		}
	}

	private static void CaptureBaseline(TrolleyLoadingBay bay)
	{
		Transform obj = bay?.transform?.root;
		_baselinePosition = obj?.position ?? Vector3.zero;
		_baselineRotation = obj?.rotation ?? Quaternion.identity;
	}

	private static Rigidbody FindTrolleyBody(TrolleyLoadingBay bay)
	{
		Rigidbody rigidbody = bay?.GetComponentInParent<Rigidbody>();
		if ((object)rigidbody != null && !BelongsToCargo(rigidbody.transform))
		{
			return rigidbody;
		}
		Transform transform = bay?.transform?.root;
		if ((object)transform == null)
		{
			return null;
		}
		foreach (Rigidbody componentsInChild in transform.GetComponentsInChildren<Rigidbody>(includeInactive: true))
		{
			if ((object)componentsInChild != null && !BelongsToCargo(componentsInChild.transform))
			{
				return componentsInChild;
			}
		}
		return null;
	}

	private static bool BelongsToCargo(Transform transform)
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

	private static Rigidbody FindBody(GameObject gameObject)
	{
		if ((object)gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<Rigidbody>() ?? gameObject.GetComponentInParent<Rigidbody>();
	}

	private static string TryGetOtherPath(Collision collision)
	{
		try
		{
			return HierarchyPath(collision.gameObject?.transform);
		}
		catch (Exception)
		{
			return "<unavailable>";
		}
	}

	private static string TryGetRelativeVelocity(Collision collision)
	{
		try
		{
			return Format(collision.relativeVelocity) + "m/s";
		}
		catch (Exception)
		{
			return "<unavailable>";
		}
	}

	private static string TryGetContactCount(Collision collision)
	{
		try
		{
			return collision.contactCount.ToString();
		}
		catch (Exception)
		{
			return "<unavailable>";
		}
	}

	private static string DescribeBody(Rigidbody body)
	{
		if ((object)body == null)
		{
			return "<none>";
		}
		return $"'{HierarchyPath(body.transform)}' kinematic={body.isKinematic}, sleeping={body.IsSleeping()}, velocity={Format(body.linearVelocity)}m/s, angularVelocity={Format(body.angularVelocity)}rad/s";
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
