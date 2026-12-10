using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class TrolleyCompactor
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

	[CompilerGenerated]
	private sealed class _003CRestoreCompactionCollidersAfterMove_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int token;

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
		public _003CRestoreCompactionCollidersAfterMove_003Ed__13(int _003C_003E1__state)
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
				_003C_003E2__current = new WaitForSeconds(ModSettings.GetAnimationDuration(0.45f));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (token != _restoreToken)
				{
					return false;
				}
				_restoreToken++;
				_movementToken++;
				RestoreCompactionCollidersNow("animation completed");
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

	private const float ColliderRestoreDelay = 0.45f;

	private static readonly Dictionary<IntPtr, GameObject> ItemAnchors = new Dictionary<IntPtr, GameObject>();

	private static readonly List<ColliderState> CompactionColliders = new List<ColliderState>();

	private static readonly List<UsableObject> CompactionItems = new List<UsableObject>();

	private static int _movementToken;

	private static int _restoreToken;

	internal static void ResetAnchors()
	{
		RestoreCompactionColliders();
		foreach (GameObject value in ItemAnchors.Values)
		{
			DestroyIfEmpty(value);
		}
		ItemAnchors.Clear();
	}

	internal static void ReleaseAnchor(UsableObject item)
	{
		if ((object)item != null && ItemAnchors.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			ItemAnchors.Remove(((Il2CppObjectBase)(object)item).Pointer);
			DestroyIfEmpty(value);
		}
	}

	private static void DestroyIfEmpty(GameObject anchor)
	{
		if ((object)anchor != null && anchor.transform.childCount == 0)
		{
			UnityEngine.Object.Destroy(anchor);
		}
	}

	private static void SuppressCompactionColliders(UsableObject item)
	{
		if ((object)item == null)
		{
			return;
		}
		bool flag = false;
		foreach (UsableObject compactionItem in CompactionItems)
		{
			if ((object)compactionItem != null && ((Il2CppObjectBase)(object)compactionItem).Pointer == ((Il2CppObjectBase)(object)item).Pointer)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			CompactionItems.Add(item);
		}
		foreach (Collider componentsInChild in item.GetComponentsInChildren<Collider>(includeInactive: true))
		{
			if ((object)componentsInChild != null)
			{
				CompactionColliders.Add(new ColliderState(componentsInChild, componentsInChild.enabled));
				componentsInChild.enabled = false;
			}
		}
	}

	internal static void RestoreCompactionColliders()
	{
		_restoreToken++;
		_movementToken++;
		RestoreCompactionCollidersNow("interrupted by a newer cart operation");
	}

	internal static void ScheduleCompactionColliderRestore()
	{
		if (CompactionColliders.Count != 0 || CompactionItems.Count != 0)
		{
			MelonCoroutines.Start(RestoreCompactionCollidersAfterMove(++_restoreToken));
		}
	}

	[IteratorStateMachine(typeof(_003CRestoreCompactionCollidersAfterMove_003Ed__13))]
	private static IEnumerator RestoreCompactionCollidersAfterMove(int token)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRestoreCompactionCollidersAfterMove_003Ed__13(0)
		{
			token = token
		};
	}

	private static void RestoreCompactionCollidersNow(string reason)
	{
		if (CompactionColliders.Count == 0 && CompactionItems.Count == 0)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (UsableObject compactionItem in CompactionItems)
		{
			if ((object)compactionItem != null && (object)compactionItem.transform != null && ItemAnchors.TryGetValue(((Il2CppObjectBase)(object)compactionItem).Pointer, out var value) && (object)value != null && (object)value.transform != null)
			{
				float value2 = Vector3.Distance(compactionItem.transform.position, value.transform.position);
				float value3 = Quaternion.Angle(compactionItem.transform.rotation, value.transform.rotation);
				StoredCargoMotion.SnapAbsolute(compactionItem, value.transform.position, value.transform.rotation);
				compactionItem.transform.SetParent(value.transform, worldPositionStays: true);
				compactionItem.transform.localPosition = Vector3.zero;
				compactionItem.transform.localRotation = Quaternion.identity;
				compactionItem.storedPosition = compactionItem.trolleySlotIndex;
				compactionItem.isOnTrolley = true;
				if (StoredCargoPhysics.EnsureOwnKinematicBody(compactionItem, "compaction collider restore"))
				{
					num2++;
				}
				ModSettings.Debug($"Converged compacted '{compactionItem.name}' at slot {compactionItem.trolleySlotIndex}: corrected {value2:0.0000}m and {value3:0.00}deg ({reason}).");
				num++;
			}
		}
		int num3 = 0;
		foreach (ColliderState compactionCollider in CompactionColliders)
		{
			if ((object)compactionCollider.Collider != null)
			{
				compactionCollider.Collider.enabled = compactionCollider.Enabled;
				num3++;
			}
		}
		CompactionColliders.Clear();
		Physics.SyncTransforms();
		foreach (UsableObject compactionItem2 in CompactionItems)
		{
			TrolleyItemInteraction.Restore(compactionItem2, "compaction");
			TrolleyPhysicsIsolation.Reassert(compactionItem2);
		}
		CompactionItems.Clear();
		ModSettings.Debug($"Converged and bound {num} compacted item(s) to the trolley and restored {num3} collider(s); normalized {num2} " + "item-owned kinematic Rigidbody state(s).");
	}

	internal static void MoveUpperItemsBeforeExtraction(UsableObject removed, int start, int removedSize)
	{
		RestoreCompactionColliders();
		TrolleyLoadingBay current = TrolleyContext.Current;
		Il2CppReferenceArray<Transform> il2CppReferenceArray = current?.positionsOnTrolley;
		Il2CppStructArray<int> il2CppStructArray = current?.usedPositions;
		if ((object)current == null || il2CppReferenceArray == null || il2CppStructArray == null || start < 0 || start >= 84)
		{
			return;
		}
		int split = DynamicTargetAllocator.Split;
		int num = ((start >= split) ? split : 0);
		int num2 = Math.Min((start < split) ? split : 84, il2CppStructArray.Length);
		List<UsableObject> list = new List<UsableObject>();
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item != null && item.isOnTrolley && ((object)removed == null || !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)removed).Pointer)) && !BoxLayerLayout.IsBox(item) && !ModuleTrayLayout.IsTray(item) && ServerSectionCatalog.IsEquipment(item))
			{
				int trolleySlotIndex = item.trolleySlotIndex;
				if (trolleySlotIndex >= num && trolleySlotIndex < num2 && trolleySlotIndex >= start + removedSize)
				{
					list.Add(item);
				}
			}
		}
		list.Sort((UsableObject a, UsableObject b) => b.trolleySlotIndex.CompareTo(a.trolleySlotIndex));
		int movementToken = ++_movementToken;
		foreach (UsableObject item2 in list)
		{
			int num3 = item2.trolleySlotIndex - removedSize;
			if (num3 < num || num3 >= il2CppReferenceArray.Length)
			{
				continue;
			}
			GameObject gameObject = new GameObject($"CartStackerCompactionAnchor_{((Il2CppObjectBase)(object)item2).Pointer.ToInt64():X}_{num3}");
			gameObject.transform.SetParent(current.transform, worldPositionStays: false);
			DynamicTargetAllocator.ApplyServerTargetPose(current, gameObject.transform, item2, num3, logDetails: false);
			SuppressCompactionColliders(item2);
			if (StoredCargoPhysics.EnsureOwnKinematicBody(item2, "pre-extraction compaction"))
			{
				if (ItemAnchors.TryGetValue(((Il2CppObjectBase)(object)item2).Pointer, out var value) && (object)value != null)
				{
					item2.transform.SetParent(current.transform, worldPositionStays: true);
					DestroyIfEmpty(value);
				}
				item2.trolleySlotIndex = num3;
				item2.storedPosition = num3;
				item2.isOnTrolley = true;
				ItemAnchors[((Il2CppObjectBase)(object)item2).Pointer] = gameObject;
				MelonCoroutines.Start(StoredCargoMotion.AnimateAbsolute(item2, gameObject.transform.position, gameObject.transform.rotation, ModSettings.GetAnimationDuration(0.45f), StoredCargoMotion.PositionEasing.SmoothStep, StoredCargoMotion.RotationMotion.Interpolate, () => movementToken == _movementToken));
				ModSettings.Debug($"Compacted '{item2.name}' from slot {num3 + removedSize} to {num3} through deterministic absolute-pose movement (-{removedSize}U).");
			}
		}
		ModSettings.Debug($"Pre-extraction compaction moved {list.Count} item(s) before removing {removedSize}U at slot {start}.");
	}

	internal static void RebuildReservationsAfterExtraction(UsableObject removed, int start)
	{
		TrolleyLoadingBay current = TrolleyContext.Current;
		Il2CppStructArray<int> il2CppStructArray = current?.usedPositions;
		if ((object)current == null || il2CppStructArray == null || start < 0 || start >= 84)
		{
			return;
		}
		int split = DynamicTargetAllocator.Split;
		int num = ((start >= split) ? split : 0);
		int num2 = Math.Min((start < split) ? split : 84, il2CppStructArray.Length);
		for (int i = num; i < num2; i++)
		{
			il2CppStructArray[i] = 0;
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item == null || !item.isOnTrolley || ((object)removed != null && ((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)removed).Pointer) || BoxLayerLayout.IsBox(item) || ModuleTrayLayout.IsTray(item) || !ServerSectionCatalog.IsEquipment(item))
			{
				continue;
			}
			int trolleySlotIndex = item.trolleySlotIndex;
			if (trolleySlotIndex >= num && trolleySlotIndex < num2)
			{
				int num3 = Math.Max(1, item.sizeInU);
				for (int j = trolleySlotIndex; j < trolleySlotIndex + num3 && j < num2; j++)
				{
					il2CppStructArray[j] = 1;
				}
			}
		}
	}
}
