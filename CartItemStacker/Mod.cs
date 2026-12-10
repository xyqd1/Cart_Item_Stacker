using MelonLoader;

namespace CartItemStacker;

public sealed class Mod : MelonMod
{
	internal const string DisplayName = "Cart Item Stacker";

	internal const string Version = "1.2.0";

	internal const string Author = "Gamareth";

	public override void OnInitializeMelon()
	{
		ModSettings.Initialize();
		NativeSaveLifecycle.Initialize();
		WorkshopAutoUpdater.CleanupAfterSuccessfulUpdate();
		base.LoggerInstance.Msg($"{"Cart Item Stacker"} {"1.2.0"} initialized. Requested state: {(ModSettings.RequestedEnabled ? "enabled" : "disabled")}; equipment limit: {ModSettings.EquipmentStackMaxUnits}U per stack; cable-spool limit: {ModSettings.CableSpoolsPerStack} per stack; animation speed: {ModSettings.AnimationSpeed:0.00}x; Workshop auto-update: {(ModSettings.AutoUpdateFromWorkshop ? "enabled" : "disabled")}; restack cargo indicator: {(ModSettings.RestackCargoIndicator ? "enabled" : "disabled")}.");
	}

	public override void OnLateInitializeMelon()
	{
		WorkshopAutoUpdater.CheckAfterInitialization();
	}

	public override void OnSceneWasInitialized(int buildIndex, string sceneName)
	{
		WorkshopAutoUpdater.CheckAfterInitialization();
	}

	public override void OnApplicationQuit()
	{
		WorkshopAutoUpdater.OnApplicationQuit();
	}
}
