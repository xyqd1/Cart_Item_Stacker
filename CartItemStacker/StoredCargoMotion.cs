using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2Cpp;
using UnityEngine;

namespace CartItemStacker;

internal static class StoredCargoMotion
{
	internal enum PositionEasing
	{
		Linear,
		SmoothStep
	}

	internal enum RotationMotion
	{
		Fixed,
		Interpolate
	}

	[CompilerGenerated]
	private sealed class _003CAnimateAbsolute_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UsableObject item;

		public Func<bool> remainsCurrent;

		public float duration;

		public PositionEasing positionEasing;

		public Vector3 destination;

		public RotationMotion rotationMotion;

		public Quaternion rotation;

		private Vector3 _003CstartPosition_003E5__2;

		private Quaternion _003CstartRotation_003E5__3;

		private float _003Celapsed_003E5__4;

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
		public _003CAnimateAbsolute_003Ed__2(int _003C_003E1__state)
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
				if ((object)item?.transform == null)
				{
					return false;
				}
				_003CstartPosition_003E5__2 = item.transform.position;
				_003CstartRotation_003E5__3 = item.transform.rotation;
				_003Celapsed_003E5__4 = 0f;
				break;
			case 1:
			{
				_003C_003E1__state = -1;
				if (!CanContinue(item, remainsCurrent))
				{
					return false;
				}
				_003Celapsed_003E5__4 += Time.deltaTime;
				float num = Mathf.Clamp01(_003Celapsed_003E5__4 / duration);
				if (positionEasing == PositionEasing.SmoothStep)
				{
					num = num * num * (3f - 2f * num);
				}
				item.transform.SetPositionAndRotation(Vector3.Lerp(_003CstartPosition_003E5__2, destination, num), (rotationMotion == RotationMotion.Interpolate) ? Quaternion.Slerp(_003CstartRotation_003E5__3, rotation, num) : rotation);
				break;
			}
			}
			if (_003Celapsed_003E5__4 < duration)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (CanContinue(item, remainsCurrent))
			{
				SnapAbsolute(item, destination, rotation);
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

	[IteratorStateMachine(typeof(_003CAnimateAbsolute_003Ed__2))]
	internal static IEnumerator AnimateAbsolute(UsableObject item, Vector3 destination, Quaternion rotation, float duration, PositionEasing positionEasing, RotationMotion rotationMotion, Func<bool> remainsCurrent)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CAnimateAbsolute_003Ed__2(0)
		{
			item = item,
			destination = destination,
			rotation = rotation,
			duration = duration,
			positionEasing = positionEasing,
			rotationMotion = rotationMotion,
			remainsCurrent = remainsCurrent
		};
	}

	internal static bool SnapAbsolute(UsableObject item, Vector3 destination, Quaternion rotation)
	{
		if ((object)item?.transform == null || item.objectInHands)
		{
			return false;
		}
		item.transform.SetPositionAndRotation(destination, rotation);
		return true;
	}

	private static bool CanContinue(UsableObject item, Func<bool> remainsCurrent)
	{
		if ((object)item != null && !item.objectInHands && (object)item.transform != null)
		{
			return remainsCurrent?.Invoke() ?? true;
		}
		return false;
	}
}
