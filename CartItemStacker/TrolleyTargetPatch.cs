using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

[HarmonyPatch(typeof(TrolleyLoadingBay), "Start")]
internal static class TrolleyTargetPatch
{
	private readonly struct LoadedColliderState
	{
		internal readonly Collider Collider;

		internal readonly bool Enabled;

		internal LoadedColliderState(Collider collider, bool enabled)
		{
			Collider = collider;
			Enabled = enabled;
		}
	}

	private sealed class StagedLoadedItem
	{
		internal readonly UsableObject Item;

		internal readonly int Slot;

		internal readonly int Phase;

		internal readonly int Order;

		internal readonly Quaternion OriginalRotation;

		internal readonly List<LoadedColliderState> Colliders = new List<LoadedColliderState>();

		internal GameObject TargetObject;

		internal StagedLoadedItem(UsableObject item, int slot, int phase, int order)
		{
			Item = item;
			Slot = slot;
			Phase = phase;
			Order = order;
			OriginalRotation = (((object)item?.transform == null) ? Quaternion.identity : item.transform.rotation);
		}
	}

	[CompilerGenerated]
	private sealed class _003CAuditLoadedParentsAfterDelay_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrolleyLoadingBay bay;

		public List<UsableObject> loadedItems;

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
		public _003CAuditLoadedParentsAfterDelay_003Ed__40(int _003C_003E1__state)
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
				_003C_003E2__current = new WaitForSeconds(0.79999995f);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if ((object)bay?.transform == null)
				{
					return false;
				}
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				foreach (UsableObject loadedItem in loadedItems)
				{
					if ((object)loadedItem?.transform == null || loadedItem.objectInHands)
					{
						continue;
					}
					num++;
					if (loadedItem.transform.IsChildOf(bay.transform))
					{
						num2++;
					}
					else
					{
						list.Add(loadedItem.name);
					}
					Rigidbody component = loadedItem.GetComponent<Rigidbody>();
					if ((object)component == null)
					{
						list2.Add(loadedItem.name);
						continue;
					}
					num3++;
					if (component.isKinematic)
					{
						num4++;
					}
				}
				string text = $"Loaded cargo parent audit after placement: {num2}/{num} item(s) attached to the trolley; {num3}/{num} have their own Rigidbody and {num4}/{num3} are kinematic.";
				if (list.Count == 0 && list2.Count == 0)
				{
					Melon<Mod>.Logger.Msg(text);
				}
				else
				{
					Melon<Mod>.Logger.Warning(text + ((list.Count > 0) ? (" Missing trolley parents: " + string.Join(", ", list) + ".") : string.Empty) + ((list2.Count > 0) ? (" Missing item Rigidbodies: " + string.Join(", ", list2) + ".") : string.Empty));
				}
				return false;
			}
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
	private sealed class _003CDisableAfterNativeExtraction_003Ed__52 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CDisableAfterNativeExtraction_003Ed__52(int _003C_003E1__state)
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
				_003C_003E2__current = new WaitForSeconds(0.7f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (token != _disableToken || ModSettings.RequestedEnabled || TrolleyContext.HasCargo())
				{
					return false;
				}
				RestoreNativeLayout();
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
	private sealed class _003CInitializeAfterSaveLoad_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TrolleyLoadingBay bay;

		public int token;

		public string reason;

		private float _003Celapsed_003E5__2;

		private int _003CstableSamples_003E5__3;

		private int _003CpreviousCandidateCount_003E5__4;

		private int _003CpreviousReservationCount_003E5__5;

		private List<UsableObject> _003CloadedItems_003E5__6;

		private int _003CequipmentCount_003E5__7;

		private Il2CppReferenceArray<Transform> _003Cslots_003E5__8;

		private List<StagedLoadedItem> _003CstagedItems_003E5__9;

		private int _003Creconstructed_003E5__10;

		private List<StagedLoadedItem> _003CstartedItems_003E5__11;

		private List<StagedLoadedItem>[] _003Clanes_003E5__12;

		private int[] _003ClaneIndexes_003E5__13;

		private int _003CreconstructionRound_003E5__14;

		private List<StagedLoadedItem> _003CcurrentRound_003E5__15;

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
		public _003CInitializeAfterSaveLoad_003Ed__35(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CloadedItems_003E5__6 = null;
			_003Cslots_003E5__8 = null;
			_003CstagedItems_003E5__9 = null;
			_003CstartedItems_003E5__11 = null;
			_003Clanes_003E5__12 = null;
			_003ClaneIndexes_003E5__13 = null;
			_003CcurrentRound_003E5__15 = null;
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
				if ((object)bay == null)
				{
					return false;
				}
				_003Celapsed_003E5__2 = 0f;
				_003CstableSamples_003E5__3 = 0;
				_003CpreviousCandidateCount_003E5__4 = -1;
				_003CpreviousReservationCount_003E5__5 = -1;
				goto IL_0160;
			case 1:
				_003C_003E1__state = -1;
				_003Celapsed_003E5__2 += 0.2f;
				if (token != _initializationToken)
				{
					return false;
				}
				if (!_loadCompletionPending && !NativeSaveLifecycle.LoadInProgress && (object)bay != null && bay.positionsOnTrolley != null && bay.usedPositions != null)
				{
					CartLayout.ConfigureHandleSide(bay);
					ModuleTrayLayout.Configure(bay);
					int count = DiscoverLoadedItems(bay).Count;
					int num = CountReservations(bay.usedPositions);
					if (_003Celapsed_003E5__2 >= 0.75f && count == _003CpreviousCandidateCount_003E5__4 && num == _003CpreviousReservationCount_003E5__5)
					{
						_003CstableSamples_003E5__3++;
						if (_003CstableSamples_003E5__3 >= 3)
						{
							goto IL_0170;
						}
					}
					else
					{
						_003CstableSamples_003E5__3 = 0;
					}
					_003CpreviousCandidateCount_003E5__4 = count;
					_003CpreviousReservationCount_003E5__5 = num;
				}
				goto IL_0160;
			case 2:
				_003C_003E1__state = -1;
				if (token != _initializationToken || _loadCompletionPending || NativeSaveLifecycle.LoadInProgress)
				{
					DestroyStagedTargets(_003CstartedItems_003E5__11);
					TrolleyReconstructionLock.CancelAndRestore("cancelled reconstruction");
					TrolleyInitializationIndicator.CancelAndRestore();
					CargoMovementIndicator.Reset();
					return false;
				}
				foreach (StagedLoadedItem item in _003CcurrentRound_003E5__15)
				{
					if (FinalizeStagedItem(bay, item, _003Creconstructed_003E5__10 + 1, _003CstagedItems_003E5__9.Count))
					{
						_003Creconstructed_003E5__10++;
					}
				}
				_003CreconstructionRound_003E5__14++;
				TrolleyPhysicsDiagnostics.LogInitializationStep(bay, $"after reconstruction round {_003CreconstructionRound_003E5__14}");
				_003CcurrentRound_003E5__15 = null;
				goto IL_0590;
			case 3:
				_003C_003E1__state = -1;
				RestoreStagedColliders(_003CstagedItems_003E5__9);
				Physics.SyncTransforms();
				TrolleyPhysicsDiagnostics.LogInitializationStep(bay, "after collider restore while trolley remains locked");
				_003C_003E2__current = new WaitForFixedUpdate();
				_003C_003E1__state = 4;
				return true;
			case 4:
				{
					_003C_003E1__state = -1;
					TrolleyPhysicsDiagnostics.LogInitializationStep(bay, "after protected physics step before unlock");
					TrolleyReconstructionLock.End("successful reconstruction");
					TrolleyPhysicsDiagnostics.CompleteInitialization(bay);
					TrolleyInitializationIndicator.ShowReady();
					CargoMovementIndicator.ShowReady(_003CloadedItems_003E5__6, "successful save-load reconstruction");
					MelonCoroutines.Start(AuditLoadedParentsAfterDelay(bay, _003CloadedItems_003E5__6));
					Melon<Mod>.Logger.Msg($"Migrated {_003CloadedItems_003E5__6.Count} loaded trolley item(s) onto {84} server-group, {46} module-tray and {16} cable-wheel targets." + (TrolleyContext.PendingDisable ? " Disable remains pending until the trolley is empty." : string.Empty) + " Trigger: " + reason + "; equipment items reconstructed: " + $"{_003CequipmentCount_003E5__7}; sequentially rebuilt: " + $"{_003Creconstructed_003E5__10}/{_003CstagedItems_003E5__9.Count}.");
					return false;
				}
				IL_0590:
				if (HasRemainingLaneItems(_003Clanes_003E5__12, _003ClaneIndexes_003E5__13))
				{
					if (token != _initializationToken || _loadCompletionPending || NativeSaveLifecycle.LoadInProgress)
					{
						DestroyStagedTargets(_003CstartedItems_003E5__11);
						TrolleyReconstructionLock.CancelAndRestore("cancelled reconstruction");
						TrolleyInitializationIndicator.CancelAndRestore();
						CargoMovementIndicator.Reset();
						return false;
					}
					_003CcurrentRound_003E5__15 = new List<StagedLoadedItem>();
					for (int i = 0; i < _003Clanes_003E5__12.Length; i++)
					{
						while (_003ClaneIndexes_003E5__13[i] < _003Clanes_003E5__12[i].Count)
						{
							StagedLoadedItem stagedLoadedItem = _003Clanes_003E5__12[i][_003ClaneIndexes_003E5__13[i]++];
							if (StartStagedItem(bay, _003Cslots_003E5__8, stagedLoadedItem))
							{
								_003CstartedItems_003E5__11.Add(stagedLoadedItem);
								_003CcurrentRound_003E5__15.Add(stagedLoadedItem);
								break;
							}
						}
					}
					if (_003CcurrentRound_003E5__15.Count != 0)
					{
						_003C_003E2__current = new WaitForSeconds(0.65f);
						_003C_003E1__state = 2;
						return true;
					}
				}
				ModuleTrayLayout.Arrange(bay, "save-load migration");
				PatchPanelLayerLayout.Arrange(bay, "save-load migration");
				CableWheelLayout.Arrange(bay, "save-load migration");
				BoxLayerLayout.RebuildLayerReservations(bay);
				TrolleyPhysicsDiagnostics.LogInitializationStep(bay, "after final arrangement before collider restore");
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
				IL_0170:
				if (token != _initializationToken)
				{
					return false;
				}
				if (_loadCompletionPending || NativeSaveLifecycle.LoadInProgress || (object)bay == null || bay.positionsOnTrolley == null || bay.usedPositions == null)
				{
					Melon<Mod>.Logger.Error("Trolley initialization did not become ready within three seconds.");
					return false;
				}
				_003CloadedItems_003E5__6 = DiscoverLoadedItems(bay);
				LogLoadedCargoSummary(bay, _003CloadedItems_003E5__6);
				if (!ModSettings.RequestedEnabled && _003CloadedItems_003E5__6.Count == 0)
				{
					Melon<Mod>.Logger.Msg("Cart Item Stacker is disabled; the empty trolley remains native.");
					return false;
				}
				ExpandNativeTargets(bay);
				ApplyTargetPoses(bay);
				_003CequipmentCount_003E5__7 = LoadedEquipmentLayout.RehydrateLoaded(bay, _003CloadedItems_003E5__6);
				foreach (UsableObject item2 in _003CloadedItems_003E5__6)
				{
					TrolleyContext.Register(item2);
				}
				TrolleyPhysicsDiagnostics.ArmInitialization(bay, _003CloadedItems_003E5__6, reason);
				TrolleyReconstructionLock.Begin(bay);
				BoxLayerLayout.RehydrateLoaded(bay, _003CloadedItems_003E5__6);
				PatchPanelLayerLayout.RehydrateLoaded(bay, _003CloadedItems_003E5__6);
				ModuleTrayLayout.RehydrateLoaded(bay, _003CloadedItems_003E5__6);
				CableWheelLayout.RehydrateLoaded(bay, _003CloadedItems_003E5__6);
				_003Cslots_003E5__8 = bay.positionsOnTrolley;
				_003CstagedItems_003E5__9 = CreateStagedLoadedItems(bay, _003CloadedItems_003E5__6, _003Cslots_003E5__8);
				StageLoadedItems(bay, _003CstagedItems_003E5__9);
				TrolleyPhysicsDiagnostics.LogInitializationStep(bay, "after staging");
				TrolleyPhysicsIsolation.Attach(bay);
				ClearReservations(bay.usedPositions);
				TrolleyContext.LayoutEnabled = true;
				TrolleyContext.PendingDisable = !ModSettings.RequestedEnabled;
				TrolleyInitializationIndicator.Begin(bay);
				CargoMovementIndicator.Begin(_003CloadedItems_003E5__6, "save-load reconstruction");
				_003Creconstructed_003E5__10 = 0;
				_003CstartedItems_003E5__11 = new List<StagedLoadedItem>();
				_003Clanes_003E5__12 = CreateReconstructionLanes(_003CstagedItems_003E5__9);
				_003ClaneIndexes_003E5__13 = new int[_003Clanes_003E5__12.Length];
				_003CreconstructionRound_003E5__14 = 0;
				goto IL_0590;
				IL_0160:
				if (_003Celapsed_003E5__2 < 3f)
				{
					_003C_003E2__current = new WaitForSeconds(0.2f);
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0170;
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

	private const float BaseY = 0.1267f;

	private const float U = 0.04445f;

	private const int SlotsPerStack = 42;

	private const int TotalSlots = 146;

	private const float MinimumInitializationDelay = 0.75f;

	private const float MaximumInitializationDelay = 3f;

	private const float ReadinessSampleDelay = 0.2f;

	private const int RequiredStableSamples = 3;

	private const float EquipmentEnvelopeHalfWidth = 0.7f;

	private const float EquipmentEnvelopeMinimumZ = -0.82f;

	private const float EquipmentEnvelopeMaximumZ = 0.55f;

	private const float AccessoryEnvelopeHalfWidth = 0.72f;

	private const float AccessoryEnvelopeMinimumZ = -0.95f;

	private const float AccessoryEnvelopeMaximumZ = 0.82f;

	private const float CargoEnvelopeMinimumHeight = 0.04f;

	private const float CargoEnvelopeMaximumHeight = 2.6f;

	private const float DisableDelay = 0.7f;

	private const float StagingClearance = 0.08f;

	private const float StagingColumnSpacing = 0.13f;

	private const float StagingRowSpacing = 0.25f;

	private static Il2CppReferenceArray<Transform> _nativeTargets;

	private static Il2CppStructArray<int> _nativeUsedPositions;

	private static IntPtr _nativeBay;

	private static int _disableToken;

	private static int _initializationToken;

	private static bool _loadCompletionPending;

	private static readonly HashSet<IntPtr> StagedLoadItems = new HashSet<IntPtr>();

	private static void Postfix(TrolleyLoadingBay __instance)
	{
		CaptureNativeLayout(__instance);
		ResetManagedLayout(__instance);
		ScheduleInitialization(__instance, "trolley startup");
	}

	internal static void NativeLoadStarted()
	{
		_loadCompletionPending = true;
		_initializationToken++;
		ResetManagedLayout(TrolleyContext.Current);
	}

	internal static void NativeLoadCompleted()
	{
		_loadCompletionPending = false;
		TrolleyLoadingBay current = TrolleyContext.Current;
		if ((object)current != null)
		{
			CaptureNativeLayout(current);
			ResetManagedLayout(current);
			ScheduleInitialization(current, "native load completion");
		}
	}

	private static void CaptureNativeLayout(TrolleyLoadingBay bay)
	{
		if ((object)bay != null)
		{
			bool num = _nativeBay == ((Il2CppObjectBase)(object)bay).Pointer;
			Il2CppReferenceArray<Transform> positionsOnTrolley = bay.positionsOnTrolley;
			if (!num || _nativeTargets == null || (positionsOnTrolley != null && positionsOnTrolley.Length < 146))
			{
				_nativeTargets = positionsOnTrolley;
				_nativeUsedPositions = bay.usedPositions;
				_nativeBay = ((Il2CppObjectBase)(object)bay).Pointer;
			}
		}
	}

	private static void ResetManagedLayout(TrolleyLoadingBay bay)
	{
		_disableToken++;
		TrolleyReconstructionLock.CancelAndRestore("layout reset");
		TrolleyInitializationIndicator.CancelAndRestore();
		TrolleyContext.Current = bay;
		TrolleyContext.Items.Clear();
		TrolleyContext.SaveItemsDiscovered = false;
		TrolleyContext.UnassignedLoadItems.Clear();
		TrolleyContext.LayoutEnabled = false;
		TrolleyContext.PendingDisable = false;
		BoxLayerLayout.Reset();
		PatchPanelLayerLayout.Reset();
		ModuleTrayLayout.Reset();
		CableWheelLayout.Reset();
		TrolleyCompactor.ResetAnchors();
		DynamicTargetAllocator.Reset();
		TrolleyPhysicsIsolation.Reset();
		TrolleyItemInteraction.Reset();
		StagedLoadItems.Clear();
	}

	private static void ScheduleInitialization(TrolleyLoadingBay bay, string reason)
	{
		if ((object)bay != null)
		{
			MelonCoroutines.Start(InitializeAfterSaveLoad(bay, ++_initializationToken, reason));
		}
	}

	[IteratorStateMachine(typeof(_003CInitializeAfterSaveLoad_003Ed__35))]
	private static IEnumerator InitializeAfterSaveLoad(TrolleyLoadingBay bay, int token, string reason)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CInitializeAfterSaveLoad_003Ed__35(0)
		{
			bay = bay,
			token = token,
			reason = reason
		};
	}

	private static List<StagedLoadedItem>[] CreateReconstructionLanes(List<StagedLoadedItem> stagedItems)
	{
		List<StagedLoadedItem> list = new List<StagedLoadedItem>();
		List<StagedLoadedItem> list2 = new List<StagedLoadedItem>();
		List<StagedLoadedItem> list3 = new List<StagedLoadedItem>();
		foreach (StagedLoadedItem stagedItem in stagedItems)
		{
			if (stagedItem.Phase <= 2)
			{
				list.Add(stagedItem);
			}
			else if (stagedItem.Phase == 3)
			{
				list2.Add(stagedItem);
			}
			else
			{
				list3.Add(stagedItem);
			}
		}
		ModSettings.Debug($"Prepared parallel reconstruction lanes: server zone {list.Count}, module zone {list2.Count}, cable zone {list3.Count} item(s).");
		return new List<StagedLoadedItem>[3] { list, list2, list3 };
	}

	private static bool HasRemainingLaneItems(List<StagedLoadedItem>[] lanes, int[] laneIndexes)
	{
		for (int i = 0; i < lanes.Length; i++)
		{
			if (laneIndexes[i] < lanes[i].Count)
			{
				return true;
			}
		}
		return false;
	}

	private static bool StartStagedItem(TrolleyLoadingBay bay, Il2CppReferenceArray<Transform> slots, StagedLoadedItem staged)
	{
		UsableObject usableObject = staged?.Item;
		int num = staged?.Slot ?? (-1);
		if ((object)usableObject?.transform == null || slots == null || num < 0 || num >= slots.Length || (object)slots[num] == null)
		{
			Melon<Mod>.Logger.Warning($"Skipped staged item '{usableObject?.name ?? "<destroyed>"}' because its trolley slot {num} became invalid.");
			return false;
		}
		GameObject gameObject = (staged.TargetObject = new GameObject($"CartItemStackerLoadTarget_{((Il2CppObjectBase)(object)usableObject).Pointer.ToInt64():X}_{num}"));
		gameObject.transform.SetParent(bay.transform, worldPositionStays: false);
		gameObject.transform.SetPositionAndRotation(slots[num].position, slots[num].rotation);
		usableObject.trolleySlotIndex = num;
		usableObject.storedPosition = num;
		usableObject.isOnTrolley = false;
		TrolleyPhysicsIsolation.IgnoreStoredItem(usableObject);
		usableObject.MoveToStorage(gameObject.transform, num, usableObject.storageUID);
		return true;
	}

	private static void LogLoadedCargoSummary(TrolleyLoadingBay bay, List<UsableObject> loadedItems)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		foreach (UsableObject loadedItem in loadedItems)
		{
			if ((object)loadedItem?.transform != null && (object)bay?.transform != null && loadedItem.transform.IsChildOf(bay.transform))
			{
				num7++;
			}
			if (ModuleTrayLayout.TryGetTray(loadedItem, out var tray))
			{
				num4++;
				num5 += ModuleTrayLayout.CountModules(tray);
			}
			else if (CableWheelLayout.IsCableWheel(loadedItem))
			{
				num6++;
			}
			else if (PatchPanelLayerLayout.IsPatchPanel(loadedItem))
			{
				num3++;
			}
			else if (BoxLayerLayout.IsBox(loadedItem))
			{
				num2++;
			}
			else
			{
				num++;
			}
		}
		Melon<Mod>.Logger.Msg($"Loaded cargo discovery: {num} equipment, {num2} boxed racks, {num3} patch panels, {num4} SFP trays containing {num5} modules, and {num6} cable spools. Trolley-parented before reconstruction: {num7}/{loadedItems.Count}.");
	}

	[IteratorStateMachine(typeof(_003CAuditLoadedParentsAfterDelay_003Ed__40))]
	private static IEnumerator AuditLoadedParentsAfterDelay(TrolleyLoadingBay bay, List<UsableObject> loadedItems)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CAuditLoadedParentsAfterDelay_003Ed__40(0)
		{
			bay = bay,
			loadedItems = loadedItems
		};
	}

	private static List<StagedLoadedItem> CreateStagedLoadedItems(TrolleyLoadingBay bay, List<UsableObject> loadedItems, Il2CppReferenceArray<Transform> slots)
	{
		List<StagedLoadedItem> list = new List<StagedLoadedItem>();
		if ((object)bay?.transform == null || loadedItems == null || slots == null)
		{
			return list;
		}
		foreach (UsableObject loadedItem in loadedItems)
		{
			if ((object)loadedItem?.transform != null)
			{
				int loadedTargetSlot = GetLoadedTargetSlot(loadedItem);
				if (loadedTargetSlot < 0 || loadedTargetSlot >= slots.Length || (object)slots[loadedTargetSlot] == null)
				{
					Melon<Mod>.Logger.Warning($"Could not stage loaded item '{loadedItem.name}' because its trolley slot {loadedTargetSlot} is invalid.");
				}
				else
				{
					int reconstructionPhase = GetReconstructionPhase(loadedItem);
					int reconstructionOrder = GetReconstructionOrder(loadedItem, loadedTargetSlot, reconstructionPhase);
					list.Add(new StagedLoadedItem(loadedItem, loadedTargetSlot, reconstructionPhase, reconstructionOrder));
				}
			}
		}
		list.Sort(delegate(StagedLoadedItem left, StagedLoadedItem right)
		{
			int num = left.Phase.CompareTo(right.Phase);
			if (num != 0)
			{
				return num;
			}
			num = left.Order.CompareTo(right.Order);
			if (num != 0)
			{
				return num;
			}
			num = left.Slot.CompareTo(right.Slot);
			return (num != 0) ? num : string.Compare(left.Item?.name, right.Item?.name, StringComparison.OrdinalIgnoreCase);
		});
		return list;
	}

	private static int GetReconstructionPhase(UsableObject item)
	{
		if (BoxLayerLayout.IsBox(item))
		{
			return 1;
		}
		if (PatchPanelLayerLayout.IsPatchPanel(item))
		{
			return 2;
		}
		if (ModuleTrayLayout.IsTray(item))
		{
			return 3;
		}
		if (CableWheelLayout.IsCableWheel(item))
		{
			return 4;
		}
		return 0;
	}

	private static int GetReconstructionOrder(UsableObject item, int slot, int phase)
	{
		switch (phase)
		{
		case 1:
		{
			int itemStack2 = BoxLayerLayout.GetItemStack(item);
			int stackOrdinal = BoxLayerLayout.GetStackOrdinal(item, itemStack2);
			return itemStack2 * 1000 + Math.Max(0, stackOrdinal);
		}
		case 2:
		{
			int itemStack = PatchPanelLayerLayout.GetItemStack(item);
			int itemOrdinal = PatchPanelLayerLayout.GetItemOrdinal(item);
			return itemStack * 1000 + Math.Max(0, itemOrdinal);
		}
		default:
			return slot;
		}
	}

	private static void StageLoadedItems(TrolleyLoadingBay bay, List<StagedLoadedItem> stagedItems)
	{
		if ((object)bay?.transform == null || stagedItems == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < stagedItems.Count; i++)
		{
			StagedLoadedItem stagedLoadedItem = stagedItems[i];
			UsableObject item = stagedLoadedItem.Item;
			if ((object)item?.transform == null)
			{
				continue;
			}
			foreach (Collider componentsInChild in item.GetComponentsInChildren<Collider>(includeInactive: true))
			{
				if ((object)componentsInChild != null)
				{
					stagedLoadedItem.Colliders.Add(new LoadedColliderState(componentsInChild, componentsInChild.enabled));
					componentsInChild.enabled = false;
				}
			}
			if (StoredCargoPhysics.EnsureOwnKinematicBody(item, "save-load staging"))
			{
				num++;
			}
			else
			{
				Melon<Mod>.Logger.Warning("Loaded item '" + item.name + "' could not enter the canonical stored-cargo physics state; its colliders will remain disabled.");
			}
			item.transform.SetParent(null, worldPositionStays: true);
			int num2 = i % 6;
			int num3 = i / 6;
			int num4 = (stagedItems.Count + 5) / 6;
			Vector3 position = new Vector3(((float)num2 - 2.5f) * 0.13f, 2.0736f, ((float)num3 - (float)(num4 - 1) * 0.5f) * 0.25f);
			item.transform.SetPositionAndRotation(bay.transform.TransformPoint(position), stagedLoadedItem.OriginalRotation);
			RaiseRendererBottomToStagingFloor(bay, item);
			item.isOnTrolley = false;
			StagedLoadItems.Add(((Il2CppObjectBase)(object)item).Pointer);
		}
		Physics.SyncTransforms();
		Melon<Mod>.Logger.Msg($"Staged {stagedItems.Count} loaded trolley item(s) above the {42}U cargo envelope with all cargo colliders disabled; {num}/{stagedItems.Count} retain their own Rigidbody.");
	}

	private static void RaiseRendererBottomToStagingFloor(TrolleyLoadingBay bay, UsableObject item)
	{
		if ((object)bay?.transform != null && (object)item?.transform != null && CartLocalGeometry.TryGetBounds(bay.transform, item, out var bounds))
		{
			float num = 2.0736f;
			item.transform.position += bay.transform.TransformVector(new Vector3(0f, num - bounds.min.y, 0f));
		}
	}

	private static bool FinalizeStagedItem(TrolleyLoadingBay bay, StagedLoadedItem staged, int sequence, int total)
	{
		UsableObject usableObject = staged?.Item;
		if ((object)usableObject?.transform == null)
		{
			if ((object)staged?.TargetObject != null)
			{
				UnityEngine.Object.Destroy(staged.TargetObject);
			}
			return false;
		}
		usableObject.transform.SetParent(bay.transform, worldPositionStays: true);
		usableObject.isOnTrolley = true;
		TrolleyItemInteraction.Restore(usableObject, "pipelined save-load reconstruction");
		if (PatchPanelLayerLayout.IsPatchPanel(usableObject))
		{
			PatchPanelLayerLayout.NormalizeStoredPose(bay, usableObject);
		}
		ReassertStagedLoadSuppression(usableObject);
		TrolleyPhysicsIsolation.Reassert(usableObject);
		if ((object)staged.TargetObject != null)
		{
			UnityEngine.Object.Destroy(staged.TargetObject);
			staged.TargetObject = null;
		}
		ModSettings.Debug($"Sequentially reconstructed '{usableObject.name}' in phase {staged.Phase}, slot {staged.Slot} ({sequence}/{total}).");
		return true;
	}

	private static void DestroyStagedTargets(List<StagedLoadedItem> stagedItems)
	{
		if (stagedItems == null)
		{
			return;
		}
		foreach (StagedLoadedItem stagedItem in stagedItems)
		{
			if ((object)stagedItem?.TargetObject != null)
			{
				UnityEngine.Object.Destroy(stagedItem.TargetObject);
				stagedItem.TargetObject = null;
			}
		}
	}

	private static void RestoreStagedColliders(List<StagedLoadedItem> stagedItems)
	{
		if (stagedItems == null)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (StagedLoadedItem stagedItem in stagedItems)
		{
			UsableObject item = stagedItem.Item;
			if ((object)item?.transform == null)
			{
				continue;
			}
			if (!StoredCargoPhysics.EnsureOwnKinematicBody(item, "save-load collider restore"))
			{
				Melon<Mod>.Logger.Warning("Kept colliders disabled for loaded item '" + item.name + "' because it no longer has its own Rigidbody.");
				continue;
			}
			TrolleyPhysicsIsolation.IgnoreStoredItem(item);
			foreach (LoadedColliderState collider in stagedItem.Colliders)
			{
				if ((object)collider.Collider != null)
				{
					collider.Collider.enabled = collider.Enabled;
					if (collider.Enabled)
					{
						num2++;
					}
				}
			}
			TrolleyPhysicsIsolation.Reassert(item);
			StagedLoadItems.Remove(((Il2CppObjectBase)(object)item).Pointer);
			num++;
		}
		Physics.SyncTransforms();
		Melon<Mod>.Logger.Msg($"Restored {num2} collider(s) across {num}/{stagedItems.Count} sequentially rebuilt item(s).");
	}

	private static void ClearReservations(Il2CppStructArray<int> used)
	{
		if (used != null)
		{
			for (int i = 0; i < used.Length; i++)
			{
				used[i] = 0;
			}
		}
	}

	internal static bool ReassertStagedLoadSuppression(UsableObject item)
	{
		if ((object)item?.transform == null || !StagedLoadItems.Contains(((Il2CppObjectBase)(object)item).Pointer))
		{
			return false;
		}
		foreach (Collider componentsInChild in item.GetComponentsInChildren<Collider>(includeInactive: true))
		{
			if ((object)componentsInChild != null)
			{
				componentsInChild.enabled = false;
			}
		}
		return true;
	}

	internal static void ScheduleDisableIfRequested()
	{
		if (!TrolleyContext.LayoutEnabled || ModSettings.RequestedEnabled)
		{
			TrolleyContext.PendingDisable = false;
			return;
		}
		TrolleyContext.PendingDisable = true;
		if (!TrolleyContext.HasCargo())
		{
			MelonCoroutines.Start(DisableAfterNativeExtraction(++_disableToken));
		}
	}

	[IteratorStateMachine(typeof(_003CDisableAfterNativeExtraction_003Ed__52))]
	private static IEnumerator DisableAfterNativeExtraction(int token)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CDisableAfterNativeExtraction_003Ed__52(0)
		{
			token = token
		};
	}

	private static void RestoreNativeLayout()
	{
		TrolleyLoadingBay current = TrolleyContext.Current;
		if ((object)current == null || ((Il2CppObjectBase)(object)current).Pointer != _nativeBay || _nativeTargets == null || _nativeUsedPositions == null)
		{
			Melon<Mod>.Logger.Warning("The trolley became empty, but its native slot arrays could not be restored safely. The mod remains active until the next load.");
			return;
		}
		for (int i = 0; i < _nativeUsedPositions.Length; i++)
		{
			_nativeUsedPositions[i] = 0;
		}
		current.positionsOnTrolley = _nativeTargets;
		current.usedPositions = _nativeUsedPositions;
		TrolleyPhysicsIsolation.Reset();
		TrolleyItemInteraction.Reset();
		TrolleyCompactor.ResetAnchors();
		BoxLayerLayout.Reset();
		PatchPanelLayerLayout.Reset();
		ModuleTrayLayout.Reset();
		CableWheelLayout.Reset();
		DynamicTargetAllocator.Reset();
		TrolleyContext.Items.Clear();
		TrolleyContext.LayoutEnabled = false;
		TrolleyContext.PendingDisable = false;
		Melon<Mod>.Logger.Msg("The trolley is empty and Cart Item Stacker is now disabled.");
	}

	private static List<UsableObject> DiscoverLoadedItems(TrolleyLoadingBay bay)
	{
		List<UsableObject> list = new List<UsableObject>();
		if ((object)bay?.transform == null)
		{
			return list;
		}
		foreach (UsableObject item in UnityEngine.Object.FindObjectsOfType<UsableObject>())
		{
			if ((object)item?.transform != null && !bay.transform.IsChildOf(item.transform))
			{
				bool flag = IsKnownCargo(item);
				if ((flag || ServerSectionCatalog.IsEquipment(item)) && IsLikelyStoredOnThisTrolley(bay, item, flag))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	private static bool IsKnownCargo(UsableObject item)
	{
		string record;
		if (!ModuleTrayLayout.IsTray(item) && !PatchPanelLayerLayout.IsPatchPanel(item) && !CableWheelLayout.IsCableWheel(item))
		{
			return ServerSectionCatalog.IsKnown(item, out record);
		}
		return true;
	}

	private static bool IsLikelyStoredOnThisTrolley(TrolleyLoadingBay bay, UsableObject item, bool allowGeometry)
	{
		try
		{
			if (item.objectInHands || (object)item.currentRackPosition != null)
			{
				return false;
			}
			if (item.transform.IsChildOf(bay.transform) || item.isOnTrolley)
			{
				return true;
			}
			if (!allowGeometry)
			{
				return false;
			}
			bool flag = ModuleTrayLayout.IsTray(item) || CableWheelLayout.IsCableWheel(item);
			Vector3 envelopeMin = new Vector3(flag ? (-0.72f) : (-0.7f), 0.04f, flag ? (-0.95f) : (-0.82f));
			Vector3 envelopeMax = new Vector3(flag ? 0.72f : 0.7f, 2.6f, flag ? 0.82f : 0.55f);
			if (CartLocalGeometry.TryGetBounds(bay.transform, item, out var bounds))
			{
				return CartLocalGeometry.HasMeaningfulOverlap(bounds, envelopeMin, envelopeMax);
			}
			Vector3 vector = bay.transform.InverseTransformPoint(item.transform.position);
			return vector.x >= envelopeMin.x && vector.x <= envelopeMax.x && vector.y >= envelopeMin.y && vector.y <= envelopeMax.y && vector.z >= envelopeMin.z && vector.z <= envelopeMax.z;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static int CountReservations(Il2CppStructArray<int> used)
	{
		if (used == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < used.Length; i++)
		{
			if (used[i] != 0)
			{
				num++;
			}
		}
		return num;
	}

	private static int GetLoadedTargetSlot(UsableObject item)
	{
		if (BoxLayerLayout.IsBox(item))
		{
			int itemStack = BoxLayerLayout.GetItemStack(item);
			int stackOrdinal = BoxLayerLayout.GetStackOrdinal(item, itemStack);
			if (itemStack < 0 || stackOrdinal < 0)
			{
				return -1;
			}
			return itemStack * 42 + BoxLayerLayout.GetServerHeight(itemStack) + stackOrdinal / 3 * 13;
		}
		if (PatchPanelLayerLayout.IsPatchPanel(item))
		{
			int itemStack2 = PatchPanelLayerLayout.GetItemStack(item);
			int itemOrdinal = PatchPanelLayerLayout.GetItemOrdinal(item);
			if (itemStack2 < 0 || itemOrdinal < 0)
			{
				return -1;
			}
			return itemStack2 * 42 + BoxLayerLayout.GetOccupiedHeightWithoutPatchesU(itemStack2) + itemOrdinal / 7 * 4;
		}
		return item.trolleySlotIndex;
	}

	private static void ApplyTargetPoses(TrolleyLoadingBay bay)
	{
		Il2CppReferenceArray<Transform> il2CppReferenceArray = bay?.positionsOnTrolley;
		if (il2CppReferenceArray == null)
		{
			return;
		}
		for (int i = 0; i < il2CppReferenceArray.Length; i++)
		{
			Transform transform = il2CppReferenceArray[i];
			if ((object)transform != null)
			{
				if (ModuleTrayLayout.IsAccessorySlot(i))
				{
					ModuleTrayLayout.ApplyTargetPose(bay, transform, i);
				}
				else if (CableWheelLayout.IsCableSlot(i))
				{
					CableWheelLayout.ApplyTargetPose(bay, transform, i);
				}
				else if (i < 84)
				{
					int stack = i / 42;
					int num = i % 42;
					Vector3 position = new Vector3(0f, 0.1267f + (float)num * 0.04445f, CartLayout.GetStackZ(stack));
					Quaternion quaternion = Quaternion.Euler(0f, CartLayout.GetServerYaw(stack), 0f);
					transform.SetPositionAndRotation(bay.transform.TransformPoint(position), bay.transform.rotation * quaternion);
				}
			}
		}
	}

	private static void ExpandNativeTargets(TrolleyLoadingBay bay)
	{
		Il2CppReferenceArray<Transform> positionsOnTrolley = bay.positionsOnTrolley;
		Il2CppStructArray<int> usedPositions = bay.usedPositions;
		if (positionsOnTrolley == null || positionsOnTrolley.Length >= 146)
		{
			return;
		}
		Il2CppReferenceArray<Transform> il2CppReferenceArray = new Il2CppReferenceArray<Transform>(146L);
		Il2CppStructArray<int> il2CppStructArray = new Il2CppStructArray<int>(146L);
		for (int i = 0; i < positionsOnTrolley.Length; i++)
		{
			il2CppReferenceArray[i] = positionsOnTrolley[i];
			if (usedPositions != null && i < usedPositions.Length)
			{
				il2CppStructArray[i] = usedPositions[i];
			}
		}
		for (int j = positionsOnTrolley.Length; j < 146; j++)
		{
			GameObject gameObject = new GameObject($"CartItemStackerTarget_{j:000}");
			gameObject.transform.SetParent(bay.transform, worldPositionStays: false);
			il2CppReferenceArray[j] = gameObject.transform;
		}
		bay.positionsOnTrolley = il2CppReferenceArray;
		bay.usedPositions = il2CppStructArray;
		Melon<Mod>.Logger.Msg($"Expanded trolley targets from {positionsOnTrolley.Length} to {146} ({84} server-group U-slots, {46} module targets and {16} cable targets).");
	}
}
