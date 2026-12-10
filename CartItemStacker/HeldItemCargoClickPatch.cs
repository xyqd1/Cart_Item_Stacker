using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes;
using UnityStandardAssets.Characters.FirstPerson;

namespace CartItemStacker;

[HarmonyPatch]
internal static class HeldItemCargoClickPatch
{
	private static MethodBase FindCallback()
	{
		Type typeFromHandle = typeof(RayLookAt);
		foreach (MethodInfo declaredMethod in AccessTools.GetDeclaredMethods(typeFromHandle))
		{
			if (declaredMethod.Name == "_Init_b__23_0")
			{
				ParameterInfo[] parameters = declaredMethod.GetParameters();
				if (parameters.Length == 1 && parameters[0].ParameterType.FullName == "UnityEngine.InputSystem.InputAction+CallbackContext")
				{
					return declaredMethod;
				}
			}
		}
		return AccessTools.DeclaredMethod(typeFromHandle, "_Init_b__20_0", Type.EmptyTypes);
	}

	private static bool Prepare()
	{
		return (object)FindCallback() != null;
	}

	private static MethodBase TargetMethod()
	{
		return FindCallback();
	}

	private static void Postfix(RayLookAt __instance)
	{
		if (!TrolleyContext.LayoutEnabled || __instance == null || !__instance.i_interact)
		{
			return;
		}
		UsableObject heldObject = DynamicTargetAllocator.GetHeldObject();
		if ((object)heldObject == null)
		{
			return;
		}
		UsableObject usableObject = __instance.interactable as UsableObject;
		TrolleyLoadingBay current = TrolleyContext.Current;
		if (usableObject is SFPModule)
		{
			return;
		}
		if (ModuleTrayLayout.IsModule(heldObject) && (object)usableObject != null && TrolleyRemovalPatch.BelongsToTrolley(current, usableObject))
		{
			if (!(usableObject is SFPBox))
			{
				__instance.i_interact = false;
				ModuleTrayLayout.TryRouteHeldModule(heldObject, out var _);
			}
		}
		else if ((object)usableObject != null && !(((Il2CppObjectBase)(object)usableObject).Pointer == IntPtr.Zero) && !(((Il2CppObjectBase)(object)heldObject).Pointer == ((Il2CppObjectBase)(object)usableObject).Pointer) && TrolleyRemovalPatch.BelongsToTrolley(current, usableObject))
		{
			__instance.i_interact = false;
			ModSettings.Debug($"Redirecting interact event on trolley item '{usableObject.name}' to placement of held item '{heldObject.name}'.");
			current.InteractOnClick();
		}
	}
}
