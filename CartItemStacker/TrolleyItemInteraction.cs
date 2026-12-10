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

internal static class TrolleyItemInteraction
{
	[CompilerGenerated]
	private sealed class _003CFinalizePlacementAfterNativeDelay_003Ed__4 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IntPtr pointer;

		public int token;

		public UsableObject item;

		public bool ensureTrolleyParent;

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
		public _003CFinalizePlacementAfterNativeDelay_003Ed__4(int _003C_003E1__state)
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
				if (ModSettings.DebugLogging)
				{
					_003C_003E2__current = new WaitForSeconds(0.25f);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003E2__current = new WaitForSeconds(0.65f);
				_003C_003E1__state = 3;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (!PlacementTokens.TryGetValue(pointer, out var value) || value != token)
				{
					return false;
				}
				if ((object)item != null)
				{
					PlacementPoseDiagnostics.LogItem("native-flight t=0.25s", TrolleyContext.Current, item);
				}
				_003C_003E2__current = new WaitForSeconds(0.39999998f);
				_003C_003E1__state = 2;
				return true;
			}
			case 2:
				_003C_003E1__state = -1;
				break;
			case 3:
				_003C_003E1__state = -1;
				break;
			}
			if (!PlacementTokens.TryGetValue(pointer, out var value2) || value2 != token)
			{
				return false;
			}
			if ((object)item == null || item.objectInHands || !item.isOnTrolley)
			{
				IncomingCargoIsolation.Restore(item);
				PlacementTokens.Remove(pointer);
				return false;
			}
			bool flag = IncomingCargoIsolation.IsSuppressed(item);
			if (flag)
			{
				try
				{
					TrolleyLoadingBay current = TrolleyContext.Current;
					if ((object)current?.transform != null && (object)item.transform != null && !item.transform.IsChildOf(current.transform))
					{
						item.transform.SetParent(current.transform, worldPositionStays: true);
					}
				}
				catch (Exception ex)
				{
					IncomingCargoIsolation.Restore(item);
					PlacementTokens.Remove(pointer);
					Melon<Mod>.Logger.Warning("Could not settle incoming cargo safely: " + ex.Message);
					return false;
				}
			}
			try
			{
				TrolleyLoadingBay current2 = TrolleyContext.Current;
				if (ensureTrolleyParent && (object)current2?.transform != null && (object)item.transform != null && !item.transform.IsChildOf(current2.transform))
				{
					item.transform.SetParent(current2.transform, worldPositionStays: true);
					ModSettings.Debug("Rebound loaded '" + item.name + "' to the trolley after its native placement animation.");
				}
				if (!StoredCargoPhysics.EnsureOwnKinematicBody(item, "placement finalization (" + reason + ")"))
				{
					PlacementTokens.Remove(pointer);
					return false;
				}
				Collider component = item.GetComponent<Collider>();
				bool value3 = component?.enabled ?? false;
				if (!flag && (object)component != null && !component.enabled)
				{
					component.enabled = true;
				}
				if (flag)
				{
					IncomingCargoIsolation.Restore(item);
				}
				string tag = item.gameObject.tag;
				int layer = item.gameObject.layer;
				Restore(item, reason);
				PlacementPoseDiagnostics.LogItem("finalize pre-correction t=0.65s", TrolleyContext.Current, item);
				if (PatchPanelLayerLayout.IsPatchPanel(item))
				{
					PatchPanelLayerLayout.NormalizeStoredPose(current2, item);
				}
				else if ((object)current2?.transform != null)
				{
					int num = (BoxLayerLayout.IsBox(item) ? BoxLayerLayout.GetItemStack(item) : ((item.trolleySlotIndex >= 0 && item.trolleySlotIndex < 84) ? (item.trolleySlotIndex / 42) : (-1)));
					if (num >= 0)
					{
						BoxLayerLayout.SnapStackToAbsoluteTargets(current2, num, item.name + " placement finalization");
						PatchPanelLayerLayout.NormalizeStackAbsolute(current2, num, item.name + " placement finalization");
					}
				}
				Physics.SyncTransforms();
				PlacementPoseDiagnostics.LogItem("finalize post-correction t=0.65s", TrolleyContext.Current, item);
				int value4 = TrolleyPhysicsIsolation.Reassert(item);
				int num2 = 0;
				int num3 = 0;
				foreach (Collider componentsInChild in item.GetComponentsInChildren<Collider>(includeInactive: true))
				{
					if ((object)componentsInChild != null)
					{
						num2++;
						if (componentsInChild.enabled)
						{
							num3++;
						}
					}
				}
				ModSettings.Debug($"Finalized stored '{item.name}' after native delay ({reason}): tag '{tag}'->'{item.gameObject.tag}', layer {layer}->{item.gameObject.layer}, root collider {value3}->{component?.enabled ?? false}, enabled colliders {num3}/{num2}, reasserted {value4} trolley pair(s).");
				TrolleyPhysicsDiagnostics.Arm(current2, item, reason);
			}
			catch (Exception ex2)
			{
				IncomingCargoIsolation.Restore(item);
				Melon<Mod>.Logger.Warning("Could not finalize stored item after native delay: " + ex2.Message);
			}
			finally
			{
				if (PlacementTokens.TryGetValue(pointer, out var value5) && value5 == token)
				{
					PlacementTokens.Remove(pointer);
				}
			}
			return false;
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

	private const float PlacementFinalizeDelay = 0.65f;

	private static readonly Dictionary<IntPtr, int> PlacementTokens = new Dictionary<IntPtr, int>();

	internal static void Reset()
	{
		PlacementTokens.Clear();
		IncomingCargoIsolation.Reset();
		TrolleyPhysicsDiagnostics.Reset();
		CargoMovementIndicator.Reset();
	}

	internal static void SchedulePlacementFinalize(UsableObject item, string reason, bool ensureTrolleyParent = false)
	{
		if ((object)item != null)
		{
			IntPtr pointer = ((Il2CppObjectBase)(object)item).Pointer;
			int value;
			int num = ((!PlacementTokens.TryGetValue(pointer, out value)) ? 1 : (value + 1));
			PlacementTokens[pointer] = num;
			MelonCoroutines.Start(FinalizePlacementAfterNativeDelay(item, pointer, num, reason, ensureTrolleyParent));
		}
	}

	[IteratorStateMachine(typeof(_003CFinalizePlacementAfterNativeDelay_003Ed__4))]
	private static IEnumerator FinalizePlacementAfterNativeDelay(UsableObject item, IntPtr pointer, int token, string reason, bool ensureTrolleyParent)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CFinalizePlacementAfterNativeDelay_003Ed__4(0)
		{
			item = item,
			pointer = pointer,
			token = token,
			reason = reason,
			ensureTrolleyParent = ensureTrolleyParent
		};
	}

	internal static void Restore(UsableObject item, string reason)
	{
		GameObject gameObject = item?.gameObject;
		if ((object)gameObject != null)
		{
			string tag = gameObject.tag;
			int layer = gameObject.layer;
			gameObject.tag = "Interact";
			gameObject.layer = 0;
			if (tag != "Interact" || layer != 0)
			{
				ModSettings.Debug($"Restored interaction root for '{item.name}' after {reason}: tag '{tag}'->'Interact', layer {layer}->0.");
			}
		}
	}
}
