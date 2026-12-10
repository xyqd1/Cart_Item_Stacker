using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class TrolleyInitializationIndicator
{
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

	[CompilerGenerated]
	private sealed class _003CPulseWarning_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CPulseWarning_003Ed__13(int _003C_003E1__state)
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
			if (_pulsing && token == _token)
			{
				float t = (Mathf.Sin(Time.unscaledTime * (float)Math.PI * 2f) + 1f) * 0.5f;
				ApplyColor(Color.Lerp(WarningDark, WarningOrange, t));
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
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

	[CompilerGenerated]
	private sealed class _003CRestoreAfterReady_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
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
		public _003CRestoreAfterReady_003Ed__14(int _003C_003E1__state)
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
				if (token != _token)
				{
					return false;
				}
				RestoreOriginals();
				Renderers.Clear();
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

	private const float ReadyDuration = 1f;

	private static readonly int ColorProperty = Shader.PropertyToID("_Color");

	private static readonly int BaseColorProperty = Shader.PropertyToID("_BaseColor");

	private static readonly Color WarningDark = new Color(0.04f, 0.04f, 0.03f, 1f);

	private static readonly Color WarningOrange = new Color(1f, 0.6f, 0.04f, 1f);

	private static readonly Color ReadyGreen = new Color(0.1f, 1f, 0.2f, 1f);

	private static readonly List<RendererState> Renderers = new List<RendererState>();

	private static int _token;

	private static bool _pulsing;

	internal static void Begin(TrolleyLoadingBay bay)
	{
		CancelAndRestore();
		if ((object)bay?.transform?.root == null)
		{
			return;
		}
		foreach (Renderer componentsInChild in bay.transform.root.GetComponentsInChildren<Renderer>(includeInactive: true))
		{
			if ((object)componentsInChild == null || IsRegisteredCargoRenderer(componentsInChild))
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
				Renderers.Add(new RendererState(componentsInChild, materialPropertyBlock, flag, flag2));
			}
		}
		if (Renderers.Count == 0)
		{
			ModSettings.Debug("No compatible trolley renderers were found for the initialization indicator.");
			return;
		}
		_pulsing = true;
		MelonCoroutines.Start(PulseWarning(++_token));
		ModSettings.Debug($"Started orange-charcoal initialization pulse on {Renderers.Count} " + "trolley renderer(s).");
	}

	internal static void ShowReady()
	{
		if (Renderers.Count != 0)
		{
			_pulsing = false;
			int token = ++_token;
			ApplyColor(ReadyGreen);
			MelonCoroutines.Start(RestoreAfterReady(token));
			ModSettings.Debug("Trolley initialization completed; showing ready green for one second.");
		}
	}

	internal static void CancelAndRestore()
	{
		_pulsing = false;
		_token++;
		RestoreOriginals();
		Renderers.Clear();
	}

	[IteratorStateMachine(typeof(_003CPulseWarning_003Ed__13))]
	private static IEnumerator PulseWarning(int token)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CPulseWarning_003Ed__13(0)
		{
			token = token
		};
	}

	[IteratorStateMachine(typeof(_003CRestoreAfterReady_003Ed__14))]
	private static IEnumerator RestoreAfterReady(int token)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRestoreAfterReady_003Ed__14(0)
		{
			token = token
		};
	}

	private static void ApplyColor(Color color)
	{
		foreach (RendererState renderer in Renderers)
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

	private static void RestoreOriginals()
	{
		foreach (RendererState renderer in Renderers)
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

	private static bool IsRegisteredCargoRenderer(Renderer renderer)
	{
		if ((object)renderer?.transform == null)
		{
			return false;
		}
		foreach (UsableObject item in TrolleyContext.Items)
		{
			if ((object)item?.transform != null && renderer.transform.IsChildOf(item.transform))
			{
				return true;
			}
		}
		return false;
	}
}
