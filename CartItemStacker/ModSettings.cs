using System.IO;
using MelonLoader;
using MelonLoader.Utils;

namespace CartItemStacker;

internal static class ModSettings
{
	internal const bool DefaultEnabled = true;

	internal const int DefaultEquipmentStackMaxUnits = 42;

	internal const int DefaultCableSpoolsPerStack = 4;

	internal const float DefaultAnimationSpeed = 1f;

	internal const float MinimumAnimationSpeed = 0.5f;

	internal const float MaximumAnimationSpeed = 2f;

	internal const bool DefaultAutoUpdateFromWorkshop = true;

	internal const bool DefaultRestackCargoIndicator = true;

	internal const bool DefaultDebugLogging = false;

	private const string CategoryIdentifier = "CartItemStacker";

	private const string PreferencesFileName = "CartItemStacker.cfg";

	private static MelonPreferences_Category _category;

	private static MelonPreferences_Entry<bool> _enabled;

	private static MelonPreferences_Entry<int> _equipmentStackMaxUnits;

	private static MelonPreferences_Entry<int> _cableSpoolsPerStack;

	private static MelonPreferences_Entry<float> _animationSpeed;

	private static MelonPreferences_Entry<bool> _autoUpdateFromWorkshop;

	private static MelonPreferences_Entry<bool> _restackCargoIndicator;

	private static MelonPreferences_Entry<bool> _debugLogging;

	internal static bool RequestedEnabled => _enabled?.Value ?? true;

	internal static int EquipmentStackMaxUnits => _equipmentStackMaxUnits?.Value ?? 42;

	internal static int CableSpoolsPerStack => _cableSpoolsPerStack?.Value ?? 4;

	internal static float AnimationSpeed => _animationSpeed?.Value ?? 1f;

	internal static bool AutoUpdateFromWorkshop => _autoUpdateFromWorkshop?.Value ?? true;

	internal static bool RestackCargoIndicator => _restackCargoIndicator?.Value ?? true;

	internal static bool DebugLogging => _debugLogging?.Value ?? false;

	internal static void Initialize()
	{
		_category = MelonPreferences.CreateCategory("CartItemStacker", "Cart Item Stacker");
		_category.SetFilePath(Path.Combine(MelonEnvironment.UserDataDirectory, "CartItemStacker.cfg"), autoload: false, printmsg: false);
		_enabled = _category.CreateEntry("Enabled", default_value: true, "Enabled", "Requested mod state. A state change is applied only when the trolley is empty.");
		_equipmentStackMaxUnits = _category.CreateEntry("EquipmentStackMaxUnits", 42, "Equipment stack maximum units", "Maximum accepted height per equipment stack, from 24U through 42U.");
		_cableSpoolsPerStack = _category.CreateEntry("CableSpoolsPerStack", 4, "Cable spools per stack", "Maximum accepted cable spools per stack, from 1 through 8.");
		_animationSpeed = _category.CreateEntry("AnimationSpeed", 1f, "Animation speed", "Movement animation speed multiplier, from 0.5 through 2.0.");
		_autoUpdateFromWorkshop = _category.CreateEntry("AutoUpdateFromWorkshop", default_value: true, "Automatically update from Steam Workshop", "After Workshop synchronization, stage a verified newer Cart Item Stacker DLL and install it after Data Center closes.");
		_restackCargoIndicator = _category.CreateEntry("RestackCargoIndicator", default_value: true, "Restack cargo indicator", "Pulse cargo orange and charcoal only during save-load restacking, then show ready green for one second.");
		_debugLogging = _category.CreateEntry("DebugLogging", default_value: false, "Debug logging", "Write detailed placement diagnostics to the MelonLoader log.");
		_category.LoadFromFile(printmsg: false);
		int num = 0 | (Normalize(_equipmentStackMaxUnits, 24, 42, 42) ? 1 : 0) | (Normalize(_cableSpoolsPerStack, 1, 8, 4) ? 1 : 0) | (Normalize(_animationSpeed, 0.5f, 2f, 1f) ? 1 : 0);
		_category.SaveToFile(printmsg: false);
		if (num != 0)
		{
			Melon<Mod>.Logger.Warning("One or more invalid settings were restored to their default values.");
		}
	}

	internal static float GetAnimationDuration(float baseDuration)
	{
		return baseDuration / AnimationSpeed;
	}

	internal static void Debug(string message)
	{
		if (DebugLogging)
		{
			Melon<Mod>.Logger.Msg("[Debug] " + message);
		}
	}

	private static bool Normalize(MelonPreferences_Entry<int> entry, int minimum, int maximum, int defaultValue)
	{
		if (entry.Value >= minimum && entry.Value <= maximum)
		{
			return false;
		}
		Melon<Mod>.Logger.Warning($"Setting '{entry.Identifier}' has invalid value {entry.Value}; using default value {defaultValue}.");
		entry.Value = defaultValue;
		return true;
	}

	private static bool Normalize(MelonPreferences_Entry<float> entry, float minimum, float maximum, float defaultValue)
	{
		if (!float.IsNaN(entry.Value) && !float.IsInfinity(entry.Value) && entry.Value >= minimum && entry.Value <= maximum)
		{
			return false;
		}
		Melon<Mod>.Logger.Warning($"Setting '{entry.Identifier}' has invalid value {entry.Value}; using default value {defaultValue}.");
		entry.Value = defaultValue;
		return true;
	}
}
