using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace CartItemStacker;

internal static class CartLayout
{
	internal const int StackCount = 2;

	internal const int SlotsPerStack = 42;

	internal const int ServerSlots = 84;

	internal const int ModuleTypeCount = 4;

	internal const int ActiveModuleTraySlots = 4;

	internal const int FilledOverflowTraySlots = 21;

	internal const int FilledModuleTraySlots = 25;

	internal const int EmptyModuleTraySlots = 21;

	internal const int ModuleTraySlots = 46;

	internal const int CableStackCount = 2;

	internal const int CableSlotsPerStack = 8;

	internal const int CableSlots = 16;

	internal const int ModuleStart = 84;

	internal const int CableStart = 130;

	internal const int TotalSlots = 146;

	internal const int NativeBoxSizeU = 4;

	internal const int BoxLayerU = 13;

	internal const int BoxesPerLayer = 3;

	internal const int BoxRowsPerStack = 3;

	internal const int TotalBoxLayers = 6;

	internal const int PatchPanelsPerLayer = 7;

	internal const int PatchLayerU = 4;

	private const float ServerPairCenterZ = -0.13f;

	private const float ServerCenterSpacing = 0.48f;

	internal const float ServerVisualAlignmentTrimX = 0.001f;

	private const float FallbackStack1Z = -0.37f;

	private const float FallbackStack2Z = 0.11f;

	private static float _stack1Z = -0.37f;

	private static float _stack2Z = 0.11f;

	private static int _rotatedStack = 1;

	internal static float GetStackZ(int stack)
	{
		if (stack != 0)
		{
			return _stack2Z;
		}
		return _stack1Z;
	}

	internal static float GetServerYaw(int stack)
	{
		if (stack != _rotatedStack)
		{
			return 90f;
		}
		return 270f;
	}

	internal static void ConfigureHandleSide(TrolleyLoadingBay bay)
	{
		_stack1Z = -0.37f;
		_stack2Z = 0.11f;
		_rotatedStack = 1;
		try
		{
			Transform obj = bay?.transform;
			Transform transform = obj?.root;
			if ((object)obj == null || (object)transform == null)
			{
				throw new InvalidOperationException("Trolley transform is not ready.");
			}
			Transform transform2 = ModuleTrayLayout.FindInChildren<PushTrolleyHandle>(transform, includeInactive: true)?.transform;
			if ((object)transform2 == null)
			{
				throw new InvalidOperationException("Trolley handle is not ready.");
			}
			Vector3 vector = obj.InverseTransformPoint(transform2.position);
			if (vector.z < 0f)
			{
				_stack1Z = -0.37f;
				_stack2Z = 0.11f;
				_rotatedStack = 1;
			}
			else
			{
				_stack1Z = -0.37f;
				_stack2Z = 0.11f;
				_rotatedStack = 0;
			}
			ModSettings.Debug($"Trolley handle local position ({vector.x:0.000}, {vector.y:0.000}, {vector.z:0.000}); server stack Z positions are {_stack1Z:0.000} and {_stack2Z:0.000}m; stack {_rotatedStack + 1} is rotated 180 degrees.");
		}
		catch (Exception ex)
		{
			Melon<Mod>.Logger.Warning("Could not configure trolley handle during load; using " + $"fallback Z layout ({_stack1Z:0.000}, {_stack2Z:0.000}). " + ex.GetType().Name + ": " + ex.Message);
		}
	}
}
