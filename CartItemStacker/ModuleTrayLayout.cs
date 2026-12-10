using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class ModuleTrayLayout
{
	private enum TrayZone
	{
		Invalid,
		Active,
		Overflow,
		Empty
	}

	[CompilerGenerated]
	private sealed class _003CArrangeAfterModuleArrival_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int token;

		public SFPBox tray;

		public SFPModule module;

		public string reason;

		private float _003Celapsed_003E5__2;

		private float _003Ctimeout_003E5__3;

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
		public _003CArrangeAfterModuleArrival_003Ed__74(int _003C_003E1__state)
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
				_003Celapsed_003E5__2 = 0f;
				_003Ctimeout_003E5__3 = 1.3f;
				goto IL_007f;
			case 1:
				_003C_003E1__state = -1;
				if (token != _arrangeToken || !tray.isOnTrolley)
				{
					return false;
				}
				_003Celapsed_003E5__2 += Time.deltaTime;
				goto IL_007f;
			case 2:
				{
					_003C_003E1__state = -1;
					if (token == _arrangeToken && tray.isOnTrolley)
					{
						Arrange(TrolleyContext.Current, reason);
					}
					return false;
				}
				IL_007f:
				if (_003Celapsed_003E5__2 < _003Ctimeout_003E5__3 && (object)module?.transform != null && (object)tray?.transform != null && !module.transform.IsChildOf(tray.transform))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (token != _arrangeToken || (object)tray == null || (object)module?.transform == null || !tray.isOnTrolley || !module.transform.IsChildOf(tray.transform))
				{
					Melon<Mod>.Logger.Warning($"Deferred tray rearrangement after {reason}: the module did not reach '{tray?.name ?? "<missing>"}' within {_003Ctimeout_003E5__3:0.00}s.");
					return false;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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

	[CompilerGenerated]
	private sealed class _003CArrangeAfterPlacement_003Ed__73 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int token;

		public SFPBox tray;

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
		public _003CArrangeAfterPlacement_003Ed__73(int _003C_003E1__state)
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
				_003C_003E2__current = new WaitForSeconds(0.65f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (token != _arrangeToken || (object)tray == null || !tray.isOnTrolley || tray.objectInHands)
				{
					return false;
				}
				Arrange(TrolleyContext.Current, reason);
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

	[CompilerGenerated]
	private sealed class _003CArrangeNextFrame_003Ed__72 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public int token;

		public SFPBox tray;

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
		public _003CArrangeNextFrame_003Ed__72(int _003C_003E1__state)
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
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (token != _arrangeToken || (object)tray == null || !tray.isOnTrolley)
				{
					return false;
				}
				Arrange(TrolleyContext.Current, reason);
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

	private const int ActiveStart = 84;

	private const int OverflowStart = 88;

	private const int EmptyStart = 109;

	private const float ActiveTrayY = 0.715f;

	private const float OverflowTrayY = 0.6175f;

	private const float EmptyTrayY = 0.825f;

	private const float OverflowTraySpacing = 0.03f;

	private const float EmptyTraySpacing = 0.03f;

	private const float OverflowRowStartShiftX = -0.0675f;

	private const float EmptyRowStartShiftX = -0.0675f;

	private const float TrayMoveDuration = 0.25f;

	private const float NativePlacementDelay = 0.65f;

	private const float TypeSpacingX = 0.16f;

	private const float ActiveDistanceFromHandle = -0.065f;

	private const float OverflowDistanceFromHandle = -0.065f;

	private const float EmptyDistanceFromHandle = -0.005f;

	private const int NativeSfpBoxProfileIndex = 1;

	private static readonly Vector3 FallbackNativeRootPositionOffset = new Vector3(0f, -0.3f, 0f);

	private static float _handleX;

	private static float _handleZ = -0.677f;

	private static SFPBox _pendingTray;

	private static int _pendingSlot = -1;

	private static int _arrangeToken;

	private static int _movementToken;

	private static readonly MethodInfo NativeModuleInsert = AccessTools.Method(typeof(SFPBox), "InsertSFPBackIntoBox");

	internal static bool HasPendingPlacement => (object)_pendingTray != null;

	internal static bool TryGetTray(UsableObject item, out SFPBox tray)
	{
		tray = item as SFPBox;
		if ((object)tray != null)
		{
			return true;
		}
		if ((object)item == null || ((Il2CppObjectBase)(object)item).Pointer == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			tray = item.GetComponent<SFPBox>();
			if ((object)tray == null)
			{
				tray = FindInChildren<SFPBox>(item, includeInactive: true);
			}
		}
		catch (Exception)
		{
			tray = null;
		}
		if ((object)tray != null)
		{
			return ((Il2CppObjectBase)(object)tray).Pointer != IntPtr.Zero;
		}
		return false;
	}

	internal static bool IsTray(UsableObject item)
	{
		SFPBox tray;
		return TryGetTray(item, out tray);
	}

	internal static bool TryGetPendingSlot(UsableObject item, out int slot)
	{
		slot = -1;
		if ((object)item == null || (object)_pendingTray == null || ((Il2CppObjectBase)(object)item).Pointer != ((Il2CppObjectBase)(object)_pendingTray).Pointer || !IsAccessorySlot(_pendingSlot))
		{
			return false;
		}
		slot = _pendingSlot;
		return true;
	}

	internal static bool TryGetModule(UsableObject item, out SFPModule module)
	{
		if (TryGetTray(item, out var _))
		{
			module = null;
			return false;
		}
		module = item as SFPModule;
		if ((object)module != null)
		{
			return true;
		}
		if ((object)item == null || ((Il2CppObjectBase)(object)item).Pointer == IntPtr.Zero)
		{
			return false;
		}
		try
		{
			module = item.GetComponent<SFPModule>();
		}
		catch (Exception)
		{
			module = null;
		}
		if ((object)module != null)
		{
			return ((Il2CppObjectBase)(object)module).Pointer != IntPtr.Zero;
		}
		return false;
	}

	internal static bool IsModule(UsableObject item)
	{
		SFPModule module;
		return TryGetModule(item, out module);
	}

	internal static bool TryRouteHeldModule(UsableObject held, out SFPBox destination)
	{
		destination = null;
		if (!TryGetModule(held, out var module))
		{
			return false;
		}
		SFPBox sFPBox = null;
		int currentFill = -1;
		int currentSlot = int.MaxValue;
		SFPBox sFPBox2 = null;
		int num = int.MaxValue;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (!TryGetTray(item, out var tray) || tray.objectInHands || !tray.isOnTrolley || !TrolleyRemovalPatch.BelongsToTrolley(TrolleyContext.Current, tray))
			{
				continue;
			}
			bool flag;
			try
			{
				flag = tray.CanAcceptSFP(module.sfpType);
			}
			catch (Exception)
			{
				continue;
			}
			if (!flag)
			{
				continue;
			}
			int num2 = CountModules(tray);
			int num3 = CurrentSlot(tray);
			if (num2 > 0)
			{
				if (SfpRoutingRules.IsBetterPartial(num2, num3, currentFill, currentSlot))
				{
					sFPBox = tray;
					currentFill = num2;
					currentSlot = num3;
				}
			}
			else if (num3 < num && CanAddFilledTray(NormalizeType(tray), tray))
			{
				sFPBox2 = tray;
				num = num3;
			}
		}
		destination = sFPBox ?? sFPBox2;
		if ((object)destination == null)
		{
			Melon<Mod>.Logger.Warning("No compatible trolley SFP tray has room for '" + held.name + "'.");
			return false;
		}
		int num4 = CountModules(destination);
		if ((object)NativeModuleInsert == null)
		{
			Melon<Mod>.Logger.Error("Could not find Data Center's native SFP insertion method.");
			return false;
		}
		BeforeModuleChange(destination);
		try
		{
			NativeModuleInsert.Invoke(destination, null);
		}
		catch (Exception ex2)
		{
			Melon<Mod>.Logger.Error("Automatic SFP insertion failed before completion: " + (ex2.InnerException?.Message ?? ex2.Message));
			return false;
		}
		int num5 = CountModules(destination);
		bool flag2 = !module.objectInHands && ((Il2CppObjectBase)(object)DynamicTargetAllocator.GetHeldObject())?.Pointer != ((Il2CppObjectBase)(object)module).Pointer;
		if (num5 != num4 + 1 || !flag2)
		{
			Melon<Mod>.Logger.Error($"Automatic SFP insertion completed with an invalid postcondition (tray {num4}->{num5}, held={!flag2}). No retry was attempted.");
			return false;
		}
		ScheduleArrangeAfterModuleArrival(destination, module, "automatic module insertion");
		ModSettings.Debug($"Automatically inserted '{held.name}' into '{destination.name}' ({num4}->{num5} modules).");
		return true;
	}

	internal static bool IsAccessorySlot(int slot)
	{
		if (slot >= 84)
		{
			return slot < 130;
		}
		return false;
	}

	internal static void Reset()
	{
		_pendingTray = null;
		_pendingSlot = -1;
		_arrangeToken++;
		_movementToken++;
	}

	internal static void Configure(TrolleyLoadingBay bay)
	{
		_handleX = 0f;
		_handleZ = -0.677f;
		PushTrolleyHandle pushTrolleyHandle = FindInChildren<PushTrolleyHandle>(bay?.transform?.root, includeInactive: true);
		if ((object)bay?.transform != null && (object)pushTrolleyHandle?.transform != null)
		{
			Vector3 vector = bay.transform.InverseTransformPoint(pushTrolleyHandle.transform.position);
			_handleX = vector.x;
			_handleZ = vector.z;
		}
		ModSettings.Debug($"Module tray layout uses handle-local origin ({_handleX:0.000}, {_handleZ:0.000}); four active slots, {21} shared filled-overflow slots and {21} separate empty slots.");
	}

	internal static void RehydrateLoaded(TrolleyLoadingBay bay, IEnumerable<UsableObject> loadedItems)
	{
		if ((object)bay?.transform == null || loadedItems == null)
		{
			return;
		}
		List<SFPBox>[] array = new List<SFPBox>[4]
		{
			new List<SFPBox>(),
			new List<SFPBox>(),
			new List<SFPBox>(),
			new List<SFPBox>()
		};
		List<SFPBox> list = new List<SFPBox>();
		foreach (UsableObject loadedItem in loadedItems)
		{
			if (!TryGetTray(loadedItem, out var tray) || (object)tray?.transform == null)
			{
				continue;
			}
			int num = NormalizeType(tray);
			if (num >= 0)
			{
				if (CountModules(tray) == 0)
				{
					list.Add(tray);
				}
				else
				{
					array[num].Add(tray);
				}
			}
		}
		List<SFPBox> list2 = new List<SFPBox>();
		for (int i = 0; i < array.Length; i++)
		{
			int selectedType = i;
			array[i].Sort((SFPBox left, SFPBox right) => DistanceToActivePose(bay, left, selectedType).CompareTo(DistanceToActivePose(bay, right, selectedType)));
			if (array[i].Count != 0)
			{
				AssignLoadedSlot(bay, array[i][0], 84 + i);
				for (int j = 1; j < array[i].Count; j++)
				{
					list2.Add(array[i][j]);
				}
			}
		}
		SortBySavedRowPosition(bay, list2);
		for (int k = 0; k < list2.Count && k < 21; k++)
		{
			AssignLoadedSlot(bay, list2[k], 88 + k);
		}
		SortBySavedRowPosition(bay, list);
		for (int l = 0; l < list.Count && l < 21; l++)
		{
			AssignLoadedSlot(bay, list[l], 109 + l);
		}
	}

	private static float DistanceToActivePose(TrolleyLoadingBay bay, SFPBox tray, int type)
	{
		Vector3 vector = bay.transform.InverseTransformPoint(tray.transform.position);
		float num = (float)type - 1.5f;
		Vector3 vector2 = new Vector3(_handleX + num * 0.16f, 0.715f + GetNativeRootPositionOffset(bay).y, _handleZ + -0.065f);
		return (vector - vector2).sqrMagnitude;
	}

	private static void SortBySavedRowPosition(TrolleyLoadingBay bay, List<SFPBox> trays)
	{
		trays.Sort(delegate(SFPBox left, SFPBox right)
		{
			Vector3 vector = bay.transform.InverseTransformPoint(left.transform.position);
			Vector3 vector2 = bay.transform.InverseTransformPoint(right.transform.position);
			return vector.x.CompareTo(vector2.x);
		});
	}

	private static void AssignLoadedSlot(TrolleyLoadingBay bay, SFPBox tray, int slot)
	{
		tray.sizeInU = 1;
		tray.trolleySlotIndex = slot;
		tray.storedPosition = slot;
		tray.isOnTrolley = true;
		tray.transform.SetParent(bay.transform, worldPositionStays: true);
	}

	internal static int CountModules(SFPBox tray)
	{
		Il2CppStructArray<int> il2CppStructArray = tray?.usedPositions;
		if (il2CppStructArray == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < il2CppStructArray.Length; i++)
		{
			if (il2CppStructArray[i] != 0)
			{
				num++;
			}
		}
		return num;
	}

	private static int NormalizeType(SFPBox tray)
	{
		int num = tray?.sfpBoxType ?? (-1);
		if (num < 0 || num >= 4)
		{
			return -1;
		}
		return num;
	}

	internal static bool PreparePlacement(TrolleyLoadingBay bay, SFPBox tray)
	{
		ClearPending();
		if (bay?.positionsOnTrolley == null || bay.usedPositions == null || (object)tray == null)
		{
			return false;
		}
		int num = NormalizeType(tray);
		if (num < 0)
		{
			Melon<Mod>.Logger.Warning($"Rejected module tray with unsupported sfpBoxType={tray.sfpBoxType}.");
			return false;
		}
		bool flag = CountModules(tray) == 0;
		int num3;
		if (flag)
		{
			int num2 = CountTrays(empty: true, tray);
			if (num2 >= 21)
			{
				Melon<Mod>.Logger.Warning($"Shared empty-tray row is full ({21} trays).");
				return false;
			}
			num3 = 109 + num2;
		}
		else
		{
			if (!CanAddFilledTray(num, tray))
			{
				Melon<Mod>.Logger.Warning($"Shared filled-tray overflow is full ({21} overflow trays).");
				return false;
			}
			num3 = ((CountTrays(num, empty: false, tray) > 0) ? (88 + CountFilledOverflowTrays(tray)) : (84 + num));
		}
		if (num3 < 0 || num3 >= bay.positionsOnTrolley.Length)
		{
			return false;
		}
		tray.sizeInU = 1;
		TrolleyContext.Register(tray);
		SetTargetPose(bay, bay.positionsOnTrolley[num3], num3);
		for (int i = 0; i < num3 && i < bay.usedPositions.Length; i++)
		{
			if (bay.usedPositions[i] == 0)
			{
				bay.usedPositions[i] = 1;
			}
		}
		bay.usedPositions[num3] = 0;
		_pendingTray = tray;
		_pendingSlot = num3;
		ModSettings.Debug($"Prepared {(flag ? "empty" : "filled")} m{num + 1} tray with {CountModules(tray)} module(s) for accessory slot {num3}.");
		return true;
	}

	internal static void CompletePlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingTray != null)
		{
			SFPBox pendingTray = _pendingTray;
			int pendingSlot = _pendingSlot;
			bool num = (object)DynamicTargetAllocator.GetHeldObject() == null;
			if (num)
			{
				pendingTray.trolleySlotIndex = pendingSlot;
				pendingTray.storedPosition = pendingSlot;
				pendingTray.isOnTrolley = true;
				ScheduleArrangeAfterPlacement(pendingTray, "tray placement");
			}
			else
			{
				TrolleyContext.Unregister(pendingTray);
				BoxLayerLayout.RebuildLayerReservations(bay);
				TrolleyPhysicsIsolation.RestoreItem(pendingTray);
			}
			ModSettings.Debug(num ? $"Module tray placement completed in slot {pendingSlot}." : "Module tray placement failed; accessory reservations restored.");
			ClearPending();
		}
	}

	internal static bool CancelPendingPlacement(TrolleyLoadingBay bay)
	{
		if ((object)_pendingTray == null)
		{
			return false;
		}
		SFPBox pendingTray = _pendingTray;
		TrolleyContext.Unregister(pendingTray);
		BoxLayerLayout.RebuildLayerReservations(bay);
		TrolleyPhysicsIsolation.RestoreItem(pendingTray);
		ClearPending();
		return true;
	}

	private static void ClearPending()
	{
		_pendingTray = null;
		_pendingSlot = -1;
	}

	private static int CountTrays(int type, bool empty, UsableObject exclude)
	{
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (item is SFPBox tray && !item.objectInHands && ((object)exclude == null || !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)exclude).Pointer)) && NormalizeType(tray) == type && CountModules(tray) == 0 == empty)
			{
				num++;
			}
		}
		return num;
	}

	private static int CountTrays(bool empty, UsableObject exclude)
	{
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (item is SFPBox tray && !item.objectInHands && ((object)exclude == null || !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)exclude).Pointer)) && CountModules(tray) == 0 == empty)
			{
				num++;
			}
		}
		return num;
	}

	private static int CountActiveTypes(UsableObject exclude)
	{
		bool[] array = new bool[4];
		int num = 0;
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (item is SFPBox tray && !item.objectInHands && CountModules(tray) != 0 && ((object)exclude == null || !(((Il2CppObjectBase)(object)item).Pointer == ((Il2CppObjectBase)(object)exclude).Pointer)))
			{
				int num2 = NormalizeType(tray);
				if (num2 >= 0 && !array[num2])
				{
					array[num2] = true;
					num++;
				}
			}
		}
		return num;
	}

	private static int CountFilledOverflowTrays(UsableObject exclude)
	{
		int num = CountTrays(empty: false, exclude);
		return Math.Max(0, num - CountActiveTypes(exclude));
	}

	private static bool CanAddFilledTray(int type, UsableObject exclude)
	{
		if (type < 0 || type >= 4)
		{
			return false;
		}
		if (CountTrays(type, empty: false, exclude) == 0)
		{
			return true;
		}
		return CountFilledOverflowTrays(exclude) < 21;
	}

	internal static void ApplyTargetPose(TrolleyLoadingBay bay, Transform target, int slot)
	{
		SetTargetPose(bay, target, slot);
	}

	private static void SetTargetPose(TrolleyLoadingBay bay, Transform target, int slot)
	{
		if ((object)target != null && TryResolvePose(bay, slot, rootAdjusted: false, out var position, out var rotation))
		{
			target.SetPositionAndRotation(position, rotation);
		}
	}

	internal static bool TryResolveRootPose(TrolleyLoadingBay bay, int slot, out Vector3 position, out Quaternion rotation)
	{
		return TryResolvePose(bay, slot, rootAdjusted: true, out position, out rotation);
	}

	internal static bool ApplyResolvedRootPose(TrolleyLoadingBay bay, Transform target, int slot)
	{
		if ((object)target == null || !TryResolveRootPose(bay, slot, out var position, out var rotation))
		{
			return false;
		}
		target.SetPositionAndRotation(position, rotation);
		return true;
	}

	private static bool TryResolvePose(TrolleyLoadingBay bay, int slot, bool rootAdjusted, out Vector3 position, out Quaternion rotation)
	{
		position = Vector3.zero;
		rotation = Quaternion.identity;
		if ((object)bay?.transform == null || !IsAccessorySlot(slot))
		{
			return false;
		}
		TrayZone zone = GetZone(slot);
		Vector3 position2;
		Quaternion quaternion;
		if (zone == TrayZone.Active)
		{
			float num = (float)(slot - 84) - 1.5f;
			position2 = new Vector3(_handleX + num * 0.16f, 0.715f, _handleZ + -0.065f);
			quaternion = Quaternion.Euler(180f, 180f, 0f);
		}
		else
		{
			int num2 = slot - ((zone == TrayZone.Empty) ? 109 : 88);
			float num3 = _handleX - 0.24f;
			switch (zone)
			{
			case TrayZone.Overflow:
				num3 += -0.0675f;
				break;
			case TrayZone.Empty:
				num3 += -0.0675f;
				break;
			}
			float num4 = ((zone == TrayZone.Empty) ? 0.03f : 0.03f);
			position2 = new Vector3(num3 + (float)num2 * num4, (zone == TrayZone.Empty) ? 0.825f : 0.6175f, _handleZ + ((zone == TrayZone.Empty) ? (-0.005f) : (-0.065f)));
			quaternion = Quaternion.Euler(180f, 180f, 0f) * Quaternion.Euler(0f, 0f, 90f);
		}
		if (rootAdjusted)
		{
			position2 += GetNativeRootPositionOffset(bay);
			quaternion = Quaternion.Euler(quaternion.eulerAngles + GetNativeRootEulerOffset(bay));
		}
		position = bay.transform.TransformPoint(position2);
		rotation = bay.transform.rotation * quaternion;
		return true;
	}

	internal static T FindInChildren<T>(Component root, bool includeInactive = true) where T : Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase
	{
		if (root == null)
		{
			return null;
		}
		Component component = root.GetComponentInChildren(Il2CppInterop.Runtime.Il2CppType.Of<T>(), includeInactive);
		return (component != null) ? component.TryCast<T>() : null;
	}

	private static Vector3 GetNativeRootPositionOffset(TrolleyLoadingBay bay)
	{
		return (bay != null) ? bay.additionalPositions : FallbackNativeRootPositionOffset;
	}

	private static Vector3 GetNativeRootEulerOffset(TrolleyLoadingBay bay)
	{
		return (bay != null) ? bay.additionalRotations : Vector3.zero;
	}

	internal static void Arrange(TrolleyLoadingBay bay, string reason)
	{
		if (bay?.positionsOnTrolley == null)
		{
			return;
		}
		int movementToken = ++_movementToken;
		List<SFPBox> list = new List<SFPBox>();
		for (int i = 0; i < 4; i++)
		{
			List<SFPBox> list2 = Collect(i, empty: false);
			list2.Sort(CompareFilledWithinType);
			if (list2.Count > 0)
			{
				PlaceList(bay, new List<SFPBox> { list2[0] }, TrayZone.Active, 84 + i, 1, reason, movementToken);
				for (int j = 1; j < list2.Count; j++)
				{
					list.Add(list2[j]);
				}
			}
		}
		list.Sort(CompareFilledShared);
		PlaceList(bay, list, TrayZone.Overflow, 88, 21, reason, movementToken);
		List<SFPBox> list3 = CollectAll(empty: true);
		list3.Sort(delegate(SFPBox left, SFPBox right)
		{
			int num = NormalizeType(left).CompareTo(NormalizeType(right));
			return (num != 0) ? num : CurrentSlot(left).CompareTo(CurrentSlot(right));
		});
		PlaceList(bay, list3, TrayZone.Empty, 109, 21, reason, movementToken);
		BoxLayerLayout.RebuildLayerReservations(bay);
		LogTrayPoses(bay, reason);
	}

	private static void LogTrayPoses(TrolleyLoadingBay bay, string reason)
	{
		if ((object)bay?.transform == null || bay.positionsOnTrolley == null)
		{
			return;
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (!TryGetTray(item, out var tray) || tray.objectInHands || !tray.isOnTrolley || (object)tray.transform == null)
			{
				continue;
			}
			int trolleySlotIndex = tray.trolleySlotIndex;
			if (IsAccessorySlot(trolleySlotIndex) && trolleySlotIndex < bay.positionsOnTrolley.Length && (object)bay.positionsOnTrolley[trolleySlotIndex] != null)
			{
				Vector3 vector = bay.transform.InverseTransformPoint(tray.transform.position);
				if (TryResolveRootPose(bay, trolleySlotIndex, out var position, out var _))
				{
					Vector3 vector2 = bay.transform.InverseTransformPoint(position);
					ModSettings.Debug($"Tray pose after {reason}: m{NormalizeType(tray) + 1}, slot {trolleySlotIndex}, actual ({vector.x:0.000}, {vector.y:0.000}, {vector.z:0.000}), target ({vector2.x:0.000}, {vector2.y:0.000}, {vector2.z:0.000}).");
				}
			}
		}
	}

	private static int CompareFilledWithinType(SFPBox left, SFPBox right)
	{
		int num = CountModules(left).CompareTo(CountModules(right));
		if (num != 0)
		{
			return num;
		}
		return CurrentSlot(left).CompareTo(CurrentSlot(right));
	}

	private static int CompareFilledShared(SFPBox left, SFPBox right)
	{
		int num = NormalizeType(left).CompareTo(NormalizeType(right));
		if (num != 0)
		{
			return num;
		}
		return CompareFilledWithinType(left, right);
	}

	private static List<SFPBox> Collect(int type, bool empty)
	{
		List<SFPBox> list = new List<SFPBox>();
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (item is SFPBox sFPBox && !item.objectInHands && item.isOnTrolley && NormalizeType(sFPBox) == type && CountModules(sFPBox) == 0 == empty)
			{
				list.Add(sFPBox);
			}
		}
		return list;
	}

	private static List<SFPBox> CollectAll(bool empty)
	{
		List<SFPBox> list = new List<SFPBox>();
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if (item is SFPBox sFPBox && !item.objectInHands && item.isOnTrolley && CountModules(sFPBox) == 0 == empty)
			{
				list.Add(sFPBox);
			}
		}
		return list;
	}

	private static int CurrentSlot(SFPBox tray)
	{
		return tray?.trolleySlotIndex ?? int.MaxValue;
	}

	private static TrayZone GetZone(int slot)
	{
		if (slot >= 84 && slot < 88)
		{
			return TrayZone.Active;
		}
		if (slot >= 88 && slot < 109)
		{
			return TrayZone.Overflow;
		}
		if (slot >= 109 && slot < 146)
		{
			return TrayZone.Empty;
		}
		return TrayZone.Invalid;
	}

	private static void PlaceList(TrolleyLoadingBay bay, List<SFPBox> trays, TrayZone zone, int start, int capacity, string reason, int movementToken)
	{
		int num = Math.Min(trays.Count, capacity);
		for (int i = 0; i < num; i++)
		{
			SFPBox sFPBox = trays[i];
			int num2 = start + i;
			if (sFPBox.trolleySlotIndex == num2)
			{
				continue;
			}
			if (!TryResolveRootPose(bay, num2, out var position, out var rotation))
			{
				Melon<Mod>.Logger.Warning($"Could not resolve the {zone} root pose for tray slot {num2}; reorder skipped.");
				continue;
			}
			sFPBox.sizeInU = 1;
			sFPBox.transform.SetParent(bay.transform, worldPositionStays: true);
			sFPBox.trolleySlotIndex = num2;
			sFPBox.storedPosition = num2;
			MelonCoroutines.Start(StoredCargoMotion.AnimateAbsolute(sFPBox, position, rotation, ModSettings.GetAnimationDuration(0.25f), StoredCargoMotion.PositionEasing.Linear, StoredCargoMotion.RotationMotion.Interpolate, () => movementToken == _movementToken));
			sFPBox.isOnTrolley = true;
			TrolleyPhysicsIsolation.IgnoreStoredItem(sFPBox);
			ModSettings.Debug($"Reordered m{NormalizeType(sFPBox) + 1} tray to {zone.ToString().ToLowerInvariant()} slot {num2} " + "using the shared resolved root pose (" + reason + ").");
		}
	}

	internal static void ScheduleArrange(SFPBox tray, string reason)
	{
		if ((object)tray != null && tray.isOnTrolley && TrolleyRemovalPatch.BelongsToTrolley(TrolleyContext.Current, tray))
		{
			MelonCoroutines.Start(ArrangeNextFrame(tray, ++_arrangeToken, reason));
		}
	}

	internal static void ScheduleArrangeAfterModuleArrival(SFPBox tray, SFPModule module, string reason)
	{
		if ((object)tray != null && (object)module?.transform != null && tray.isOnTrolley && TrolleyRemovalPatch.BelongsToTrolley(TrolleyContext.Current, tray))
		{
			MelonCoroutines.Start(ArrangeAfterModuleArrival(tray, module, ++_arrangeToken, reason));
		}
	}

	private static void ScheduleArrangeAfterPlacement(SFPBox tray, string reason)
	{
		if ((object)tray != null && tray.isOnTrolley)
		{
			MelonCoroutines.Start(ArrangeAfterPlacement(tray, ++_arrangeToken, reason));
		}
	}

	internal static void BeforeModuleChange(SFPBox tray)
	{
	}

	[IteratorStateMachine(typeof(_003CArrangeNextFrame_003Ed__72))]
	private static IEnumerator ArrangeNextFrame(SFPBox tray, int token, string reason)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CArrangeNextFrame_003Ed__72(0)
		{
			tray = tray,
			token = token,
			reason = reason
		};
	}

	[IteratorStateMachine(typeof(_003CArrangeAfterPlacement_003Ed__73))]
	private static IEnumerator ArrangeAfterPlacement(SFPBox tray, int token, string reason)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CArrangeAfterPlacement_003Ed__73(0)
		{
			tray = tray,
			token = token,
			reason = reason
		};
	}

	[IteratorStateMachine(typeof(_003CArrangeAfterModuleArrival_003Ed__74))]
	private static IEnumerator ArrangeAfterModuleArrival(SFPBox tray, SFPModule module, int token, string reason)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CArrangeAfterModuleArrival_003Ed__74(0)
		{
			tray = tray,
			module = module,
			token = token,
			reason = reason
		};
	}
}
