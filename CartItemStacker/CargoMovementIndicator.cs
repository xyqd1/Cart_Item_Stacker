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

internal static class CargoMovementIndicator
{
	private enum IndicatorPhase
	{
		Moving,
		Ready
	}

	private sealed class RendererState
	{
		internal readonly Renderer Renderer;

		internal readonly MaterialPropertyBlock Original;

		internal readonly MaterialPropertyBlock Working;

		internal readonly bool SupportsColor;

		internal readonly bool SupportsBaseColor;

		internal RendererState(Renderer renderer, MaterialPropertyBlock original, bool supportsColor, bool supportsBaseColor)
		{
			Renderer = renderer;
			Original = original;
			Working = new MaterialPropertyBlock();
			SupportsColor = supportsColor;
			SupportsBaseColor = supportsBaseColor;
		}
	}

	private sealed class ItemState
	{
		internal readonly UsableObject Item;

		internal readonly List<RendererState> Renderers;

		internal IndicatorPhase Phase;

		internal float MovingUntil;

		internal float ReadyUntil;

		internal ItemState(UsableObject item, List<RendererState> renderers)
		{
			Item = item;
			Renderers = renderers;
		}
	}

	[CompilerGenerated]
	private sealed class _003CRun_003Ed__23 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CRun_003Ed__23(int _003C_003E1__state)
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
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (token == _runnerToken && Active.Count > 0)
			{
				float unscaledTime = Time.unscaledTime;
				float t = (Mathf.Sin(unscaledTime * (float)Math.PI * 2f) + 1f) * 0.5f;
				Color color = Color.Lerp(WarningDark, WarningOrange, t);
				Completed.Clear();
				foreach (KeyValuePair<IntPtr, ItemState> item in Active)
				{
					ItemState value = item.Value;
					if ((object)value?.Item == null || (object)value.Item.transform == null)
					{
						Completed.Add(item.Key);
					}
					else if (value.Phase == IndicatorPhase.Moving)
					{
						if (unscaledTime >= value.MovingUntil)
						{
							value.Phase = IndicatorPhase.Ready;
							value.ReadyUntil = unscaledTime + 1f;
							ApplyColor(value, ReadyGreen);
						}
						else
						{
							ApplyColor(value, color);
						}
					}
					else if (unscaledTime >= value.ReadyUntil)
					{
						Restore(value);
						Completed.Add(item.Key);
					}
				}
				foreach (IntPtr item2 in Completed)
				{
					Active.Remove(item2);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (token == _runnerToken)
			{
				_runnerActive = false;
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

	private const float ReadyDuration = 1f;

	private static readonly int ColorProperty = Shader.PropertyToID("_Color");

	private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");

	private static readonly Color WarningDark = new Color(0.04f, 0.04f, 0.03f, 1f);

	private static readonly Color WarningOrange = new Color(1f, 0.6f, 0.04f, 1f);

	private static readonly Color ReadyGreen = new Color(0.1f, 1f, 0.2f, 1f);

	private static readonly Dictionary<IntPtr, ItemState> Active = new Dictionary<IntPtr, ItemState>();

	private static readonly List<IntPtr> Completed = new List<IntPtr>();

	private static int _runnerToken;

	private static bool _runnerActive;

	internal static void Begin(UsableObject item, string reason)
	{
		BeginInternal(item, float.PositiveInfinity, reason);
	}

	internal static void TrackForDuration(UsableObject item, float duration, string reason)
	{
		BeginInternal(item, Time.unscaledTime + Math.Max(0.01f, duration), reason);
	}

	internal static void Begin(IEnumerable<UsableObject> items, string reason)
	{
		if (items == null)
		{
			return;
		}
		foreach (UsableObject item in items)
		{
			Begin(item, reason);
		}
	}

	internal static void ShowReady(UsableObject item, string reason)
	{
		if ((object)item != null && Active.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			value.Phase = IndicatorPhase.Ready;
			value.ReadyUntil = Time.unscaledTime + 1f;
			ApplyColor(value, ReadyGreen);
			EnsureRunner();
			ModSettings.Debug($"Cargo movement indicator marked '{item.name}' ready after {reason}.");
		}
	}

	internal static void ShowReady(IEnumerable<UsableObject> items, string reason)
	{
		if (items == null)
		{
			return;
		}
		foreach (UsableObject item in items)
		{
			ShowReady(item, reason);
		}
	}

	internal static void CancelAndRestore(UsableObject item)
	{
		if ((object)item != null && Active.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			Restore(value);
			Active.Remove(((Il2CppObjectBase)(object)item).Pointer);
		}
	}

	internal static void Reset()
	{
		_runnerToken++;
		_runnerActive = false;
		foreach (ItemState value in Active.Values)
		{
			Restore(value);
		}
		Active.Clear();
		Completed.Clear();
	}

	private static void BeginInternal(UsableObject item, float movingUntil, string reason)
	{
		if (!ModSettings.RestackCargoIndicator || (object)item?.transform == null)
		{
			return;
		}
		if (!Active.TryGetValue(((Il2CppObjectBase)(object)item).Pointer, out var value))
		{
			List<RendererState> list = CaptureRenderers(item);
			if (list.Count == 0)
			{
				return;
			}
			value = new ItemState(item, list);
			Active[((Il2CppObjectBase)(object)item).Pointer] = value;
		}
		value.Phase = IndicatorPhase.Moving;
		value.MovingUntil = movingUntil;
		ApplyColor(value, WarningOrange);
		EnsureRunner();
		int num = 0;
		foreach (RendererState renderer in value.Renderers)
		{
			if ((object)renderer?.Renderer != null && renderer.Renderer.enabled)
			{
				num++;
			}
		}
		ModSettings.Debug($"Cargo movement indicator started for '{item.name}' on {value.Renderers.Count} compatible renderer(s), {num} enabled, during {reason}.");
	}

	private static List<RendererState> CaptureRenderers(UsableObject item)
	{
		List<RendererState> list = new List<RendererState>();
		foreach (Renderer componentsInChild in item.GetComponentsInChildren<Renderer>(includeInactive: true))
		{
			if ((object)componentsInChild == null)
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			foreach (Material sharedMaterial in componentsInChild.sharedMaterials)
			{
				if ((object)sharedMaterial != null)
				{
					flag |= sharedMaterial.HasProperty(ColorProperty);
					flag2 |= sharedMaterial.HasProperty(BaseColorProperty);
				}
			}
			if (flag || flag2)
			{
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				componentsInChild.GetPropertyBlock(materialPropertyBlock);
				list.Add(new RendererState(componentsInChild, materialPropertyBlock, flag, flag2));
			}
		}
		return list;
	}

	private static void EnsureRunner()
	{
		if (!_runnerActive && Active.Count != 0)
		{
			_runnerActive = true;
			MelonCoroutines.Start(Run(++_runnerToken));
		}
	}

	[IteratorStateMachine(typeof(_003CRun_003Ed__23))]
	private static IEnumerator Run(int token)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRun_003Ed__23(0)
		{
			token = token
		};
	}

	private static void ApplyColor(ItemState state, Color color)
	{
		foreach (RendererState renderer in state.Renderers)
		{
			if ((object)renderer?.Renderer != null)
			{
				renderer.Working.Clear();
				if (renderer.SupportsColor)
				{
					renderer.Working.SetColor(ColorProperty, color);
				}
				if (renderer.SupportsBaseColor)
				{
					renderer.Working.SetColor(BaseColorProperty, color);
				}
				renderer.Renderer.SetPropertyBlock(renderer.Working);
			}
		}
	}

	private static void Restore(ItemState state)
	{
		if (state?.Renderers == null)
		{
			return;
		}
		foreach (RendererState renderer in state.Renderers)
		{
			if ((object)renderer?.Renderer != null)
			{
				try
				{
					renderer.Renderer.SetPropertyBlock(renderer.Original);
				}
				catch (Exception)
				{
				}
			}
		}
	}
}
